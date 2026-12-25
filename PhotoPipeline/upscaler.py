"""
Real-ESRGAN 4배 업스케일 (저화질 사진 복원용 · restore_photos.py 가 쓴다)

모델은 두 가지를 섞어 쓴다. 가중치는 models/realesrgan/ 에 둔다 (git 에 올리지 않는다)
    RealESRGAN_x4plus.pth                              선이 또렷하지만 피부가 그림처럼 뭉개질 수 있다
    realesr-general-x4v3.pth · realesr-general-wdn-x4v3.pth   결이 자연스럽다. 두 가중치를 섞어 잡티 제거 세기를 정한다
얼굴을 새로 그려 넣는 모델(GFPGAN · CodeFormer)은 다른 사람처럼 바뀔 수 있어 쓰지 않는다
"""

import os

import numpy as np
import torch
from torch import nn
from torch.nn import functional as F

MODEL_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "models", "realesrgan")
FACTOR = 4
TILE = 384       # 한 번에 넣는 조각 크기 (원본 픽셀). 그래픽 메모리 8GB 기준
TILE_PAD = 24    # 조각 이음매가 보이지 않게 겹치는 폭


class ResidualDense(nn.Module):
    def __init__(self, width=64, growth=32):
        super().__init__()
        for i in range(5):
            setattr(self, f"conv{i + 1}", nn.Conv2d(width + growth * i, growth if i < 4 else width, 3, 1, 1))

    def forward(self, x):
        parts = [x]
        for i in range(4):
            parts.append(F.leaky_relu(getattr(self, f"conv{i + 1}")(torch.cat(parts, 1)), 0.2))
        return self.conv5(torch.cat(parts, 1)) * 0.2 + x


class ResidualBlock(nn.Module):
    def __init__(self):
        super().__init__()
        self.rdb1, self.rdb2, self.rdb3 = ResidualDense(), ResidualDense(), ResidualDense()

    def forward(self, x):
        return self.rdb3(self.rdb2(self.rdb1(x))) * 0.2 + x


class RRDBNet(nn.Module):
    """RealESRGAN_x4plus 구조"""

    def __init__(self, width=64, blocks=23):
        super().__init__()
        self.conv_first = nn.Conv2d(3, width, 3, 1, 1)
        self.body = nn.Sequential(*[ResidualBlock() for _ in range(blocks)])
        for name in ("conv_body", "conv_up1", "conv_up2", "conv_hr"):
            setattr(self, name, nn.Conv2d(width, width, 3, 1, 1))
        self.conv_last = nn.Conv2d(width, 3, 3, 1, 1)

    def forward(self, x):
        feat = self.conv_first(x)
        feat = feat + self.conv_body(self.body(feat))
        feat = F.leaky_relu(self.conv_up1(F.interpolate(feat, scale_factor=2, mode="nearest")), 0.2)
        feat = F.leaky_relu(self.conv_up2(F.interpolate(feat, scale_factor=2, mode="nearest")), 0.2)
        return self.conv_last(F.leaky_relu(self.conv_hr(feat), 0.2))


class CompactNet(nn.Module):
    """realesr-general-x4v3 구조"""

    def __init__(self, width=64, depth=32):
        super().__init__()
        layers = [nn.Conv2d(3, width, 3, 1, 1), nn.PReLU(width)]
        for _ in range(depth):
            layers += [nn.Conv2d(width, width, 3, 1, 1), nn.PReLU(width)]
        layers.append(nn.Conv2d(width, 3 * FACTOR * FACTOR, 3, 1, 1))
        self.body = nn.ModuleList(layers)

    def forward(self, x):
        out = x
        for layer in self.body:
            out = layer(out)
        return F.pixel_shuffle(out, FACTOR) + F.interpolate(x, scale_factor=FACTOR, mode="nearest")


class Upscaler:
    """RGB 배열을 4배로 키운다. 모델은 처음 쓸 때 연다"""

    def __init__(self):
        self._device = "cuda" if torch.cuda.is_available() else "cpu"
        self._nets = {}

    def natural(self, rgb, clean=0.5):
        """결을 살리는 모델. clean 0 = 잡티를 그대로 두고, 1 = 최대로 지운다"""
        name = f"natural{clean}"
        if name not in self._nets:
            keep, wipe = self._weights("realesr-general-wdn-x4v3.pth"), self._weights("realesr-general-x4v3.pth")
            mixed = {k: wipe[k] * clean + keep[k] * (1 - clean) for k in wipe}
            self._nets[name] = self._ready(CompactNet(), mixed)
        return self._run(self._nets[name], rgb)

    def crisp(self, rgb):
        """선을 또렷하게 세우는 모델"""
        if "crisp" not in self._nets:
            self._nets["crisp"] = self._ready(RRDBNet(), self._weights("RealESRGAN_x4plus.pth"))
        return self._run(self._nets["crisp"], rgb)

    def _weights(self, name):
        data = torch.load(os.path.join(MODEL_DIR, name), map_location="cpu", weights_only=True)
        return data.get("params_ema", data.get("params"))

    def _ready(self, net, weights):
        net.load_state_dict(weights, strict=True)
        net = net.eval().to(self._device)
        return net.half() if self._device == "cuda" else net

    @torch.inference_mode()
    def _run(self, net, rgb):
        """조각으로 나눠 키운 뒤 겹친 테두리를 버리고 이어 붙인다"""
        h, w = rgb.shape[:2]
        half = self._device == "cuda"
        out = np.empty((h * FACTOR, w * FACTOR, 3), np.float32)
        for y0 in range(0, h, TILE):
            for x0 in range(0, w, TILE):
                y1, x1 = min(h, y0 + TILE), min(w, x0 + TILE)
                py, px = max(0, y0 - TILE_PAD), max(0, x0 - TILE_PAD)
                part = rgb[py:min(h, y1 + TILE_PAD), px:min(w, x1 + TILE_PAD)]
                tensor = torch.from_numpy(part.copy()).permute(2, 0, 1)[None].to(self._device)
                big = net((tensor.half() if half else tensor.float()) / 255)[0].permute(1, 2, 0).float().cpu().numpy()
                top, left = (y0 - py) * FACTOR, (x0 - px) * FACTOR
                out[y0 * FACTOR:y1 * FACTOR, x0 * FACTOR:x1 * FACTOR] = \
                    big[top:top + (y1 - y0) * FACTOR, left:left + (x1 - x0) * FACTOR]
        return np.clip(out * 255, 0, 255)
