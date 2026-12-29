"""
플립북을 그리는 공용 붓 — 좌표 격자 · 번짐 · 쐐기 · 깨진 조각. 다른 렌더 스크립트가 가져다 쓴다
"""
import math

import cv2
import numpy as np


def ease_out(t, p=3.0):
    return 1 - (1 - t) ** p


def blur(a, s):
    return cv2.GaussianBlur(a, (0, 0), s)


def grid(n):
    y, x = np.mgrid[0:n, 0:n].astype(np.float32)
    return (x - n / 2) / (n / 2), (y - n / 2) / (n / 2)


def to_px(big, pts):
    return np.round(np.array([(big / 2) * (1 + np.asarray(q)) for q in pts], np.float32) * 16).astype(np.int32)


def poly(canvas, big, pts, gain):
    cv2.fillPoly(canvas, [to_px(big, pts)], float(gain), cv2.LINE_AA, shift=4)


def wedge(canvas, big, start, end, width, gain):
    """start 는 넓고 end 로 갈수록 뾰족해지는 쐐기"""
    d = end - start
    length = max(np.linalg.norm(d), 1e-6)
    d = d / length
    p = np.array([-d[1], d[0]])
    poly(canvas, big, [start + p * width * 0.5, end, start - p * width * 0.5, start - d * width * 0.6], gain)


def shard_points(center, angle, length, width, skew):
    """깨진 유리 조각 — 길쭉한 비대칭 사각형. 한쪽 끝이 날카롭다"""
    c, s = math.cos(angle), math.sin(angle)
    local = [(length * 0.55, 0.0), (-length * 0.12, width * 0.5), (-length * 0.45, width * skew), (-length * 0.2, -width * 0.5)]
    return [center + np.array([x * c - y * s, x * s + y * c]) for x, y in local]
