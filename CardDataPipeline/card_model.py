import os
import csv
import io
import math
from collections import defaultdict

import numpy as np

from season_data import season_players, primary_position

DATA = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Assets', 'Resources', 'Data')
FIELD_POS = ['C', '1B', '2B', '3B', 'SS', 'LF', 'CF', 'RF']


def read_cards(fn):
    return [r for r in csv.DictReader(io.open(DATA + '\\' + fn, encoding='utf-8-sig')) if r['name']]


def shrink(value, weight, mean, k):
    return (value * weight + mean * k) / (weight + k)


# ---------- 타자 ----------

def hitter_features(h, defense, league):
    pa = max(h.get('PA_CN', 0), 1)
    ab = max(h.get('AB_CN', 0), 1)
    hits = h.get('HIT_CN', 0)
    hr = h.get('HR_CN', 0)
    tb = h.get('TB_CN', 0)
    singles = hits - h.get('H2_CN', 0) - h.get('H3_CN', 0) - hr
    on_first = max(singles + h.get('BB_CN', 0) + h.get('HP_CN', 0), 1)
    raw = {
        'avg': hits / ab, 'iso': (tb - hits) / ab, 'hr': hr / pa, 'k': h.get('KK_CN', 0) / pa,
        'bb': (h.get('BB_CN', 0) + h.get('HP_CN', 0)) / pa, 'xbh': (h.get('H2_CN', 0) + h.get('H3_CN', 0)) / pa,
        'sba': h.get('SBA_CN', 0) / on_first, 'sb': h.get('SB_CN', 0) / on_first, 'tr': h.get('H3_CN', 0) / pa,
        'gdp': h.get('GD_CN', 0) / pa, 'run': max(h.get('RUN_CN', 0) - hr, 0) / max(hits + h.get('BB_CN', 0) + h.get('HP_CN', 0) - hr, 1),
    }
    k = {'avg': 150, 'iso': 150, 'hr': 200, 'k': 80, 'bb': 120, 'xbh': 200, 'sba': 60, 'sb': 60, 'tr': 300, 'gdp': 250, 'run': 150}
    f = {key: shrink(raw[key], pa, league[key], k[key]) for key in raw}
    pos, inns = primary_position(defense)
    f['pos'] = pos
    total_inn = sum(inns.values())
    f['inn'] = total_inn
    rf = cs = fp = 0.0
    if pos:
        rows = [d for d in defense if d['pos'] == pos]
        inn = sum(d['inn'] for d in rows)
        chances = sum(d['PO'] + d['A'] for d in rows)
        errors = sum(d['E'] for d in rows)
        rf = chances * 9 / inn if inn else 0
        fp = chances / (chances + errors) if chances + errors else 0.97
        sb_cs = sum(d['SB'] + d['CS'] for d in rows)
        cs = sum(d['CS'] for d in rows) / sb_cs if sb_cs else 0.25
    f['rf'], f['fp'], f['cs'] = rf, fp, cs
    return f


def league_means(hitters):
    s = defaultdict(float)
    for h in hitters.values():
        for key in ['PA_CN', 'AB_CN', 'HIT_CN', 'HR_CN', 'TB_CN', 'KK_CN', 'BB_CN', 'HP_CN', 'H2_CN', 'H3_CN', 'SBA_CN', 'SB_CN', 'GD_CN', 'RUN_CN']:
            s[key] += h.get(key, 0)
    singles = s['HIT_CN'] - s['H2_CN'] - s['H3_CN'] - s['HR_CN']
    on_first = singles + s['BB_CN'] + s['HP_CN']
    return {
        'avg': s['HIT_CN'] / s['AB_CN'], 'iso': (s['TB_CN'] - s['HIT_CN']) / s['AB_CN'], 'hr': s['HR_CN'] / s['PA_CN'],
        'k': s['KK_CN'] / s['PA_CN'], 'bb': (s['BB_CN'] + s['HP_CN']) / s['PA_CN'], 'xbh': (s['H2_CN'] + s['H3_CN']) / s['PA_CN'],
        'sba': s['SBA_CN'] / on_first, 'sb': s['SB_CN'] / on_first, 'tr': s['H3_CN'] / s['PA_CN'], 'gdp': s['GD_CN'] / s['PA_CN'],
        'run': (s['RUN_CN'] - s['HR_CN']) / (s['HIT_CN'] + s['BB_CN'] + s['HP_CN'] - s['HR_CN']),
    }


HITTER_INPUTS = {
    'power': ['iso', 'hr', 'xbh'],
    'contact': ['avg', 'k', 'bb'],
    'run': ['sba', 'sb', 'tr', 'gdp', 'run'],
}


# ---------- 투수 ----------

def pitcher_features(p, league):
    tbf = max(p.get('PA_CN', 0), 1)
    ip = max(p.get('IP', 0), 0.1)
    g = max(p.get('GAME_CN', 0), 1)
    raw = {
        'k': p.get('KK_CN', 0) / tbf, 'bb': (p.get('BB_CN', 0) + p.get('HP_CN', 0)) / tbf, 'hr': p.get('HR_CN', 0) / tbf,
        'h': p.get('HIT_CN', 0) / tbf, 'er': p.get('ER_CN', 0) * 9 / ip, 'wp': p.get('WP_CN', 0) / tbf,
    }
    k = {'k': 70, 'bb': 120, 'hr': 400, 'h': 250, 'er': 60, 'wp': 300}
    weight = {'k': tbf, 'bb': tbf, 'hr': tbf, 'h': tbf, 'er': ip, 'wp': tbf}
    f = {key: shrink(raw[key], weight[key], league[key], k[key]) for key in raw}
    f['ipg'] = ip / g
    f['gs'] = p.get('START_CN', 0) / g
    f['pitg'] = p.get('PIT_CN', 0) / g
    f['ip'] = ip
    return f


def pitcher_league(pitchers):
    s = defaultdict(float)
    for p in pitchers.values():
        for key in ['PA_CN', 'KK_CN', 'BB_CN', 'HP_CN', 'HR_CN', 'HIT_CN', 'ER_CN', 'IP', 'WP_CN']:
            s[key] += p.get(key, 0)
    return {'k': s['KK_CN'] / s['PA_CN'], 'bb': (s['BB_CN'] + s['HP_CN']) / s['PA_CN'], 'hr': s['HR_CN'] / s['PA_CN'],
            'h': s['HIT_CN'] / s['PA_CN'], 'er': s['ER_CN'] * 9 / s['IP'], 'wp': s['WP_CN'] / s['PA_CN']}


PITCHER_INPUTS = {
    'velo': ['k', 'bb', 'ipg'],
    'stuff': ['k', 'hr', 'h', 'er'],
    'control': ['bb', 'wp', 'k'],
    'stamina': ['ipg', 'gs', 'pitg'],
}


# ---------- 회귀 + 분포 맞추기 ----------

class Scaler:
    """2026 카드 값으로 선형 회귀를 맞추고, 예측값을 2026 카드 분포(평균 · 표준편차)로 옮긴다"""

    def __init__(self, x, y):
        xa = np.column_stack([x, np.ones(len(x))])
        self.coef, *_ = np.linalg.lstsq(xa, y, rcond=None)
        pred = xa @ self.coef
        self.p_mean, self.p_std = pred.mean(), pred.std()
        self.t_mean, self.t_std = y.mean(), y.std()
        self.r2 = 1 - ((y - pred) ** 2).sum() / ((y - y.mean()) ** 2).sum()
        self.corr_after = np.corrcoef(self.apply(x), y)[0, 1]

    def apply(self, x):
        xa = np.column_stack([x, np.ones(len(x))])
        pred = xa @ self.coef
        return self.t_mean + self.t_std * (pred - self.p_mean) / self.p_std


def to_rating(v):
    return int(min(95, max(30, round(v))))
