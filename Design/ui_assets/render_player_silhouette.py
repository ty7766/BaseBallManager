"""
골든글러브 제작 화면의 '아직 모르는 선수' — 모자를 쓰고 정면을 보고 선 선수의 평면(2D) 실루엣.
실제 선수 사진을 쓰지 않고 윤곽선을 직접 그린 그림이라 저장소에 올려도 된다.
안쪽 선 · 음영 없이 검회색 한 가지로 채운다. 픽토그램처럼 굳어 보이지 않게 어깨 · 팔은 좌우를 조금씩 다르게 그린다.
선수 사진과 같은 크기 · 같은 자리라 CardView 의 사진 칸에 그대로 들어간다 (금빛 가장자리 · 그림자는 사진 셰이더가 더한다)

사용법
    python Design/ui_assets/render_player_silhouette.py

출력
    Assets/Resources/UI/Card/player_silhouette.png   768x960
    Design/ui_assets/_player_silhouette_preview.png  골글 카드에 얹은 확인용 (커밋하지 않음)
"""
from pathlib import Path

import cv2
import numpy as np
from PIL import Image

PROJECT = Path(__file__).resolve().parents[2]
CARD = PROJECT / "Assets" / "Resources" / "UI" / "Card"
W, H = 768, 960
SS = 4
CENTER_X = W / 2
BODY = (34, 35, 38)

#윤곽 (가운데에서 떨어진 거리, y). 세 번째 값 1 은 꺾인 모서리. 모자 꼭대기에서 화면 오른쪽으로 한 바퀴 돈다.
#정면 비율 (머리 너비 172 기준): 목 0.7배 · 어깨 2.7배 · 위팔 0.64배. 팔꿈치에서 살짝 좁아졌다가 아래팔에서 다시 굵어진다
#정면에서 본 모자 챙은 귀와 비슷한 너비까지만 나온다. 더 넓으면 헬멧처럼 보인다
CONTOUR = [
    #모자 꼭지 · 오른쪽 · 챙 · 귀 · 턱
    (0, 28), (9, 29), (12, 34, 1), (40, 39), (65, 58), (79, 88), (84, 118), (86, 130, 1), (97, 147), (93, 154), (79, 155, 1), (78, 170, 1), (85, 172), (86, 188), (81, 203), (75, 208, 1), (71, 226), (62, 243),
    #오른쪽 목 · 어깨 · 소매
    (60, 262), (68, 282), (100, 300), (150, 317), (194, 335), (225, 364), (242, 404), (254, 452), (268, 506), (282, 556, 1), (274, 568), (266, 573, 1),
    #오른쪽 팔 바깥 · 안쪽
    (274, 610), (280, 650), (283, 688), (293, 730), (297, 772), (294, 824), (287, 884), (282, 990, 1), (208, 990, 1), (204, 890), (197, 830), (189, 772), (182, 728), (179, 688), (172, 644), (161, 598, 1),
    #몸통 오른쪽 · 아래 · 몸통 왼쪽
    (158, 640), (153, 690), (152, 736), (157, 790), (165, 860), (170, 990, 1), (-171, 990, 1), (-166, 860), (-158, 792), (-153, 738), (-154, 692), (-159, 644), (-162, 604, 1),
    #왼쪽 팔 안쪽 · 바깥
    (-174, 650), (-182, 694), (-186, 734), (-193, 778), (-201, 834), (-208, 892), (-212, 990, 1), (-286, 990, 1), (-291, 886), (-298, 828), (-301, 776), (-297, 734), (-287, 692), (-283, 654), (-276, 614), (-267, 577, 1),
    #왼쪽 소매 · 어깨 · 목
    (-276, 572), (-284, 560, 1), (-270, 510), (-256, 456), (-244, 408), (-227, 368), (-196, 338), (-151, 319), (-100, 301), (-68, 282), (-60, 262),
    #왼쪽 턱 · 귀 · 챙 · 모자 · 꼭지
    (-62, 243), (-71, 226), (-75, 208, 1), (-81, 203), (-86, 188), (-85, 172), (-78, 170, 1), (-79, 155, 1), (-93, 154), (-97, 147), (-86, 130, 1), (-84, 118), (-79, 88), (-65, 58), (-40, 39), (-12, 34, 1), (-9, 29),
]


def outline(points, steps=20):
    """제어점을 모두 지나는 닫힌 윤곽선. (x, y) 는 부드럽게, (x, y, 1) 은 꺾인 모서리로 지난다"""
    p = np.array([q[:2] for q in points], np.float32)
    corner = [len(q) > 2 for q in points]
    n = len(p)
    out = []
    for i in range(n):
        j = (i + 1) % n
        a, b = p[i], p[j]
        #모서리에서는 곡선을 끊는다 — 이웃 점을 보지 않고 다음 점을 향해 곧게 나간다
        start = (b - a) if corner[i] else (b - p[i - 1]) * 0.5
        end = (b - a) if corner[j] else (p[(j + 1) % n] - a) * 0.5
        for t in np.linspace(0, 1, steps, endpoint=False):
            out.append((2 * t ** 3 - 3 * t ** 2 + 1) * a + (t ** 3 - 2 * t ** 2 + t) * start
                       + (-2 * t ** 3 + 3 * t ** 2) * b + (t ** 3 - t ** 2) * end)
    return np.array(out, np.float32)


def draw():
    mask = np.zeros((H * SS, W * SS), np.uint8)
    path = (outline(CONTOUR) + (CENTER_X, 0)) * SS * 16
    cv2.fillPoly(mask, [np.round(path).astype(np.int32)], 255, cv2.LINE_AA, shift=4)
    return cv2.resize(mask, (W, H), interpolation=cv2.INTER_AREA)


def save(alpha):
    image = Image.new("RGBA", (W, H), BODY + (255,))
    image.putalpha(Image.fromarray(alpha))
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
