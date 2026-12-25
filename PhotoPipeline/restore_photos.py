"""
저화질 · 워터마크 사진 복원 — 워터마크 지우고 메우기 → 4배 업스케일 → 카드에 알맞은 크기로 저장

사용법
    python restore_photos.py 김용철_롯데_골글      지정한 사진만 복원한다 (여러 개 가능)
    python restore_photos.py --golden            골든글러브 사진 전부 (이미 한 것은 건너뜀)
    python restore_photos.py --golden --force    골든글러브 사진 전부 다시

input/ 의 원본은 건드리지 않고 결과를 restored/키.png 에 쓴다. build_photos.py 는 restored/ 에 있으면 그것을 원본 대신 쓴다.
input/ 에 새 사진을 넣으면(restored 보다 나중이면) 옛 복원본은 쓰지 않으니 이 스크립트를 다시 돌린다

restore_marks.json — 사진별 손보기. 칸은 [x0, y0, x1, y1] 원본 비율(왼쪽 위 0, 0 · 오른쪽 아래 1, 1)
    marks   워터마크 글자가 있는 칸. 칸 안에서 글자 획만 골라 지운다
    fine    속이 비치는 큰 로고가 있는 칸. 로고의 가는 테두리만 지워 아래 비친 몸을 살린다
    fill    통째로 메울 칸 (글자 획을 고르기 어려운 큰 로고)
    others  선수 뒤 · 옆 사람(심판 · 동료)을 두른 다각형 [[x, y], ...]. 사진에서 먼저 지워 누끼에 딸려 오지 않게 한다
    crop    남길 칸. 사진 아래에 붙은 이름 띠처럼 사진이 아닌 부분을 잘라 낸다 (다 메운 뒤 마지막에)
    keep    글자가 겹쳤어도 건드리지 않을 칸 (벨트 · 손가락처럼 새로 그리면 사라지는 곳)
    face_height  주인공 얼굴 높이(원본 px). 관중 · 광고판을 얼굴로 잘못 잡는 사진에 적는다
    soften  업스케일 전에 먼저 줄일 배율. 크기만 크고 흐린 사진은 줄였다 키워야 또렷해진다

필요한 것: torch(그래픽 카드 권장) · models/realesrgan/ · models/lama/big-lama.pt
"""

import argparse
import json
import os
import sys
import time

import cv2
import numpy as np
import torch
from PIL import Image

import build_photos as photos
from upscaler import FACTOR, Upscaler

MARKS_FILE = os.path.join(photos.ROOT, "restore_marks.json")
LAMA_FILE = os.path.join(photos.ROOT, "models", "lama", "big-lama.pt")
GOLDEN_SUFFIX = "_골글"

FACE_TARGET = 240        # 복원본의 얼굴 높이(px). 출력 149px 에 사진 위치 조정 창 확대 여유 1.6배
FACE_ENOUGH = 149        # 4배로 키워도 얼굴이 출력(149px)보다 작으면 한 번 더 키운다
SECOND_SHRINK = 0.6
MAX_SIDE = 4096          # 복원본 한 변의 한계
STROKE_DIFF = 14         # 주변보다 이만큼 밝거나 어두우면 글자 획으로 본다 (0~255)
FINE_STROKE = 9          # 가는 테두리를 고를 때 비교하는 주변 폭 (원본 픽셀)
FILL_ROOM = 0.6          # 메울 때 참고할 주변 폭 (칸 크기 비율)
FILL_MAX_SIDE = 1024


class Inpainter:
    """LaMa 로 지운 자리를 주변 무늬에 맞춰 메운다"""

    def __init__(self):
        self._device = "cuda" if torch.cuda.is_available() else "cpu"
        self._net = None

    @torch.inference_mode()
    def fill(self, rgb, mask):
        """mask 가 255 인 자리만 새로 그린다. 나머지 픽셀은 원본 그대로 둔다"""
        if self._net is None:
            self._net = torch.jit.load(LAMA_FILE, map_location=self._device).eval()
        h, w = mask.shape
        pad = ((0, -h % 8), (0, -w % 8))
        image = np.pad(rgb, pad + ((0, 0),), mode="symmetric").astype(np.float32) / 255
        hole = (np.pad(mask, pad, mode="symmetric") > 127).astype(np.float32)
        image_tensor = torch.from_numpy(image).permute(2, 0, 1)[None].to(self._device)
        hole_tensor = torch.from_numpy(hole)[None, None].to(self._device)
        drawn = self._net(image_tensor, hole_tensor)[0].permute(1, 2, 0).cpu().numpy()[:h, :w] * 255
        soft = cv2.GaussianBlur(mask, (0, 0), 1.0).astype(np.float32)[..., None] / 255
        soft = np.maximum(soft, (mask > 127)[..., None])
        return np.clip(rgb * (1 - soft) + drawn * soft + 0.5, 0, 255).astype(np.uint8)


def stroke_mask(patch, fine=False):
    """칸 안에서 주변과 밝기가 다른 가는 획(글자 · 그림자)만 고른다. fine 이면 테두리 선만 고른다"""
    size = FINE_STROKE if fine else max(3, int(patch.shape[0] * 0.55) | 1)
    base = np.dstack([cv2.medianBlur(patch[..., c], min(size, 255)) for c in range(3)])
    diff = np.abs(patch.astype(np.int16) - base).max(axis=2)
    mask = (diff > STROKE_DIFF).astype(np.uint8) * 255
    grow = 3 if fine else max(3, int(round(patch.shape[0] * 0.09)) | 1)
    mask = cv2.morphologyEx(mask, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8))
    return cv2.dilate(mask, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (grow, grow)))


def cell_pixels(cell, width, height):
    x0, y0, x1, y1 = cell
    return max(0, int(x0 * width)), max(0, int(y0 * height)), min(width, int(np.ceil(x1 * width))), \
        min(height, int(np.ceil(y1 * height)))


def holes(note, rgb):
    """지울 자리들 (칸, 칸 크기의 마스크). 원본을 바꿔 가며 차례로 메우므로 하나씩 만들어 넘긴다"""
    height, width = rgb.shape[:2]
    for polygon in note.get("others", []):
        points = np.array([[x * width, y * height] for x, y in polygon], np.float32)
        x0, y0 = np.maximum(points.min(axis=0).astype(int), 0)
        x1, y1 = np.minimum(np.ceil(points.max(axis=0)).astype(int), (width, height))
        mask = np.zeros((y1 - y0, x1 - x0), np.uint8)
        cv2.fillPoly(mask, [np.round(points - (x0, y0)).astype(np.int32)], 255)
        yield (x0, y0, x1, y1), mask
    for kind in ("marks", "fine", "fill"):
        for cell in note.get(kind, []):
            x0, y0, x1, y1 = cell_pixels(cell, width, height)
            solid = np.full((y1 - y0, x1 - x0), 255, np.uint8)
            yield (x0, y0, x1, y1), solid if kind == "fill" else stroke_mask(rgb[y0:y1, x0:x1], kind == "fine")


def wipe_marks(rgb, note, inpainter):
    """워터마크 · 다른 사람을 하나씩 메운다. 칸 주변만 잘라 넣어 나머지 사진은 한 픽셀도 바뀌지 않는다"""
    height, width = rgb.shape[:2]
    out = rgb.copy()
    for (x0, y0, x1, y1), hole in holes(note, out):
        room = int(max(x1 - x0, y1 - y0) * FILL_ROOM) + 8
        cx0, cy0, cx1, cy1 = max(0, x0 - room), max(0, y0 - room), min(width, x1 + room), min(height, y1 + room)
        around = out[cy0:cy1, cx0:cx1]
        mask = np.zeros(around.shape[:2], np.uint8)
        mask[y0 - cy0:y1 - cy0, x0 - cx0:x1 - cx0] = hole
        for kept in note.get("keep", []):
            kx0, ky0, kx1, ky1 = cell_pixels(kept, width, height)
            mask[max(0, ky0 - cy0):max(0, ky1 - cy0), max(0, kx0 - cx0):max(0, kx1 - cx0)] = 0
        out[cy0:cy1, cx0:cx1] = fill_at_working_size(around, mask, inpainter)
    if "crop" in note:
        x0, y0, x1, y1 = cell_pixels(note["crop"][0], width, height)
        out = np.ascontiguousarray(out[y0:y1, x0:x1])
    return out


def fill_at_working_size(around, mask, inpainter):
    """LaMa 는 1000px 안팎에서 가장 잘 메운다. 큰 사진은 줄여 메운 뒤 지운 자리만 되돌려 붙인다"""
    k = min(1.0, FILL_MAX_SIDE / max(mask.shape))
    if k == 1.0:
        return inpainter.fill(around, mask)
    size = (int(mask.shape[1] * k), int(mask.shape[0] * k))
    small_mask = (cv2.resize(mask, size, interpolation=cv2.INTER_AREA) > 0).astype(np.uint8) * 255
    drawn = inpainter.fill(cv2.resize(around, size, interpolation=cv2.INTER_AREA), small_mask)
    drawn = cv2.resize(drawn, mask.shape[::-1], interpolation=cv2.INTER_CUBIC).astype(np.float32)
    soft = np.maximum(cv2.GaussianBlur(mask, (0, 0), 1.5), mask).astype(np.float32)[..., None] / 255
    return np.clip(around * (1 - soft) + drawn * soft + 0.5, 0, 255).astype(np.uint8)


def enlarge(rgb, face_height, soften, upscaler):
    """얼굴이 FACE_TARGET 이 되도록 키운다. 두 모델을 반씩 섞어 선은 또렷하게, 피부 결은 자연스럽게 둔다"""
    if soften < 1.0:
        rgb = cv2.resize(rgb, None, fx=soften, fy=soften, interpolation=cv2.INTER_AREA)
        face_height *= soften
    if face_height >= FACE_TARGET:
        return rgb
    big = (upscaler.crisp(rgb) + upscaler.natural(rgb)) / 2
    if face_height * FACTOR < FACE_ENOUGH:
        #한 번으로 모자란 아주 작은 사진. 살짝 줄여 뭉갠 자리를 접은 뒤 한 번 더 키운다
        small = cv2.resize(np.clip(big + 0.5, 0, 255).astype(np.uint8), None, fx=SECOND_SHRINK, fy=SECOND_SHRINK,
                           interpolation=cv2.INTER_AREA)
        big = (upscaler.crisp(small) + upscaler.natural(small)) / 2
        face_height *= FACTOR * SECOND_SHRINK
    k = min(1.0, FACE_TARGET / (face_height * FACTOR), MAX_SIDE / max(big.shape[:2]))
    if k < 1.0:
        big = cv2.resize(big, None, fx=k, fy=k, interpolation=cv2.INTER_AREA)
    return np.clip(big + 0.5, 0, 255).astype(np.uint8)


def load_notes():
    if not os.path.exists(MARKS_FILE):
        return {}
    with open(MARKS_FILE, encoding="utf-8") as f:
        return {k: v for k, v in json.load(f).items() if not k.startswith("_")}


def main():
    sys.stdout.reconfigure(errors="replace")
    parser = argparse.ArgumentParser(description="저화질 · 워터마크 사진 복원")
    parser.add_argument("keys", nargs="*", help="복원할 사진 키")
    parser.add_argument("--golden", action="store_true", help="골든글러브 사진 전부")
    parser.add_argument("--force", action="store_true", help="이미 복원한 사진도 다시")
    args = parser.parse_args()

    sources = photos.find_sources(photos.INPUT_DIR)
    keys = [k for k in sources if k in args.keys or (args.golden and k.endswith(GOLDEN_SUFFIX))]
    missing = sorted(set(args.keys) - set(keys))
    if missing:
        sys.exit(f"input 에 원본이 없습니다: {', '.join(missing)}")

    os.makedirs(photos.RESTORED_DIR, exist_ok=True)
    notes = load_notes()
    detector, inpainter, upscaler = photos.FaceDetector(), Inpainter(), Upscaler()
    started = time.time()
    for i, key in enumerate(keys, 1):
        source = os.path.join(photos.INPUT_DIR, sources[key])
        target = os.path.join(photos.RESTORED_DIR, key + ".png")
        if not (args.force or args.keys) and photos.is_restored(source, target):
            continue
        note = notes.get(key, {})
        rgb = photos.load_rgb(source)
        face_height = note.get("face_height")
        if face_height is None:
            face = photos.find_face(rgb, detector)
            if face is None:
                print(f"  {i}/{len(keys)}  {key}  [실패] 얼굴을 찾지 못함 — restore_marks.json 에 face_height 를 적어 주세요")
                continue
            face_height = face["size"]
        out = enlarge(wipe_marks(rgb, note, inpainter), face_height, note.get("soften", 1.0), upscaler)
        Image.fromarray(out).save(target, compress_level=1)
        print(f"  {i}/{len(keys)}  {key}  {rgb.shape[1]}x{rgb.shape[0]} → {out.shape[1]}x{out.shape[0]}")
    print(f"끝 ({time.time() - started:.0f}초)")


if __name__ == "__main__":
    main()
