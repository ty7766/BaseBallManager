"""
골든글러브 제작 화면의 '아직 모르는 선수' — 타격 자세를 잡은 검회색 인물.
실제 선수 사진을 쓰지 않고 관절 · 윤곽선을 직접 잡아 부위별로 입체 음영을 넣어 그린다 (저장소에 올려도 되는 그림).
선수 사진과 같은 크기 · 같은 자리라 CardView 의 사진 칸에 그대로 들어가고, 사진 셰이더가 금빛 가장자리 빛 · 그림자를 더한다

사용법
    python Design/ui_assets/render_player_silhouette.py [--draft]   (--draft: 절반 해상도로 빨리 확인)

출력
    Assets/Resources/UI/Card/player_silhouette.png   768x960
    Design/ui_assets/_player_silhouette_preview.png  골글 카드에 얹은 확인용 (커밋하지 않음)
"""
import sys
from pathlib import Path

import cv2
import numpy as np
from PIL import Image

PROJECT = Path(__file__).resolve().parents[2]
CARD = PROJECT / "Assets" / "Resources" / "UI" / "Card"
W, H = 768, 960
SS = 1 if "--draft" in sys.argv else 2
LIGHT = np.array([-0.55, -0.62, 0.56])
LIGHT = LIGHT / np.linalg.norm(LIGHT)
#어두운 곳 → 밝은 곳 (검회색). 천 · 헬멧 · 배트가 조금씩 다르다
CLOTH = ((24, 27, 33), (88, 95, 108))
PANTS = ((22, 25, 31), (80, 87, 99))
SKIN = ((28, 31, 37), (98, 105, 117))
HELMET = ((18, 20, 25), (106, 114, 128))
WOOD = ((24, 27, 33), (112, 119, 131))
GLOVE = ((16, 18, 23), (76, 83, 95))

yy, xx = np.mgrid[0:H * SS, 0:W * SS].astype(np.float32) / SS


def spline(points, closed=True, steps=24):
    """제어점을 모두 지나는 부드러운 곡선 (Catmull-Rom)"""
    p = np.array(points, np.float32)
    n = len(p)
    out = []
    for i in range(n if closed else n - 1):
        a, b = p[i], p[(i + 1) % n]
        before = p[(i - 1) % n] if closed or i > 0 else a
        after = p[(i + 2) % n] if closed or i + 2 < n else b
        for t in np.linspace(0, 1, steps, endpoint=False):
            out.append(0.5 * (2 * a + (b - before) * t + (2 * before - 5 * a + 4 * b - after) * t * t
                              + (3 * a - before - 3 * b + after) * t ** 3))
    if not closed:
        out.append(p[-1])
    return np.array(out, np.float32)


def fill(points):
    mask = np.zeros((H * SS, W * SS), np.float32)
    cv2.fillPoly(mask, [np.round(points * SS * 16).astype(np.int32)], 1.0, cv2.LINE_AA, shift=4)
    return mask


def limb(joints):
    """(x, y, 반지름) 관절을 잇는 굵기가 변하는 팔다리. 관절 사이는 매끈하게 이어진다"""
    path = spline([(x, y) for x, y, _ in joints], closed=False, steps=40)
    radii = np.interp(np.linspace(0, len(joints) - 1, len(path)), range(len(joints)), [r for _, _, r in joints])
    mask = np.zeros((H * SS, W * SS), np.float32)
    for (x, y), r in zip(path, radii):
        cv2.circle(mask, (int(round(x * SS * 16)), int(round(y * SS * 16))), int(round(r * SS * 16)), 1.0, -1, cv2.LINE_AA, shift=4)
    return mask


def line(points, width, soft=0.6):
    """천의 재봉선 · 접힌 자국 한 줄 (0~1)"""
    mask = np.zeros((H * SS, W * SS), np.float32)
    path = np.round(spline(points, closed=False) * SS * 16).astype(np.int32)
    cv2.polylines(mask, [path], False, 1.0, max(1, int(round(width * SS))), cv2.LINE_AA, shift=4)
    return cv2.GaussianBlur(mask, (0, 0), soft * SS)


class Figure:
    def __init__(self):
        self.rgb = np.zeros((H * SS, W * SS, 3), np.float32)
        self.alpha = np.zeros((H * SS, W * SS), np.float32)

    def add(self, mask, tone, depth, bump=None, gloss=0.0, contact=0.55, dark=None):
        """부위 하나를 위에 얹는다. depth = 둥글게 부푼 두께(px), contact = 아래 부위에 지는 그림자"""
        inside = cv2.distanceTransform((mask > 0.5).astype(np.uint8), cv2.DIST_L2, 5) / SS
        t = np.clip(inside / depth, 0, 1)
        height = np.sqrt(np.clip(1 - (1 - t) ** 2, 0, 1)) * depth
        height = cv2.GaussianBlur(height, (0, 0), 3.2 * SS)
        if bump is not None:
            height = height + bump
        gy, gx = np.gradient(height, 1 / SS)
        norm = np.sqrt(gx ** 2 + gy ** 2 + 1)
        nx, ny, nz = -gx / norm, -gy / norm, 1 / norm
        diffuse = np.clip(nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2], 0, 1)
        half = LIGHT + np.array([0, 0, 1])
        half = half / np.linalg.norm(half)
        spec = np.clip(nx * half[0] + ny * half[1] + nz * half[2], 0, 1) ** 38 * gloss
        #오른쪽 아래 가장자리로 도는 약한 반사광 — 어두운 쪽 윤곽이 뭉개지지 않는다
        bounce = np.clip(nx * 0.7 + ny * 0.45, 0, 1) ** 2 * 0.16
        shade = np.clip(diffuse ** 1.5 * 0.95 + bounce, 0, 1)
        if dark is not None:
            shade = shade * (1 - np.clip(dark, 0, 1))
        low, high = (np.array(c, np.float32) / 255 for c in tone)
        color = low + (high - low) * shade[..., None] + spec[..., None] * 0.55
        if contact > 0:
            shadow = cv2.GaussianBlur(mask, (0, 0), 9 * SS)
            shadow = np.roll(shadow, (7 * SS, 6 * SS), (0, 1)) * contact
            self.rgb *= 1 - shadow[..., None]
        self.rgb = self.rgb * (1 - mask[..., None]) + color * mask[..., None]
        self.alpha = self.alpha + mask * (1 - self.alpha)


def crease(strokes):
    """옷 주름 — (점들, 폭, 깊이) 획을 부드러운 골로 판다. 옆에 살짝 솟은 결이 생기게 두 번 흐린다"""
    bump = np.zeros((H * SS, W * SS), np.float32)
    for points, width, deep in strokes:
        groove = line(points, width, width * 0.55)
        bump += cv2.GaussianBlur(groove, (0, 0), width * 1.5 * SS) * deep * 1.3 - groove * deep
    return bump


def fist(cx, cy, wide, tall):
    """배트를 감싼 주먹 — 배트와 직각으로 놓인 둥근 사각"""
    along, across = np.array([0.527, -0.85]), np.array([0.85, 0.527])
    shape = [(-0.5, -0.38), (-0.3, -0.5), (0.3, -0.5), (0.52, -0.3), (0.52, 0.3), (0.3, 0.5), (-0.3, 0.5), (-0.5, 0.38)]
    return fill(spline([tuple(np.array([cx, cy]) + across * u * wide + along * v * tall) for u, v in shape]))


def knuckles(cx, cy, wide, tall):
    along, across = np.array([0.527, -0.85]), np.array([0.85, 0.527])
    c = np.array([cx, cy])
    out = np.zeros((H * SS, W * SS), np.float32)
    for v in (-0.24, 0.0, 0.24):
        out = np.maximum(out, line([tuple(c + across * -0.3 * wide + along * v * tall), tuple(c + across * 0.42 * wide + along * v * tall)], 1.8, 0.8))
    return out * 0.55


def draw():
    f = Figure()

    #하체 — 엉덩이와 두 다리를 한 덩어리로 부풀린다. 발은 카드 아래 물감 띠에 가려 무릎 아래까지만
    hips = fill(spline([(300, 580), (286, 622), (276, 680), (330, 716), (404, 712), (476, 716), (536, 684), (524, 622), (506, 580), (404, 570)]))
    back_leg = limb([(462, 640, 70), (516, 742, 64), (560, 850, 52), (584, 990, 44)])
    front_leg = limb([(346, 640, 72), (290, 748, 67), (240, 858, 54), (214, 990, 44)])
    legs = np.maximum(np.maximum(hips, back_leg), front_leg)
    pants_folds = crease([([(404, 640), (380, 684), (336, 712)], 7, 5), ([(408, 640), (436, 686), (484, 716)], 7, 5),
                          ([(402, 664), (366, 716), (318, 756)], 6, 4), ([(412, 664), (450, 720), (502, 764)], 6, 4),
                          ([(222, 842), (262, 852), (292, 838)], 6, 4), ([(584, 836), (548, 850), (520, 838)], 6, 4),
                          ([(296, 610), (316, 650), (318, 700)], 5, 3), ([(514, 610), (494, 652), (494, 704)], 5, 3)])
    fly = line([(404, 604), (407, 650), (402, 694)], 2.0) * 0.45
    f.add(legs, PANTS, 58, pants_folds, contact=0, dark=np.maximum(fly, line([(404, 694), (404, 720)], 5, 3) * 0.5))

    #상의 몸통 — 어깨에서 허리로 좁아진다. 허리띠 위에서 옷이 살짝 부푼다
    torso = fill(spline([(338, 292), (292, 312), (262, 360), (262, 430), (288, 506), (296, 556), (306, 588), (404, 596), (500, 590),
                         (510, 556), (508, 500), (534, 420), (538, 350), (486, 304), (430, 290)]))
    shirt_folds = crease([([(300, 450), (346, 486), (396, 500)], 8, 6), ([(292, 482), (340, 528), (398, 546)], 8, 6), ([(300, 526), (344, 562), (384, 576)], 6, 4),
                          ([(520, 440), (478, 482), (420, 500)], 8, 6), ([(512, 478), (468, 526), (416, 548)], 8, 6), ([(506, 524), (468, 560), (428, 576)], 6, 4),
                          ([(420, 392), (404, 440), (398, 480)], 7, 3)])
    placket = np.maximum(line([(378, 312), (388, 400), (396, 490), (402, 580)], 2.0) * 0.5, line([(392, 312), (402, 400), (410, 490), (416, 580)], 1.4) * 0.25)
    f.add(torso, CLOTH, 78, shirt_folds, contact=0.4, dark=placket)
    for x, y in ((392, 366), (397, 420), (402, 474), (407, 528)):
        f.add(limb([(x, y, 4.2), (x + 0.5, y, 4.2)]), HELMET, 4, gloss=0.5, contact=0)
    belt = fill(spline([(300, 578), (352, 586), (404, 588), (456, 587), (508, 580), (511, 604), (456, 612), (404, 613), (350, 611), (296, 602)]))
    f.add(belt, ((10, 12, 16), (74, 81, 94)), 5, contact=0.45)
    f.add(fill(spline([(388, 586), (420, 586), (423, 600), (420, 614), (388, 614), (385, 600)])), HELMET, 6, gloss=0.7, contact=0.2)

    #목 · 옷깃
    f.add(limb([(372, 246, 36), (382, 304, 40)]), SKIN, 34, contact=0.4)
    f.add(fill(spline([(328, 298), (352, 322), (384, 330), (420, 318), (440, 292), (448, 304), (424, 334), (384, 346), (346, 336), (320, 310)])), CLOTH, 8, contact=0.4)

    #얼굴 — 왼쪽(투수 쪽)을 보는 옆모습
    face = fill(spline([(318, 176), (302, 198), (300, 212), (287, 233), (298, 240), (296, 250), (301, 257), (299, 264), (303, 277), (320, 291),
                        (350, 284), (378, 262), (398, 226), (396, 180), (356, 158)]))
    f.add(face, SKIN, 34, contact=0.45, dark=np.maximum(line([(304, 206), (322, 210)], 5, 4) * 0.5, line([(300, 257), (314, 258)], 1.6, 0.8) * 0.5))

    #헬멧 — 둥근 판 · 귀 덮개 · 챙
    shell = fill(spline([(296, 190), (298, 150), (324, 112), (368, 96), (412, 108), (442, 146), (446, 196), (430, 238), (410, 262),
                         (384, 264), (374, 240), (370, 212), (340, 198)]))
    f.add(shell, HELMET, 58, gloss=0.9, contact=0.5, dark=line([(300, 178), (350, 190), (372, 208)], 2.4) * 0.35)
    f.add(fill(spline([(312, 176), (276, 180), (240, 194), (236, 203), (268, 205), (306, 203), (344, 202), (352, 188)])), HELMET, 12, gloss=0.6, contact=0.45)
    f.add(limb([(402, 226, 8), (403, 227, 8)]), ((6, 7, 10), (30, 34, 41)), 8, contact=0)

    #배트 — 어깨 뒤에서 오른쪽 위로
    f.add(limb([(486, 352, 12), (489, 347, 11)]), WOOD, 10, gloss=0.6, contact=0.3)
    f.add(limb([(492, 342, 8), (536, 270, 8.5), (586, 190, 12), (636, 110, 19), (668, 58, 21), (675, 47, 18)]), WOOD, 17, gloss=0.8, contact=0.3)

    #뒤쪽 팔(오른쪽) — 팔꿈치를 들고 손은 배트에. 소매는 팔꿈치 앞에서 끝난다
    f.add(limb([(548, 372, 33), (590, 366, 31), (584, 326, 27), (546, 294, 21)]), SKIN, 28, contact=0.35)
    back_sleeve = fill(spline([(462, 302), (510, 308), (560, 326), (578, 340), (574, 376), (562, 412), (520, 424), (484, 432), (470, 380)]))
    f.add(back_sleeve, CLOTH, 46, crease([([(494, 420), (512, 384), (546, 360)], 7, 5), ([(480, 400), (494, 360), (520, 338)], 6, 4)]), contact=0.5,
          dark=line([(568, 338), (564, 376), (552, 412)], 2.0) * 0.45)

    #앞쪽 팔(왼쪽) — 가슴을 가로질러 배트 손잡이로
    f.add(limb([(326, 446, 37), (392, 418, 33), (456, 366, 26), (500, 330, 20)]), SKIN, 30, contact=0.55)
    front_sleeve = fill(spline([(352, 290), (312, 298), (276, 322), (254, 366), (250, 412), (268, 452), (300, 478), (330, 480), (352, 458), (366, 424), (366, 384), (376, 334)]))
    f.add(front_sleeve, CLOTH, 40, crease([([(268, 440), (302, 414), (350, 404)], 9, 5), ([(256, 398), (292, 372), (344, 362)], 9, 4), ([(290, 462), (318, 442), (352, 430)], 7, 4)]),
          contact=0.45, dark=line([(286, 462), (318, 470), (340, 450), (355, 420)], 2.0) * 0.45)

    #배트를 쥔 두 손 (장갑)
    for cx, cy, wide, tall in ((526, 286, 54, 42), (504, 324, 56, 44)):
        f.add(fist(cx, cy, wide, tall), GLOVE, 17, contact=0.45, dark=knuckles(cx, cy, wide, tall))
    return f


def save(f):
    alpha = np.clip(f.alpha, 0, 1)
    rgba = np.dstack([np.clip(f.rgb, 0, 1), alpha])
    #가장자리 색이 검게 번지지 않도록 알파를 곱한 채 줄인 뒤 되돌린다
    rgba[..., :3] *= alpha[..., None]
    small = cv2.resize(rgba, (W, H), interpolation=cv2.INTER_AREA)
    a = np.maximum(small[..., 3:4], 1e-4)
    small[..., :3] = np.where(small[..., 3:4] > 0.002, small[..., :3] / a, 0.1)
    image = Image.fromarray((np.clip(small, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA")
    image.save(CARD / "player_silhouette.png", optimize=True)
    print("player_silhouette.png", image.size)
    return image


def preview(figure):
    size = (1398, 1957)

    def layer(name):
        return Image.open(CARD / f"{name}.png").convert("RGBA").crop((0, 0) + size)

    card = Image.alpha_composite(layer("card_base_goldenglove"), layer("card_ov_goldenglove"))
    photo = figure.resize((1512, 1891), Image.LANCZOS)
    shadow = Image.new("RGBA", photo.size, (34, 21, 3, 255))
    shadow.putalpha(photo.getchannel("A").point(lambda v: int(v * 0.8)))
    for img, at in ((shadow, (-31, 217)), (photo, (-57, 185))):
        moved = Image.new("RGBA", size, (0, 0, 0, 0))
        moved.paste(img, at)
        card = Image.alpha_composite(card, moved)
    card = Image.alpha_composite(card, layer("card_fg_goldenglove"))
    card.resize((699, 978), Image.LANCZOS).convert("RGB").save(Path(__file__).resolve().parent / "_player_silhouette_preview.png")


if __name__ == "__main__":
    preview(save(draw()))
