"""
강화 · 훈련 연출 재료 — 셰이더가 일렁임을 만들 때 읽는 노이즈와 불꽃 한 줄기.
기운 · 충격파 모양은 셰이더(EnergyAura · UpgradeImpact)가 매 프레임 계산하므로 플립북이 없다

사용법
    python Design/ui_assets/render_upgrade_fx.py

출력 Assets/Resources/UI/Fx/
    energy_noise.png   256 한 장, 상하좌우가 이어진다. R = 큰 일렁임, G = 가는 불길 결, B = 잔 알갱이
    spark_streak.png   128x32 불꽃 한 줄기 (왼쪽 꼬리 → 오른쪽 머리). R = 흰 심, A = 색 번짐 (UI/Materials/AdditiveFlare)
"""
from pathlib import Path

import numpy as np
from PIL import Image

OUT = Path(__file__).resolve().parents[2] / "Assets" / "Resources" / "UI" / "Fx"
NOISE_SIZE = 256


def periodic_noise(size, slope, seed):
    """주파수마다 세기를 깎은 이어지는 노이즈. 값이 0 ~ 1 에 고르게 퍼지게 순위로 바꾼다"""
    spectrum = np.fft.fft2(np.random.default_rng(seed).normal(size=(size, size)))
    k = np.hypot(np.fft.fftfreq(size)[:, None] * size, np.fft.fftfreq(size)[None] * size)
    k[0, 0] = 1
    values = np.real(np.fft.ifft2(spectrum * np.where(k < 2, 0.35, 1) * k ** -slope))
    return values.ravel().argsort().argsort().reshape(size, size) / (size * size - 1)


def save(data, name):
    Image.fromarray((np.clip(data, 0, 1) * 255 + 0.5).astype(np.uint8)).save(OUT / name, optimize=True)
    print(name, data.shape[1], "x", data.shape[0])


def noise():
    filament = (1 - np.abs(periodic_noise(NOISE_SIZE, 1.7, 21) * 2 - 1)) ** 3.2
    return np.stack([periodic_noise(NOISE_SIZE, 1.75, 3), filament, periodic_noise(NOISE_SIZE, 1.35, 8)], -1)


def streak(width=128, height=32):
    u = (np.arange(width) + 0.5)[None] / width
    v = ((np.arange(height) + 0.5)[:, None] / height - 0.5) * 2
    along = np.clip(u / 0.86, 0, 1) ** 1.7
    head = np.clip((1 - u) / 0.14, 0, 1)
    cap = np.sqrt(1 - (1 - head) ** 2)
    hot = np.exp(-(v / 0.17) ** 2) * along ** 1.6 * cap
    glow = np.exp(-(v / 0.42) ** 2) * along * cap * np.clip((1 - np.abs(v)) / 0.25, 0, 1)
    return np.stack([hot, hot, hot, glow], -1)


if __name__ == "__main__":
    save(noise(), "energy_noise.png")
    save(streak(), "spark_streak.png")
