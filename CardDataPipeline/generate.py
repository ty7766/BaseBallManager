import json
import math
from collections import Counter, defaultdict

import numpy as np

from build import defense_vector, fit, hitter_rows, pitcher_rows, position_stats, team_closers
from card_model import HITTER_INPUTS, PITCHER_INPUTS, to_rating
from season_data import primary_position

HITTER_COUNT = 158
PITCHER_COUNT = 167
HITTER_GRADE_SHARE = (36 / 158, 51 / 158)
PITCHER_GRADE_SHARE = (36 / 167, 36 / 167)
#2026 일반 카드 능력치 범위. 새 카드도 이 안에 둔다 (시그 · 골글보다 높아지지 않게)
RANGES = {'power': (38, 86), 'contact': (52, 90), 'run': (35, 88), 'defense': (52, 80),
          'velo': (65, 80), 'stuff': (55, 76), 'control': (55, 75), 'stamina': (35, 70)}
CLAMPED = Counter()
#2026 카드에서 지명타자 위주 선수의 수비 값 (최형우 55 · 김재환 52 · 전준우 52 · 한유섬 54 · 강백호 58 평균)
DH_DEFENSE = 54.0
#작성자 지정 포지션 (기록과 상관없이 이 포지션으로 둔다)
POSITION_OVERRIDES = {('강백호', 'KT'): '1B'}
#이만큼 수비하면 수비 값을 기록 그대로 쓴다. 적을수록 지명타자 값 쪽으로 섞는다
FULL_DEFENSE_INNINGS = 400.0


def rate(target, value):
    raw = to_rating(value)
    low, high = RANGES[target]
    if raw > high or raw < low:
        CLAMPED[target] += 1
    return min(high, max(low, raw))


def pick_threshold(values, target):
    """values 중 상위 target 개에 가장 가깝게 자르는 최소값"""
    ordered = sorted(values, reverse=True)
    if len(ordered) <= target:
        return ordered[-1] if ordered else 0
    return ordered[target - 1]


def assign_grades(cards, share5, share4, tiebreak):
    order = sorted(cards, key=lambda c: (c['OVR'], tiebreak(c)), reverse=True)
    n5 = round(len(order) * share5)
    n4 = round(len(order) * share4)
    for i, c in enumerate(order):
        c['grade'] = 5 if i < n5 else 4 if i < n5 + n4 else 3


def name_suffixes(cards):
    """같은 시즌 · 같은 팀 같은 이름이면 A · B 를 붙인다 (playerId 작은 쪽이 A)"""
    groups = defaultdict(list)
    for c in cards:
        groups[(c['name'], c['team'])].append(c)
    for (name, team), group in groups.items():
        if len(group) > 1:
            for i, c in enumerate(sorted(group, key=lambda c: int(c['pid']))):
                c['name'] = name + 'AB'[i] if i < 2 else name + str(i + 1)
                c['memo'].append('동명이인 %s → %s (playerId %s)' % (name, c['name'], c['pid']))


def fallback_position(pid, other_seasons):
    for defense in other_seasons:
        pos, inns = primary_position(defense.get(pid, []))
        if pos:
            return pos
    return None


def build_hitters(season, models, other_defense):
    hitters, pitchers, defense, hf = hitter_rows(season)
    pstats = position_stats(list(hf.values()))
    pool = []
    for pid, f in hf.items():
        h = hitters[pid]
        pitch_inn = sum(d['inn'] for d in defense.get(pid, []) if d['pos'] == 'P')
        field_inn = sum(d['inn'] for d in defense.get(pid, []) if d['pos'] != 'P')
        if pitch_inn > field_inn:
            continue
        pool.append((pid, f, h, field_inn))
    threshold = pick_threshold([h.get('PA_CN', 0) for _, _, h, _ in pool], HITTER_COUNT)
    cards = []
    for pid, f, h, field_inn in pool:
        if h.get('PA_CN', 0) < threshold:
            continue
        memo = []
        pos = POSITION_OVERRIDES.get((h['name'], h['team']), f['pos'])
        if pos != f['pos']:
            memo.append('작성자 지정 포지션 %s (기록 최다 %s)' % (pos, f['pos']))
        if not pos:
            pos = fallback_position(pid, other_defense)
            memo.append('그 해 수비 기록 없음(지명타자 전담) → 다른 해 최다 포지션 %s' % pos if pos else '수비 기록 없음 — 포지션 확인 필요')
        _, inns = primary_position(defense.get(pid, []))
        if inns:
            top = sorted(inns.values(), reverse=True)
            if len(top) > 1 and top[0] > 0 and top[1] / top[0] >= 0.8:
                memo.append('두 포지션 이닝이 비슷함')
        if len(h['teams']) > 1:
            memo.append('이적: ' + ' · '.join('%s %d타석' % (t, v) for t, v in h['teams'].items()))
        card = {'pid': pid, 'name': h['name'], 'team': h['team'], 'position': pos or '??', 'PA': int(h.get('PA_CN', 0)),
                'inns': inns, 'memo': memo}
        for t in ['power', 'contact', 'run']:
            card[t] = rate(t, models[t].apply(np.array([[f[k] for k in HITTER_INPUTS[t]]]))[0])
        fielded = models['defense'].apply(np.array([defense_vector(f, pos or 'LF', pstats)]))[0]
        weight = min(field_inn / FULL_DEFENSE_INNINGS, 1.0)
        card['defense'] = rate('defense', weight * fielded + (1 - weight) * DH_DEFENSE)
        if field_inn < h.get('PA_CN', 0):
            memo.append('지명타자 위주 (수비 %d이닝)' % field_inn)
        card['OVR'] = math.floor((card['power'] + card['contact'] + card['run'] + card['defense']) / 4)
        cards.append(card)
    assign_grades(cards, *HITTER_GRADE_SHARE, tiebreak=lambda c: c['PA'])
    name_suffixes(cards)
    return cards, threshold


def build_pitchers(season, models):
    hitters, pitchers, defense, hf = hitter_rows(season)
    pf = pitcher_rows(pitchers)
    closers = team_closers(pitchers, 5)
    second = {pid for pid, p in pitchers.items() if p.get('SV_CN', 0) >= 10}
    threshold = pick_threshold([p.get('IP', 0) for pid, p in pitchers.items() if pid in pf], PITCHER_COUNT)
    cards = []
    for pid, f in pf.items():
        p = pitchers[pid]
        if p.get('IP', 0) < threshold:
            continue
        memo = []
        if pid in closers or pid in second:
            pos = 'CP'
        else:
            pos = 'SP' if f['gs'] >= 0.5 else 'RP'
        if 0.3 <= f['gs'] < 0.7:
            memo.append('선발 %d / %d경기 — 선발 · 불펜 겸업' % (p.get('START_CN', 0), p.get('GAME_CN', 0)))
        if len(p['teams']) > 1:
            memo.append('이적: ' + ' · '.join('%s %.0f이닝' % (t, v) for t, v in p['teams'].items()))
        card = {'pid': pid, 'name': p['name'], 'team': p['team'], 'position': pos, 'IP': round(p.get('IP', 0), 1),
                'G': int(p.get('GAME_CN', 0)), 'GS': int(p.get('START_CN', 0)), 'SV': int(p.get('SV_CN', 0)), 'memo': memo}
        for t in ['velo', 'stuff', 'control', 'stamina']:
            card[t] = rate(t, models[t].apply(np.array([[f[k] for k in PITCHER_INPUTS[t]]]))[0])
        card['OVR'] = math.floor((card['velo'] + card['stuff'] + card['control'] + card['stamina']) / 4)
        cards.append(card)
    assign_grades(cards, *PITCHER_GRADE_SHARE, tiebreak=lambda c: c['IP'])
    name_suffixes(cards)
    return cards, threshold
