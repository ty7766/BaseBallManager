"""
옛날 사진 색 보정 — 뿌옇게 뜬 검정 · 날아간 흰색 · 바랜 색 · 무딘 윤곽을 다른 카드 사진들과 비슷하게 맞춘다

photo_adjust.json 의 "tone" 에 적힌 값대로 build_photos.py 가 출력할 때만 입힌다.
원본 · 복원본 · 누끼는 건드리지 않으므로 "tone" 을 지우고 다시 만들면 보정 전으로 돌아간다.

    black   [R, G, B]  이 색을 검정으로 내린다 (안개처럼 뜬 만큼)
    white   0~255      이 밝기를 흰색으로 올린다 (칙칙한 사진)
    gamma   1 보다 크면 가운데 밝기를 어둡게, 작으면 밝게
    soft    0~1        날아간 흰색을 누른다
    color   색의 진하기 배율
    skin    살색의 진하기 배율 (얼굴만 지나치게 붉은 사진)
    clear   0~1        뭉친 명암을 벌린다
    sharp   0~1.5      윤곽을 또렷하게 한다
"""

import cv2
import numpy as np

SOFT_START = 80.0      # 이 밝기(L)부터 흰색을 누른다
SOFT_TOP = 93.0        # soft 1 일 때 순백이 내려오는 밝기
SHARP_LIMIT = 9.0      # 윤곽을 세울 때 한 화소가 바뀌는 한계 (L). 흰 테두리가 생기지 않게 한다
CLEAR_LIMIT = 10.0
GRAIN = 1.2            # 이보다 작은 밝기 차이(L)는 필름 입자로 보고 키우지 않는다
SKIN_HUE = (12.0, 88.0)
SKIN_SOFT = 12.0       # 살색 범위 끝에서 서서히 약해지는 폭 (도)


def apply_tone(rgb, alpha, tone, detail=1.0):
    """rgb(uint8)에 tone 을 입힌다. detail 은 카드 출력 대비 촘촘함 (흐림 반경을 맞춘다)"""
    black = np.float32(tone.get("black", [0, 0, 0]))
    white = max(float(tone.get("white", 255)), float(black.max()) + 1)
    image = np.clip((rgb.astype(np.float32) - black) / (white - black), 0, 1)
    lab = cv2.cvtColor(image, cv2.COLOR_RGB2LAB)
    light = 100 * np.power(np.clip(lab[..., 0], 0, 100) / 100, float(tone.get("gamma", 1)))
    weight = np.maximum(alpha.astype(np.float32) / 255, 1e-3)
    light += detail_boost(light, weight, 16 * detail, float(tone.get("clear", 0)), CLEAR_LIMIT)
    sharp = float(tone.get("sharp", 0))
    light += detail_boost(light, weight, 1.1 * detail, sharp, SHARP_LIMIT, GRAIN)
    light += detail_boost(light, weight, 2.6 * detail, sharp * 0.6, SHARP_LIMIT, GRAIN)
    lab[..., 0] = press_white(np.clip(light, 0, 100), float(tone.get("soft", 0)))
    lab[..., 1:] *= color_gain(lab, float(tone.get("color", 1)), float(tone.get("skin", 1)))[..., None]
    return np.clip(cv2.cvtColor(lab, cv2.COLOR_LAB2RGB) * 255 + 0.5, 0, 255).astype(np.uint8)


def detail_boost(light, weight, sigma, amount, limit, grain=0.0):
    """주변 평균보다 밝고 어두운 만큼을 더 벌린 값. 배경은 평균에 넣지 않고, 바뀌는 양은 limit 안에서 부드럽게 멈춘다"""
    if amount <= 0:
        return 0
    mean = cv2.GaussianBlur(light * weight, (0, 0), sigma) / cv2.GaussianBlur(weight, (0, 0), sigma)
    gap = light - mean
    gap = np.sign(gap) * np.maximum(np.abs(gap) - grain, 0)
    return limit * np.tanh(amount * gap / limit)


def press_white(light, soft):
    """SOFT_START 위쪽 밝기를 눌러 순백이 줄무늬 · 주름을 삼키지 않게 한다"""
    if soft <= 0:
        return light
    slope = 1 - soft * (100 - SOFT_TOP) / (100 - SOFT_START)
    return np.where(light > SOFT_START, SOFT_START + (light - SOFT_START) * slope, light)


def color_gain(lab, color, skin):
    """색 배율 지도. 살색 배율은 살색 색상각 안에서만 먹는다"""
    if skin == 1:
        return np.full(lab.shape[:2], color, np.float32)
    hue = np.degrees(np.arctan2(lab[..., 2], lab[..., 1]))
    inside = np.minimum(hue - SKIN_HUE[0], SKIN_HUE[1] - hue) / SKIN_SOFT
    share = np.clip(inside, 0, 1)
    return color * (1 + (skin - 1) * share)
