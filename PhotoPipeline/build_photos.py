"""
선수 사진 일괄 처리 — 배경 제거 + 얼굴 기준 정렬 + 768x960 저장 (+ 그리드용 320x400 썸네일)

사용법
    python build_photos.py                       input/ 전체 (이미 만든 것은 건너뜀)
    python build_photos.py --force               전부 다시 만든다
    python build_photos.py --only 김도영_기아      지정한 키만 다시 만든다 (여러 개 가능)
    python build_photos.py --install             만든 PNG를 Unity Resources/Photos 로 복사까지 한다
    python build_photos.py --adjusted            photo_adjust.json 에 있는 사진만 다시 만든다 (조정표를 고친 뒤)
    python build_photos.py --cutout 김도영_기아    [사진 위치 조정 창 전용] 틀에 맞춰 자르기 전 누끼를 cutout/ 에 만든다
    python build_photos.py --move 김도영_기아 1.1 -0.05 0.02
                                                [사진 위치 조정 창 전용] 지금 사진을 키우고 옮긴 자리를 조정표에 적고 다시 만들어 설치한다

폴더
    restored/       복원본 (restore_photos.py 가 만든다). 여기 있으면 input/ 의 원본 대신 쓴다
    input/          원본 사진. 파일명(확장자 제외)이 곧 사진 키다 — `이름_팀` (골든글러브는 `이름_팀_골글`)
    output/         768x960 PNG + thumb/(320x400) + review.html(검수 시트) + report.csv
    cutout/         틀에 맞춰 자르기 전 누끼 (사진 위치 조정 창용). 지워도 필요할 때 다시 만든다
    models/         얼굴 검출 모델(YuNet 0.2MB). 없으면 첫 실행 때 자동으로 받는다

필요한 것
    pip install "rembg[cpu]" opencv-python pillow pymatting
    배경 제거 모델(BiRefNet-portrait 973MB)은 rembg가 첫 실행 때 ~/.u2net 에 받는다

규격 (경기_UI_명세.md 3-2 · 프레이밍 B안 = 머리~허벅지)
    768 x 960 · 얼굴 박스 높이 15.5% · 눈높이 세로 21% · 아래 13%는 서서히 투명하게
    가로는 얼굴을 50%에 두되 몸통 무게중심 쪽으로 최대 18%까지 당긴다 (달리는 자세가 한쪽으로 쏠리지 않게)
    크기는 얼굴로만 정한다. 보이는 몸 길이로 맞추면 원본이 어디서 잘렸느냐에 따라 카드마다 크기가 달라진다
    원본이 다리 쪽에서 끝나 끊긴 선이 카드 이름 띠 위로 보이면, 끊긴 선이 띠 뒤로 숨을 때까지 내리고 키운다
    사진별 손보기(확대 · 축소 · 상하좌우)는 photo_adjust.json — 자동 정렬 뒤에 얹고, 그다음 끊긴 선 숨기기를 한다
    뿌옇거나 바랜 옛날 사진은 photo_adjust.json 의 "tone" 으로 색 · 밝기 · 선명도를 맞춘다 (photo_tone.py)
"""

import argparse
import csv
import filecmp
import html
import json
import os
import re
import shutil
import sys
import time
import urllib.parse
import urllib.request
from collections import namedtuple

import cv2
import numpy as np
from PIL import Image, ImageOps

from photo_tone import apply_tone

# rembg·pymatting은 불러오는 데만 5초가 걸려 쓰는 곳에서 부른다 (fetch_photos가 얼굴 검출만 빌려 쓴다)

# --- 납품 규격 (경기_UI_명세.md 3-2 · 프레이밍 B안, 작성자 확정 2026-11-03) ---
OUT_W, OUT_H = 768, 960
THUMB_W, THUMB_H = 320, 400   # 그리드·라인업 같은 작은 카드용
EYE_LINE = 0.21          # 눈 중심이 오는 세로 위치
HEAD_MARGIN = 0.03       # 머리(모자·헬멧 포함) 위 최소 여백
FACE_RATIO = 0.155       # 얼굴 박스 높이 / 출력 높이. 눈 아래로 얼굴 5.1개 = 허벅지까지 보인다
FADE_START = 0.87       # 이 높이부터 아래로 알파가 0까지 떨어진다 (카드 하단 이름 그림자에 녹아든다)
MAX_SHRINK = 0.85        # 모자·헬멧이 여백을 넘을 때 줄일 수 있는 한계. 더 필요하면 줄이지 않고 경고만 한다
FACE_SCORE_MARGIN = 0.08  # 주인공 후보 = 가장 확실한 얼굴과 신뢰도 차이가 이 안인 얼굴. 그중 가장 큰 것을 고른다
MARKED_FACE_ASPECT = 0.75   # 직접 적은 얼굴의 폭 / 높이 (검출된 얼굴들의 보통 비율)
BODY_PULL = 0.6          # 얼굴 대신 몸통 쪽으로 가로 중심을 당기는 비율. 달리는 자세처럼 몸이 한쪽에 쏠린 사진용
MAX_BODY_SHIFT = 0.18    # 가로로 옮기는 한계 (출력 폭 비율). 얼굴이 32~68% 안에 머문다
#원본이 다리 쪽에서 끝나면 그 끊긴 선을 이 높이 아래로 보낸다. 카드 하단 이름 띠가 사진 높이 79~85% 부터 가린다
CUT_HIDE_LINE = 0.88
AUTO_DOWN_MAX = 0.06     # 끊긴 선을 숨길 때 먼저 내리는 한계 (출력 높이 비율). 나머지는 확대로
AUTO_ZOOM_MAX = 1.6      # 끊긴 선을 숨길 때 키우는 한계 (얼굴 기준 배율 대비)
AUTO_HEAD_ROOM = 0.02    # 키우다 머리가 위로 넘치지 않게 남기는 여백
#사진별 손보기 — {"키": {"zoom": 1.1, "down": 0.04, "right": -0.02, "face": 3, "erase": [[x0, y0, x1, y1]], "bat": true}}.
#zoom 은 배율, down · right 는 출력 높이 · 폭 비율, face 는 주인공 얼굴 검출 순번, erase 는 지울 칸(출력 비율),
#bat 은 인물 모델이 지운 배트를 사물 모델 누끼로 되살린다.
#add 는 모델이 놓친 배트 · 팔을 두른 다각형 [[x, y], ...] 목록(누끼 전 사진 비율 0~1). 그 안을 그대로 살린다.
#cut 은 반대로 누끼에서 도려낼 다각형 목록. 비율 기준이 사진이라 위치를 옮겨도 함께 따라간다 (erase 는 출력 기준).
#hand 는 Unity 사진 위치 조정 창에서 맞춘 사진(값 = 그때 원본 파일 크기). 자동 정렬을 끄고 zoom · down · right 를 그대로 쓴다
ADJUST_FILE = "photo_adjust.json"
#인물 모델(birefnet-portrait)은 손에 든 배트를 배경으로 지운다. "bat" 사진만 이 모델 누끼를 겹친다
OBJECT_MODEL = "isnet-general-use"

# --- 검수 경고 기준 ---
UPSCALE_WARN = 1.3       # 원본을 이 배율 넘게 키우면 흐려지기 시작한다
UPSCALE_BAD = 2.0
BOTTOM_CUT_OK = CUT_HIDE_LINE   # 원본 하단 끝이 이 높이보다 아래면 카드 하단 바에 가려져 괜찮다

ROOT = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.path.dirname(ROOT)
INPUT_DIR = os.path.join(ROOT, "input")
#restore_photos.py 가 워터마크를 지우고 키운 사진. 있으면 input/ 대신 쓴다
RESTORED_DIR = os.path.join(ROOT, "restored")
UNITY_PHOTOS = os.path.join(PROJECT, "Assets", "Resources", "Photos")
CARD_ART = os.path.join(PROJECT, "Assets", "Resources", "UI", "Card")
MODEL_DIR = os.path.join(ROOT, "models")
YUNET_FILE = "face_detection_yunet_2023mar.onnx"
YUNET_URL = "https://github.com/opencv/opencv_zoo/raw/main/models/face_detection_yunet/" + YUNET_FILE
REPORT_FILE = "_report.json"

REFINE_SIZE = 320        # 2차 검출 때 얼굴 조각 크기. 얼굴 박스가 약 145px이 된다
POINT_X = [0, 4, 6, 8, 10, 12]   # YuNet 결과에서 x 좌표 열 (박스 · 눈 · 눈 · 코 · 입꼬리 · 입꼬리)
POINT_Y = [1, 5, 7, 9, 11, 13]

EXTS = (".jpg", ".jpeg", ".png", ".webp", ".bmp")
#파일명은 한글 `이름_팀` 이다. 경로에 못 쓰는 문자만 거른다
KEY_RULE = re.compile(r'^[^\/:*?"<>|]+$')

SEVERE, CAUTION = 2, 1   # 검수 등급: 2 = 반드시 확인 / 1 = 확인 권장

# --- 사진 위치 조정 창 (Unity Assets/Editor/PhotoAdjust) ---
CUTOUT_DIR = os.path.join(ROOT, "cutout")
CUTOUT_DETAIL = 1.5      # 창에서 키워 봐도 흐리지 않게 출력보다 촘촘히 만든다 (원본 해상도까지만)
CUTOUT_MAX_SIDE = 2048
CUTOUT_ROOM = 0.1        # 창에서 옮길 여유. 남은 누끼가 이보다 좁으면 다시 오려 낸다 (출력 비율)

#원본에서 오려 낸 선수. eye · top 은 region 좌표, origin 은 region 이 원본에서 시작하는 자리
Subject = namedtuple("Subject", "region alpha origin image_size eye top face base_scale")
#출력 틀. scale = 원본 대비 배율, down = 눈높이에서 내린 양, shift = 얼굴이 가운데에서 왼쪽으로 간 양 (출력 비율),
#cut_fix = 끊긴 선을 숨기느라 자동으로 더한 배율 · 내림 (없으면 None)
Frame = namedtuple("Frame", "scale down shift cut_fix")


def apply_bottom_fade(image):
    """카드 하단에서 사진이 서서히 사라지게 알파를 깎는다.
    명세의 card_mask_photo 와 같은 구간(사진 높이의 87%~100%)을 쓴다.
    런타임에 마스크를 덧씌우면 Unity Mask 가 계단처럼 잘려 여기서 구워 넣는다"""
    h = image.shape[0]
    start = int(h * FADE_START)

    if start >= h - 1:
        return

    ramp = np.linspace(1.0, 0.0, h - start, dtype=np.float32)
    image[start:, :, 3] = (image[start:, :, 3].astype(np.float32) * ramp[:, None]).astype(np.uint8)


class FaceDetector:
    """YuNet 얼굴 검출. Haar와 달리 눈·코·입 좌표를 줘서 눈높이를 추정 없이 바로 맞춘다"""

    def __init__(self):
        path = os.path.join(MODEL_DIR, YUNET_FILE)
        if not os.path.exists(path):
            os.makedirs(MODEL_DIR, exist_ok=True)
            print(f"얼굴 검출 모델을 받는 중 ({YUNET_FILE}, 0.2MB)")
            urllib.request.urlretrieve(YUNET_URL, path)
        self._net = cv2.FaceDetectorYN.create(path, "", (320, 320), 0.6, 0.3, 5000)

    def detect(self, rgb):
        """원본 좌표계 얼굴 배열 (N x 15). 큰 사진은 줄여서 찾고 좌표만 되돌린다"""
        bgr = cv2.cvtColor(rgb, cv2.COLOR_RGB2BGR)
        longest = max(bgr.shape[:2])
        tried = set()
        # 보통 크기 → 얼굴이 아주 큰 클로즈업 → 얼굴이 아주 작은 원경 순서로 시도
        for max_side in (1280, 640, 2560):
            k = min(1.0, max_side / longest)
            if k in tried:
                continue
            tried.add(k)
            img = bgr if k == 1.0 else cv2.resize(bgr, None, fx=k, fy=k, interpolation=cv2.INTER_AREA)
            self._net.setInputSize((img.shape[1], img.shape[0]))
            _, faces = self._net.detect(img)
            if faces is not None and len(faces) > 0:
                faces = faces.copy()
                faces[:, :14] /= k
                return faces
        return None

    def refine(self, rgb, face):
        """얼굴 주변을 일정한 크기로 잘라 한 번 더 찾는다.
        원본 해상도와 상관없이 얼굴 박스 높이가 1% 안쪽으로 일정해진다 (15° 기운 얼굴 포함 실측)"""
        x, y, w, h = face[:4]
        cx, cy = x + w / 2, y + h / 2
        k = REFINE_SIZE / (max(w, h) * 2.2)
        matrix = np.float32([[k, 0, REFINE_SIZE / 2 - cx * k], [0, k, REFINE_SIZE / 2 - cy * k]])
        interp = cv2.INTER_AREA if k < 1 else cv2.INTER_CUBIC
        patch = cv2.warpAffine(rgb, matrix, (REFINE_SIZE, REFINE_SIZE), flags=interp,
                               borderMode=cv2.BORDER_REPLICATE)
        self._net.setInputSize((REFINE_SIZE, REFINE_SIZE))
        _, found = self._net.detect(cv2.cvtColor(patch, cv2.COLOR_RGB2BGR))
        if found is None or len(found) == 0:
            return face

        # 조각 한가운데 있는 얼굴이 방금 고른 그 얼굴이다
        centers = found[:, 0:2] + found[:, 2:4] / 2
        best = found[int(np.argmin(np.linalg.norm(centers - REFINE_SIZE / 2, axis=1)))].copy()
        back = cv2.invertAffineTransform(matrix)
        points = np.stack([best[POINT_X], best[POINT_Y], np.ones(len(POINT_X))])
        best[POINT_X], best[POINT_Y] = back @ points
        best[2:4] /= k
        return best


class Segmenter:
    """rembg 배경 제거. 알파만 받고 합성은 직접 한다"""

    def __init__(self, model):
        self.model = model
        self._session = None
        self._object_session = None

    def alpha(self, rgb):
        """인물 누끼. 저장해 둔 누끼만 쓰는 실행에서는 모델을 열지 않도록 처음 쓸 때 연다"""
        if self._session is None:
            self._session = self._open(self.model)
        return self._mask(rgb, self._session)

    def object_alpha(self, rgb):
        """사물 모델 누끼 — 배트처럼 인물 모델이 지우는 장비용. 처음 쓸 때 모델을 연다"""
        if self._object_session is None:
            self._object_session = self._open(OBJECT_MODEL)
        return self._mask(rgb, self._object_session)

    def _open(self, model):
        from rembg import new_session
        return new_session(model)

    def _mask(self, rgb, session):
        from rembg import remove
        mask = remove(Image.fromarray(rgb), session=session, only_mask=True)
        return np.asarray(mask, dtype=np.uint8)


def added_time(path):
    """폴더에 넣은 때. 받은 파일은 수정 시각이 옛날일 수 있어 만든 시각(Windows 는 폴더에 들어온 때)도 본다"""
    stat = os.stat(path)
    return max(stat.st_mtime, stat.st_ctime)


def find_sources(in_dir):
    """폴더의 사진들 {키: 파일명}. 확장자만 다른 새 사진을 올리면 이전 사진과 함께 남으므로 나중에 넣은 것을 쓴다"""
    sources = {}
    for name in sorted(os.listdir(in_dir)):
        if not name.lower().endswith(EXTS):
            continue
        key = os.path.splitext(name)[0]
        if key in sources:
            old, new = sorted((sources[key], name), key=lambda f: added_time(os.path.join(in_dir, f)))
            print(f"[알림] 키 중복: {old} 대신 나중에 넣은 {new} 를 씁니다")
            name = new
        sources[key] = name
    return sources


def is_restored(source, restored):
    """쓸 수 있는 복원본인지. 원본을 새로 넣었으면(복원보다 나중) 옛 복원본은 쓰지 않는다"""
    return os.path.exists(restored) and os.path.getmtime(restored) >= added_time(source)


def source_path(in_dir, name):
    """누끼를 딸 사진 경로. 복원본이 있으면 복원본, 없으면 넣은 원본"""
    source = os.path.join(in_dir, name)
    restored = os.path.join(RESTORED_DIR, os.path.splitext(name)[0] + ".png")
    return restored if is_restored(source, restored) else source


def load_rgb(path):
    """EXIF 회전을 반영한 RGB 배열"""
    with Image.open(path) as img:
        return np.asarray(ImageOps.exif_transpose(img).convert("RGB"))


def pick_face(faces, detector, rgb, forced=None):
    """확실한 얼굴들 중 가장 큰 것을 주인공으로 고르고, 다시 찾아 정밀한 눈·입 좌표를 얻는다.
    크기 × 신뢰도로 고르면 뒤쪽 광고판 큰 글자(한준수 사진의 "원", 신뢰도 0.74)가 진짜 얼굴(0.92)을 이긴다.
    관중 · 광고판을 잡는 사진은 photo_adjust.json 의 "face"(검출 순번)로 주인공을 직접 정한다"""
    areas = faces[:, 2] * faces[:, 3]
    scores = faces[:, 14]
    sure = scores >= scores.max() - FACE_SCORE_MARGIN
    main = int(np.argmax(np.where(sure, areas, -1.0)))
    if forced is not None and 0 <= int(forced) < len(faces):
        main = int(forced)
    f = detector.refine(rgb, faces[main])
    return {
        "eye": (f[4:6] + f[6:8]) / 2,
        "size": float(f[3]),
        "width": float(f[2]),
        "others": int(np.sum(areas >= areas[main] * 0.25)) - 1,
    }


def find_face(rgb, detector, forced=None):
    """주인공 얼굴. 헬멧 보호대에 가려 검출이 안 되는 사진은 "face" 에 [눈 x, 눈 y, 얼굴 높이](원본 픽셀)를 적어 준다"""
    if isinstance(forced, list):
        x, y, size = (float(v) for v in forced)
        return {"eye": np.array([x, y]), "size": size, "width": size * MARKED_FACE_ASPECT, "others": 0}
    faces = detector.detect(rgb)
    return None if faces is None else pick_face(faces, detector, rgb, forced)


def output_window(eye, scale):
    """출력 768x960이 원본에서 차지하는 영역 (x0, y0, w, h)"""
    w, h = OUT_W / scale, OUT_H / scale
    return eye[0] - w * 0.5, eye[1] - h * EYE_LINE, w, h


def segment_region(rgb, segmenter, eye, scale, zoom=1.0, pad=0.25):
    """출력 영역 주변만 잘라 배경을 지운다. 사진 전체를 넣을 때보다 머리카락 경계가 훨씬 세밀하다"""
    img_h, img_w = rgb.shape[:2]
    x0, y0, w, h = output_window(eye, scale * MAX_SHRINK * min(1.0, zoom))   # 최대로 줄였을 때의 창까지 덮는다
    # pad: 몸통 쪽 · 사진별 이동으로 창을 옮겨도 누끼 영역 안에 들도록 넉넉히 잡는다
    rx0, ry0 = max(0, int(x0 - w * pad)), max(0, int(y0 - h * pad))
    rx1 = min(img_w, int(np.ceil(x0 + w * (1 + pad))))
    ry1 = min(img_h, int(np.ceil(y0 + h * (1 + pad))))
    region = np.ascontiguousarray(rgb[ry0:ry1, rx0:rx1])
    return rx0, ry0, region, segmenter.alpha(region)


def keep_subject(alpha, eye, face_width):
    """얼굴에 이어진 덩어리만 남긴다. 뒤쪽 관중·다른 선수 조각을 지운다"""
    solid = (alpha > 127).astype(np.uint8)
    count, labels, stats, _ = cv2.connectedComponentsWithStats(solid, connectivity=8)
    if count <= 2:
        return alpha

    x = int(np.clip(eye[0], 0, alpha.shape[1] - 1))
    y = int(np.clip(eye[1], 0, alpha.shape[0] - 1))
    main = int(labels[y, x])
    if main == 0:
        r = max(2, int(face_width / 2))
        ids = labels[max(0, y - r):y + r, max(0, x - r):x + r]
        ids = ids[ids > 0]
        if ids.size == 0:
            return alpha
        main = int(np.bincount(ids).argmax())

    keep = labels == main
    # 손에서 살짝 떨어져 잡힌 배트 끝처럼 가까운 큰 조각은 다시 붙인다
    reach = max(3, alpha.shape[0] // 60)
    kernel = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * reach + 1, 2 * reach + 1))
    near = cv2.dilate(keep.astype(np.uint8), kernel) > 0
    for i in np.flatnonzero(stats[:, cv2.CC_STAT_AREA] >= stats[main, cv2.CC_STAT_AREA] * 0.02):
        if i not in (0, main) and np.any(near & (labels == i)):
            keep |= labels == i

    # 반투명 가장자리가 깎이지 않게 조금 넓힌 뒤 부드럽게 곱한다
    soft = cv2.dilate(keep.astype(np.uint8) * 255, np.ones((5, 5), np.uint8))
    soft = cv2.GaussianBlur(soft, (0, 0), 2)
    return (alpha.astype(np.uint16) * soft // 255).astype(np.uint8)


def body_shift(alpha, eye, window):
    """몸통 무게중심이 얼굴에서 가로로 얼마나 떨어졌나 (출력 폭 비율, 한계 안으로 자름).
    얼굴만 가운데 두면 달리는 자세는 몸이 한쪽으로 쏠려 카드가 기울어 보인다"""
    x0, y0, w, h = window
    rows = slice(max(0, int(y0)), max(0, min(alpha.shape[0], int(y0 + h * FADE_START))))
    c0 = max(0, int(eye[0] - w * 0.7))
    c1 = min(alpha.shape[1], int(eye[0] + w * 0.7))
    mass = alpha[rows, c0:c1].astype(np.float64).sum(axis=0)
    if c1 <= c0 or mass.sum() <= 0:
        return 0.0
    center = c0 + float((np.arange(mass.size) * mass).sum() / mass.sum())
    return float(np.clip((center - eye[0]) / w * BODY_PULL, -MAX_BODY_SHIFT, MAX_BODY_SHIFT))


def head_top(alpha, eye, face_width):
    """눈에서 위로 올라가다 처음 배경을 만나는 높이. 머리 위로 든 배트는 떨어져 있어 세지 않는다"""
    ex, ey = int(round(eye[0])), int(round(eye[1]))
    if ey <= 0:
        return 0
    half = max(2, int(face_width * 0.35))
    cols = alpha[:ey, max(0, ex - half):ex + half + 1][::-1] > 127
    runs = np.where(cols.all(axis=0), cols.shape[0], np.argmin(cols, axis=0))
    return ey - int(runs.max())


def warp(img, x0, y0, scale, border):
    """(x0, y0)부터 scale 배율로 768x960을 뽑는다. 줄일 때는 면적 평균으로 먼저 줄여 계단 현상을 막는다"""
    if scale < 1.0:
        small = cv2.resize(img, None, fx=scale, fy=scale, interpolation=cv2.INTER_AREA)
        sx, sy = small.shape[1] / img.shape[1], small.shape[0] / img.shape[0]
        matrix = np.float32([[1, 0, -x0 * sx], [0, 1, -y0 * sy]])
        return cv2.warpAffine(small, matrix, (OUT_W, OUT_H), flags=cv2.INTER_LINEAR,
                              borderMode=border, borderValue=0)
    matrix = np.float32([[scale, 0, -x0 * scale], [0, scale, -y0 * scale]])
    return cv2.warpAffine(img, matrix, (OUT_W, OUT_H), flags=cv2.INTER_CUBIC,
                          borderMode=border, borderValue=0)


def decontaminate(rgb, alpha):
    """반투명 가장자리에 섞인 원래 배경색을 걷어낸다. 어두운 카드 위에 밝은 테두리(헤일로)가 안 남는다"""
    from pymatting import estimate_foreground_ml
    fg = estimate_foreground_ml(rgb / 255.0, alpha / 255.0)
    return np.clip(fg * 255.0 + 0.5, 0, 255).astype(np.uint8)


def edge_cuts(alpha, region_origin, image_size, window):
    """출력 창이 원본 밖으로 나가는데 그 경계에 선수가 걸려 있으면 몸이 칼로 자른 듯 끊긴다"""
    rx0, ry0 = region_origin
    img_w, img_h = image_size
    x0, y0, w, h = window
    rh, rw = alpha.shape
    rows = slice(max(0, int(y0)), min(rh, int(y0 + h)))
    cols = slice(max(0, int(x0)), min(rw, int(x0 + w)))

    def touches(line):
        return line.size > 0 and np.count_nonzero(line > 127) > line.size * 0.02

    cuts = {}
    if x0 < 0 and rx0 == 0 and touches(alpha[rows, 0]):
        cuts["좌"] = None
    if x0 + w > rw and rx0 + rw == img_w and touches(alpha[rows, rw - 1]):
        cuts["우"] = None
    if y0 < 0 and ry0 == 0 and touches(alpha[0, cols]):
        cuts["상"] = None
    if y0 + h > rh and ry0 + rh == img_h and touches(alpha[rh - 1, cols]):
        cuts["하"] = (rh - y0) / h   # 출력에서 원본이 끝나는 높이 (0~1)
    return cuts


def review_flags(key, face, scale, margin, cuts, bottom_fill):
    """검수 시트에 띄울 경고 목록 [(등급, 문구)]"""
    flags = []
    if scale > UPSCALE_BAD:
        flags.append((SEVERE, f"저해상도 x{scale:.1f}"))
    elif scale > UPSCALE_WARN:
        flags.append((CAUTION, f"확대 x{scale:.1f}"))
    if margin < 0.03:
        flags.append((SEVERE, f"머리 잘림 위험 (여백 {margin:.0%})"))
    elif margin < HEAD_MARGIN - 0.005:
        flags.append((CAUTION, f"머리 위 여백 {margin:.0%}"))
    if "상" in cuts:
        flags.append((SEVERE, "원본 위쪽에서 머리가 잘림"))
    for side in ("좌", "우"):
        if side in cuts:
            flags.append((CAUTION, f"원본 {side}측 끝에서 몸이 잘림"))
    if "하" in cuts and cuts["하"] < BOTTOM_CUT_OK:
        flags.append((CAUTION, f"원본이 {cuts['하']:.0%} 높이에서 끝남"))
    if "하" not in cuts and bottom_fill < 0.15:
        flags.append((CAUTION, "하단이 비어 있음 (몸이 바닥까지 안 닿음)"))
    if face["others"] > 0:
        flags.append((CAUTION, f"다른 얼굴 {face['others']}개 감지"))
    if not KEY_RULE.match(key):
        flags.append((CAUTION, "파일명에 쓸 수 없는 문자가 있음"))
    return flags


def load_adjust():
    """photo_adjust.json → {키: {"zoom", "down", "right"}}. 밑줄로 시작하는 키는 설명이라 건너뛴다"""
    path = os.path.join(ROOT, ADJUST_FILE)
    if not os.path.exists(path):
        return {}
    with open(path, encoding="utf-8") as f:
        data = json.load(f)
    return {k: v for k, v in data.items() if not k.startswith("_")}


def save_adjust(key, adjust):
    """photo_adjust.json 에서 한 사람만 고쳐 쓴다. 쓰다 멈춰도 조정표가 깨지지 않게 새 파일로 쓴 뒤 바꿔 끼운다"""
    path = os.path.join(ROOT, ADJUST_FILE)
    with open(path, encoding="utf-8") as f:
        data = json.load(f)
    data[key] = adjust
    with open(path + ".tmp", "w", encoding="utf-8") as f:
        f.write(json.dumps(data, ensure_ascii=False, indent=1) + "\n")
    os.replace(path + ".tmp", path)


def drop_stale_hand(adjusts, sources, in_dir):
    """손으로 맞춘 뒤 원본 사진이 바뀌었으면 그 자리는 새 사진에 맞지 않는다. 이번 실행에서는 자동 정렬로 만든다"""
    for key, adjust in adjusts.items():
        if "hand" not in adjust or key not in sources:
            continue
        if os.path.getsize(source_path(in_dir, sources[key])) != adjust["hand"]:
            print(f"[알림] {key}: 원본 사진이 바뀌어 손으로 맞춘 자리를 쓰지 않습니다")
            adjusts[key] = {}


def bottom_cut(alpha, region_origin, image_size, eye, scale, down):
    """원본이 끝나는 선이 출력에서 어느 높이에 오나 (0~1). 원본 아래 끝이 아니거나 선수가 걸쳐 있지 않으면 None"""
    rx0, ry0 = region_origin
    rh = alpha.shape[0]
    if ry0 + rh != image_size[1]:
        return None
    bottom_row = alpha[rh - 1]
    if np.count_nonzero(bottom_row > 127) <= bottom_row.size * 0.02:
        return None
    return (EYE_LINE + down) + (rh - eye[1]) * scale / OUT_H


def hide_bottom_cut(cut, top, eye, scale, down):
    """끊긴 선이 이름 띠 위로 보이면 먼저 내리고(AUTO_DOWN_MAX 까지) 그래도 모자라면 키운다. (배율, 내림)"""
    if cut is None or cut >= CUT_HIDE_LINE:
        return scale, down
    eye_line = EYE_LINE + down
    below = cut - eye_line                       # 눈에서 끊긴 선까지 (출력 높이 비율)
    move = min(AUTO_DOWN_MAX, (CUT_HIDE_LINE - cut) * 0.5)
    zoom = (CUT_HIDE_LINE - (eye_line + move)) / max(below, 1e-6)
    zoom = float(np.clip(zoom, 1.0, AUTO_ZOOM_MAX))
    head = (eye[1] - top) * scale / OUT_H       # 눈에서 머리끝까지
    #키운 머리가 위로 넘치면 그만큼 더 내린다
    overflow = AUTO_HEAD_ROOM - ((eye_line + move) - head * zoom)
    if overflow > 0:
        move += overflow
    return scale * zoom, down + move


def cut_subject(path, key, detector, segmenter, adjust, room=None):
    """원본 1장 → 오려 낸 선수. 얼굴을 못 찾으면 None. 오린 누끼는 사진 위치 조정 창이 쓰도록 cutout/ 에 남긴다.
    room 을 주면 남겨 둔 누끼를 쓰고, 출력 틀 바깥으로 그만큼 여유가 없을 때만 다시 오린다"""
    rgb = load_rgb(path)
    img_h, img_w = rgb.shape[:2]
    face = find_face(rgb, detector, adjust.get("face"))
    if face is None:
        return None
    base_scale = FACE_RATIO * OUT_H / face["size"]

    def build(rx0, ry0, region, alpha):
        eye = face["eye"] - (rx0, ry0)
        return Subject(region, alpha, (rx0, ry0), (img_w, img_h), eye, head_top(alpha, eye, face["width"]),
                       face, base_scale)

    if room is not None:
        saved = load_mask(key, path, segmenter.model, adjust)
        if saved is not None:
            rx0, ry0, alpha = saved
            region = np.ascontiguousarray(rgb[ry0:ry0 + alpha.shape[0], rx0:rx0 + alpha.shape[1]])
            subject = build(rx0, ry0, region, alpha)
            if covers(subject, find_frame(subject, adjust), room):
                return subject

    zoom = float(adjust.get("zoom", 1.0))
    # 손으로 멀리 옮긴 사진은 옮긴 만큼 더 넓게 오린다
    moved = max(abs(float(adjust.get("down", 0.0))), abs(float(adjust.get("right", 0.0)))) if "hand" in adjust else 0.0
    rx0, ry0, region, alpha = segment_region(rgb, segmenter, face["eye"], base_scale, zoom, 0.25 + moved)
    if adjust.get("bat"):
        alpha = np.maximum(alpha, segmenter.object_alpha(region))
    for polygon in adjust.get("add", ()):
        alpha = np.maximum(alpha, polygon_alpha(polygon, rgb.shape, (rx0, ry0), alpha.shape).astype(alpha.dtype))
    for polygon in adjust.get("cut", ()):
        alpha = np.minimum(alpha, 255 - polygon_alpha(polygon, rgb.shape, (rx0, ry0), alpha.shape)).astype(alpha.dtype)
    alpha = keep_subject(alpha, face["eye"] - (rx0, ry0), face["width"])
    save_mask(key, path, segmenter.model, adjust, rx0, ry0, alpha)
    return build(rx0, ry0, region, alpha)


def find_frame(subject, adjust):
    """출력 틀을 정한다. 손으로 맞춘 사진(hand)은 적힌 값 그대로, 나머지는 자동 정렬 위에 손보기를 얹는다"""
    scale = subject.base_scale
    zoom = float(adjust.get("zoom", 1.0))
    down = float(adjust.get("down", 0.0))
    right = float(adjust.get("right", 0.0))
    if "hand" in adjust:
        return Frame(scale * zoom, down, -right, None)

    # 모자·헬멧이 여백선을 넘으면 얼굴 위치는 그대로 두고 배율만 줄인다
    room = (EYE_LINE - HEAD_MARGIN) * OUT_H
    head_span = (subject.eye[1] - subject.top) * scale
    if head_span > room:
        scale *= max(MAX_SHRINK, room / head_span)

    #사진별 손보기 → 끊긴 선 숨기기. 확대 · 축소는 눈을 축으로 한다
    scale *= zoom
    cut = bottom_cut(subject.alpha, subject.origin, subject.image_size, subject.eye, scale, down)
    auto_scale, auto_down = hide_bottom_cut(cut, subject.top, subject.eye, scale, down)
    cut_fix = None
    if (auto_scale, auto_down) != (scale, down):
        cut_fix = {"zoom": round(auto_scale / scale, 3), "down": round(auto_down - down, 3)}
    shift = body_shift(subject.alpha, subject.eye, output_window(subject.eye, auto_scale)) - right
    return Frame(auto_scale, auto_down, shift, cut_fix)


def frame_window(subject, frame):
    """출력 틀이 region 에서 차지하는 영역 (x0, y0, w, h)"""
    x0, y0, w, h = output_window(subject.eye, frame.scale)
    return x0 + frame.shift * w, y0 - frame.down * h, w, h


def covers(subject, frame, room):
    """출력 틀에 여유(room)를 더한 만큼 오려 두었는지. 원본이 거기서 끝나면 더 오릴 것이 없으니 충분하다"""
    x0, y0, w, h = frame_window(subject, frame)
    rx0, ry0 = subject.origin
    rh, rw = subject.alpha.shape
    img_w, img_h = subject.image_size
    return ((rx0 == 0 or x0 - w * room >= 0) and (ry0 == 0 or y0 - h * room >= 0)
            and (rx0 + rw >= img_w or x0 + w * (1 + room) <= rw)
            and (ry0 + rh >= img_h or y0 + h * (1 + room) <= rh))


def erase_cells(alpha, cells, window=None):
    """선수에 붙어 남은 다른 사람 팔 · 워터마크를 "erase" 칸([x0, y0, x1, y1], 출력 비율)으로 지운다.
    window 를 주면 alpha 가 출력이 아니라 오려 낸 원본이라, 칸을 원본 자리로 바꿔 지운다"""
    x0, y0, w, h = window or (0.0, 0.0, alpha.shape[1], alpha.shape[0])

    def pixel(value, limit):
        return int(np.clip(value, 0, limit))

    for ex0, ey0, ex1, ey1 in cells:
        alpha[pixel(y0 + ey0 * h, alpha.shape[0]):pixel(y0 + ey1 * h, alpha.shape[0]),
              pixel(x0 + ex0 * w, alpha.shape[1]):pixel(x0 + ex1 * w, alpha.shape[1])] = 0


def process(path, key, detector, segmenter, adjust=None):
    """사진 1장 → (768x960 RGBA 또는 None, 검수 기록)"""
    adjust = adjust or {}
    with Image.open(path) as img:
        entry = {"source": list(ImageOps.exif_transpose(img).size)}
    subject = cut_subject(path, key, detector, segmenter, adjust, 0.0 if "hand" in adjust else None)
    if subject is None:
        entry["error"] = "얼굴을 찾지 못함 (뒷모습·가려진 얼굴은 다른 사진으로 교체)"
        return None, entry
    entry["face_px"] = round(subject.face["size"], 1)
    frame = find_frame(subject, adjust)
    scale = frame.scale
    if frame.cut_fix:
        entry["auto_cut_fix"] = frame.cut_fix
    if adjust:
        entry["adjust"] = adjust
    window = frame_window(subject, frame)
    x0, y0 = window[0], window[1]
    rgb_out = warp(subject.region, x0, y0, scale, cv2.BORDER_REPLICATE)
    alpha_out = warp(subject.alpha, x0, y0, scale, cv2.BORDER_CONSTANT)
    erase_cells(alpha_out, adjust.get("erase", []))
    rgb_out = decontaminate(rgb_out, alpha_out)
    if "tone" in adjust:
        rgb_out = apply_tone(rgb_out, alpha_out, adjust["tone"])

    margin = (subject.top - y0) * scale / OUT_H
    cuts = edge_cuts(subject.alpha, subject.origin, subject.image_size, window)
    bottom_fill = float(np.mean(alpha_out[-1] > 127))
    flags = review_flags(key, subject.face, scale, margin, cuts, bottom_fill)

    entry.update({
        "scale": round(float(scale), 3),
        "margin": round(float(margin), 3),
        "shift": round(frame.shift, 3),
        "flags": [text for _, text in flags],
        "severity": max((level for level, _ in flags), default=0),
    })
    return np.dstack([rgb_out, alpha_out]), entry


def mask_paths(key):
    return os.path.join(CUTOUT_DIR, key + ".mask.png"), os.path.join(CUTOUT_DIR, key + ".mask.json")


def polygon_alpha(polygon, image_shape, origin, region_shape):
    """사진 비율로 적은 다각형을 오린 영역 크기의 누끼로 그린다. 가장자리는 모델 누끼처럼 살짝 흐리게"""
    points = np.float64(polygon) * (image_shape[1], image_shape[0]) - origin
    mask = np.zeros(region_shape[:2], np.uint8)
    cv2.fillPoly(mask, [np.round(points * 16).astype(np.int32)], 255, cv2.LINE_AA, 4)
    return cv2.GaussianBlur(mask, (0, 0), 1.0)


def mask_source(path, model, adjust):
    """저장해 둔 누끼를 그대로 써도 되는지 가르는 값. 원본 · 모델 · 주인공 얼굴이 바뀌면 다시 오린다"""
    stat = os.stat(path)
    source = [os.path.basename(path), stat.st_size, int(stat.st_mtime), model, adjust.get("face"), bool(adjust.get("bat"))]
    return source + [adjust[name] for name in ("add", "cut") if name in adjust]


def load_mask(key, path, model, adjust):
    """cutout/ 에 저장해 둔 누끼 (rx0, ry0, alpha). 없거나 원본이 바뀌었으면 None"""
    mask_path, info_path = mask_paths(key)
    if not (os.path.exists(mask_path) and os.path.exists(info_path)):
        return None
    with open(info_path, encoding="utf-8") as f:
        info = json.load(f)
    if info["source"] != mask_source(path, model, adjust):
        return None
    with Image.open(mask_path) as img:
        return info["origin"][0], info["origin"][1], np.array(img)


def save_mask(key, path, model, adjust, rx0, ry0, alpha):
    os.makedirs(CUTOUT_DIR, exist_ok=True)
    mask_path, info_path = mask_paths(key)
    # 창이 도중에 멈춰도 반쪽 누끼를 쓰지 않도록 기록을 마지막에 남긴다
    if os.path.exists(info_path):
        os.remove(info_path)
    Image.fromarray(alpha, "L").save(mask_path)
    with open(info_path, "w", encoding="utf-8") as f:
        json.dump({"source": mask_source(path, model, adjust), "origin": [rx0, ry0]}, f, ensure_ascii=False)


def write_cutout(path, key, detector, segmenter, adjust):
    """사진 위치 조정 창용 — 틀에 맞춰 자르기 전 누끼(cutout/키.png)와, 그 누끼가 지금 출력에서 차지하는 칸(cutout/키.json).
    칸은 출력 비율(왼쪽 위 0, 0 · 오른쪽 아래 1, 1)이라 창은 얼굴 · 배율을 몰라도 된다"""
    subject = cut_subject(path, key, detector, segmenter, adjust, CUTOUT_ROOM)
    if subject is None:
        sys.exit("얼굴을 찾지 못해 위치를 조정할 수 없습니다. 다른 사진으로 바꿔 주세요")
    frame = find_frame(subject, adjust)
    window = frame_window(subject, frame)
    alpha = subject.alpha.copy()
    erase_cells(alpha, widen(adjust.get("erase", [])), window)

    rh, rw = alpha.shape
    detail = min(1.0, frame.scale * CUTOUT_DETAIL, CUTOUT_MAX_SIDE / max(rh, rw))
    size = (max(1, round(rw * detail)), max(1, round(rh * detail)))
    rgb = cv2.resize(subject.region, size, interpolation=cv2.INTER_AREA)
    alpha = cv2.resize(alpha, size, interpolation=cv2.INTER_AREA)
    rgb = decontaminate(rgb, alpha)
    if "tone" in adjust:
        rgb = apply_tone(rgb, alpha, adjust["tone"], detail / frame.scale)
    os.makedirs(CUTOUT_DIR, exist_ok=True)
    Image.fromarray(np.dstack([rgb, alpha]), "RGBA").save(os.path.join(CUTOUT_DIR, key + ".png"), compress_level=1)

    x0, y0, w, h = window
    cell = {"X": -x0 / w, "Y": -y0 / h, "Width": rw / w, "Height": rh / h}
    with open(os.path.join(CUTOUT_DIR, key + ".json"), "w", encoding="utf-8") as f:
        json.dump(cell, f)


def widen(cells):
    """출력 끝까지 지우던 칸은 틀 바깥까지 지운다. 사진을 줄이거나 옮겨도 지운 사람이 다시 나타나지 않는다"""
    far = 4.0
    return [[-far if x0 <= 0 else x0, -far if y0 <= 0 else y0, 1 + far if x1 >= 1 else x1, 1 + far if y1 >= 1 else y1]
            for x0, y0, x1, y1 in cells]


def move_adjust(path, key, detector, segmenter, adjust, zoom, right, down):
    """지금 출력을 왼쪽 위 기준으로 zoom 배 키우고 (right, down) 만큼 옮긴 자리를 손으로 맞춘 값(hand)으로 바꾼다"""
    subject = cut_subject(path, key, detector, segmenter, adjust, 0.0)
    if subject is None:
        sys.exit("얼굴을 찾지 못해 위치를 조정할 수 없습니다. 다른 사진으로 바꿔 주세요")
    frame = find_frame(subject, adjust)
    eye_x = (0.5 - frame.shift) * zoom + right
    eye_y = (EYE_LINE + frame.down) * zoom + down
    moved = {k: v for k, v in adjust.items() if k not in ("zoom", "down", "right", "erase", "hand")}
    moved["zoom"] = round(frame.scale * zoom / subject.base_scale, 4)
    moved["down"] = round(eye_y - EYE_LINE, 4)
    moved["right"] = round(eye_x - 0.5, 4)
    if adjust.get("erase"):
        moved["erase"] = [[round(x0 * zoom + right, 4), round(y0 * zoom + down, 4),
                           round(x1 * zoom + right, 4), round(y1 * zoom + down, 4)]
                          for x0, y0, x1, y1 in widen(adjust["erase"])]
    moved["hand"] = os.path.getsize(path)
    return moved


def save_thumb(image, path):
    """그리드·라인업용 320x400. 면적 평균으로 줄여 가장자리가 거칠어지지 않게 한다"""
    small = cv2.resize(image, (THUMB_W, THUMB_H), interpolation=cv2.INTER_AREA)
    Image.fromarray(small, "RGBA").save(path)


def install(out_dir, report):
    """만든 PNG를 Unity Resources/Photos(원본)와 Photos/Thumb(썸네일)로 복사한다.
    실패한 사진은 건너뛰고, 내용이 같은 파일은 다시 쓰지 않는다 (Unity 재임포트를 줄인다)"""
    thumb_dir = os.path.join(UNITY_PHOTOS, "Thumb")
    os.makedirs(thumb_dir, exist_ok=True)
    copied = 0
    for key, entry in report.items():
        if "error" in entry:
            continue
        pairs = ((os.path.join(out_dir, key + ".png"), os.path.join(UNITY_PHOTOS, key + ".png")),
                 (os.path.join(out_dir, "thumb", key + ".png"), os.path.join(thumb_dir, key + ".png")))
        if not all(os.path.exists(src) for src, _ in pairs):
            continue
        for src, dst in pairs:
            if not (os.path.exists(dst) and filecmp.cmp(src, dst, shallow=False)):
                shutil.copyfile(src, dst)
                copied += 1
    return copied


def load_report(out_dir):
    path = os.path.join(out_dir, REPORT_FILE)
    if not os.path.exists(path):
        return {}
    with open(path, encoding="utf-8") as f:
        return json.load(f)


def save_report(out_dir, report):
    with open(os.path.join(out_dir, REPORT_FILE), "w", encoding="utf-8") as f:
        json.dump(report, f, ensure_ascii=False, indent=1)

    # 엑셀에서 한글이 안 깨지게 BOM을 붙인다
    with open(os.path.join(out_dir, "report.csv"), "w", encoding="utf-8-sig", newline="") as f:
        writer = csv.writer(f)
        writer.writerow(["photo", "상태", "확대배율", "머리여백", "원본크기", "경고"])
        for key in sorted(report):
            e = report[key]
            state = "실패" if "error" in e else ("확인" if e["severity"] else "정상")
            writer.writerow([key, state, e.get("scale", ""), e.get("margin", ""),
                             "x".join(map(str, e["source"])) if "source" in e else "",
                             e.get("error") or " / ".join(e.get("flags", []))])


REVIEW_STYLE = """
:root{--bg:#0b1a2e;--fg:#eef3fa;--dim:#8fa0b8;--line:#1e3b60;--warn:#ffb23f;--bad:#ff5b4a}
*{box-sizing:border-box}body{margin:0;background:#07111f;color:var(--fg);font:14px/1.45 system-ui,"Malgun Gothic",sans-serif}
header{position:sticky;top:0;z-index:2;background:#07111fee;padding:14px 20px;border-bottom:1px solid var(--line)}
h1{margin:0 0 4px;font-size:18px}h1 small{color:var(--dim);font-weight:400;margin-left:8px}
.sum b{margin-right:10px}.sum .w{color:var(--warn)}.sum .x{color:var(--bad)}
.ctl{margin-top:8px;display:flex;gap:6px;flex-wrap:wrap;align-items:center;color:var(--dim)}
.ctl button{background:#11233d;color:var(--fg);border:1px solid var(--line);border-radius:6px;padding:3px 10px;cursor:pointer}
.ctl button.on{border-color:#e8b54a;color:#e8b54a}
main{display:grid;grid-template-columns:repeat(auto-fill,minmax(180px,1fr));gap:14px;padding:18px 20px}
figure{margin:0;background:#0b1a2e;border:1px solid var(--line);border-radius:10px;overflow:hidden}
figure.s1{border-color:var(--warn)}figure.s2,figure.fail{border-color:var(--bad)}
.ph{position:relative;aspect-ratio:4/5;background:#13294a}
.ph img{position:absolute;inset:0;width:100%;height:100%;object-fit:contain}
.bg-check .ph{background:repeating-conic-gradient(#8a8a8a 0 25%,#b5b5b5 0 50%) 0 0/16px 16px}
.bg-white .ph{background:#fff}
.guide:not(.as-card) .ph::before,.guide:not(.as-card) .ph::after{content:"";position:absolute;left:0;right:0;pointer-events:none}
.guide .ph::before{top:var(--margin);border-top:1px dashed #ff5b4acc}
.guide .ph::after{top:var(--eye);border-top:1px solid #4fd1c5cc}
.guide:not(.as-card) .ph i{position:absolute;top:0;bottom:0;left:50%;border-left:1px dotted #4fd1c599}
.as-card .ph{aspect-ratio:1398/1957;background:var(--card) center/100% 100% no-repeat}
.as-card .ph img{inset:auto;left:8.80%;top:7.66%;width:82.40%;height:73.58%}
figcaption{padding:8px 10px}figcaption b{display:block;font-size:13px;word-break:break-all}
figcaption span{color:var(--dim);font-size:12px}
figcaption em{display:block;font-style:normal;font-size:12px;color:var(--warn)}
figure.s2 figcaption em,figure.fail figcaption em{color:var(--bad)}
.only-bad figure.s0{display:none}
"""

REVIEW_SCRIPT = """
const main=document.querySelector('main');
document.querySelectorAll('[data-bg]').forEach(b=>b.onclick=()=>{
  document.querySelectorAll('[data-bg]').forEach(x=>x.classList.toggle('on',x===b));
  main.classList.remove('bg-check','bg-white');if(b.dataset.bg!=='navy')main.classList.add('bg-'+b.dataset.bg);});
document.getElementById('guide').onchange=e=>main.classList.toggle('guide',e.target.checked);
document.getElementById('ascard').onchange=e=>main.classList.toggle('as-card',e.target.checked);
document.getElementById('onlybad').onchange=e=>main.classList.toggle('only-bad',e.target.checked);
"""


def write_review(out_dir, in_dir, report, sources):
    """output/review.html — 전 사진을 가이드선(여백 10% · 눈높이 32% · 중앙)과 함께 한 화면에서 훑는다"""
    def order(key):
        e = report[key]
        return (-3 if "error" in e else -e["severity"], key)

    counts = {"ok": 0, "warn": 0, "bad": 0, "fail": 0}
    cards = []
    for key in sorted(report, key=order):
        e = report[key]
        if "error" in e:
            counts["fail"] += 1
            rel = os.path.relpath(os.path.join(in_dir, sources.get(key, "")), out_dir).replace(os.sep, "/")
            img, cls, meta, note = urllib.parse.quote(rel), "fail", "실패 · 원본 표시", e["error"]
        else:
            level = e["severity"]
            counts[("ok", "warn", "bad")[level]] += 1
            img, cls = urllib.parse.quote(key + ".png"), f"s{level}"
            meta = f"x{e['scale']:.2f} · 머리 여백 {e['margin']:.0%}"
            note = " / ".join(e["flags"])
        cards.append(
            f'<figure class="{cls}"><div class="ph"><img loading="lazy" src="{img}" alt=""><i></i></div>'
            f'<figcaption><b>{html.escape(key)}</b><span>{html.escape(meta)}</span>'
            f'<em>{html.escape(note)}</em></figcaption></figure>')

    card_url = urllib.parse.quote(
        os.path.relpath(os.path.join(CARD_ART, "card_base_normal.png"), out_dir).replace(os.sep, "/"))
    variables = (f':root{{--margin:{HEAD_MARGIN:.0%};--eye:{EYE_LINE:.0%};'
                 f'--card:url("{card_url}")}}')
    page = (
        '<!doctype html><html lang="ko"><head><meta charset="utf-8">'
        '<meta name="viewport" content="width=device-width,initial-scale=1">'
        f'<title>선수 사진 검수</title><style>{variables}{REVIEW_STYLE}</style></head><body>'
        f'<header><h1>선수 사진 검수<small>768×960 · 빨간 점선 = 머리 여백 {HEAD_MARGIN:.0%} · '
        f'청록선 = 눈높이 {EYE_LINE:.0%} · 카드로 보기 = 게임과 같은 자리</small></h1>'
        f'<div class="sum"><b>전체 {len(report)}</b><b>정상 {counts["ok"]}</b>'
        f'<b class="w">확인 권장 {counts["warn"]}</b><b class="x">반드시 확인 {counts["bad"]}</b>'
        f'<b class="x">실패 {counts["fail"]}</b></div>'
        '<div class="ctl">배경 <button data-bg="navy" class="on">남색</button>'
        '<button data-bg="check">체크</button><button data-bg="white">흰색</button>'
        '<label><input type="checkbox" id="ascard" checked> 카드로 보기</label>'
        '<label><input type="checkbox" id="guide" checked> 가이드선</label>'
        '<label><input type="checkbox" id="onlybad"> 문제만 보기</label></div></header>'
        f'<main class="guide as-card">{"".join(cards)}</main><script>{REVIEW_SCRIPT}</script></body></html>')
    with open(os.path.join(out_dir, "review.html"), "w", encoding="utf-8") as f:
        f.write(page)
    return counts


def parse_args():
    parser = argparse.ArgumentParser(description="선수 사진 배경 제거 + 얼굴 정렬 (768x960)")
    parser.add_argument("--force", action="store_true", help="이미 만든 사진도 다시 만든다")
    parser.add_argument("--only", nargs="+", metavar="KEY", help="지정한 photo 키만 다시 만든다")
    parser.add_argument("--adjusted", action="store_true", help=f"{ADJUST_FILE} 에 있는 사진만 다시 만든다")
    parser.add_argument("--install", action="store_true",
                        help="끝난 뒤 Unity Assets/Resources/Photos(+Thumb)로 복사한다")
    parser.add_argument("--cutout", metavar="KEY", help="사진 위치 조정 창이 쓸 누끼를 cutout/ 에 만든다")
    parser.add_argument("--move", nargs=4, metavar=("KEY", "ZOOM", "RIGHT", "DOWN"),
                        help="지금 사진을 ZOOM 배 키우고 옮긴 자리를 조정표에 적고 다시 만들어 설치한다")
    parser.add_argument("--model", default="birefnet-portrait", help="rembg 모델 (기본 birefnet-portrait)")
    parser.add_argument("--input", default=INPUT_DIR)
    parser.add_argument("--output", default=os.path.join(ROOT, "output"))
    return parser.parse_args()


def main():
    sys.stdout.reconfigure(errors="replace")
    args = parse_args()
    if not os.path.isdir(args.input):
        os.makedirs(args.input, exist_ok=True)
        sys.exit(f"[중단] {args.input} 를 만들었습니다. 원본 사진을 넣고 다시 실행하세요")
    os.makedirs(os.path.join(args.output, "thumb"), exist_ok=True)

    sources = find_sources(args.input)
    if not sources:
        sys.exit(f"[중단] {args.input} 에 사진이 없습니다")

    report = {k: v for k, v in load_report(args.output).items() if k in sources}
    adjusts = load_adjust()
    drop_stale_hand(adjusts, sources, args.input)
    detector = FaceDetector()
    segmenter = Segmenter(args.model)
    target = args.cutout or (args.move[0] if args.move else None)
    if target is not None and target not in sources:
        sys.exit(f"{args.input} 에 {target} 원본 사진이 없습니다")
    if args.cutout:
        write_cutout(source_path(args.input, sources[target]), target, detector, segmenter, adjusts.get(target, {}))
        return
    if args.move:
        zoom, right, down = (float(value) for value in args.move[1:])
        adjusts[target] = move_adjust(source_path(args.input, sources[target]), target, detector, segmenter,
                                      adjusts.get(target, {}), zoom, right, down)
        save_adjust(target, adjusts[target])
        args.only, args.install = [target], True

    unknown = sorted(k for k in adjusts if k not in sources)
    if unknown:
        print(f"[경고] {ADJUST_FILE} 에 원본이 없는 키: {', '.join(unknown)}")
    if args.adjusted:
        args.only = [k for k in adjusts if k in sources]
    todo = []
    for key, name in sources.items():
        src = source_path(args.input, name)
        dst = os.path.join(args.output, key + ".png")
        if args.only and key not in args.only:
            continue
        thumb = os.path.join(args.output, "thumb", key + ".png")
        fresh = (os.path.exists(dst) and os.path.exists(thumb) and os.path.getmtime(dst) >= os.path.getmtime(src)
                 and key in report and "error" not in report[key])
        if args.force or args.only or not fresh:
            todo.append(key)

    print(f"원본 {len(sources)}장 · 이번에 처리 {len(todo)}장 · 모델 {args.model}")
    if todo:
        started = time.time()
        for i, key in enumerate(todo, 1):
            t = time.time()
            try:
                image, entry = process(source_path(args.input, sources[key]), key, detector, segmenter,
                                       adjusts.get(key))
            except Exception as error:   # 한 장이 깨져도 나머지는 계속 돈다
                image, entry = None, {"error": f"처리 오류: {error}"}
            if image is not None:
                apply_bottom_fade(image)
                Image.fromarray(image, "RGBA").save(os.path.join(args.output, key + ".png"))
                save_thumb(image, os.path.join(args.output, "thumb", key + ".png"))
            report[key] = entry

            spent = time.time() - t
            eta = (time.time() - started) / i * (len(todo) - i)
            state = entry.get("error") or (" / ".join(entry["flags"]) or "정상")
            print(f"  {i}/{len(todo)}  {key}  {spent:.1f}s  남은 시간 {eta / 60:.0f}분  [{state}]")
            if i % 20 == 0:
                save_report(args.output, report)

    save_report(args.output, report)
    counts = write_review(args.output, args.input, report, sources)
    print(f"\n정상 {counts['ok']} · 확인 권장 {counts['warn']} · 반드시 확인 {counts['bad']} · 실패 {counts['fail']}")
    print(f"검수 시트: {os.path.join(args.output, 'review.html')}")
    if args.install:
        print(f"Unity 로 복사: {install(args.output, report)}개 파일 → {UNITY_PHOTOS}")
    else:
        print("게임에 넣으려면: python build_photos.py --install")


if __name__ == "__main__":
    main()
