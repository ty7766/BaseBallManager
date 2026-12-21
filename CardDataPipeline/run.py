import csv
import io
import json
from collections import Counter

import status
from build import fit
from card_model import read_cards
from generate import CLAMPED, build_hitters, build_pitchers
from season_data import season_players

TEAM_ORDER = ['기아', '삼성', 'LG', '한화', '두산', 'SSG', 'KT', 'NC', '키움', '롯데']
H_POS = ['C', '1B', '2B', '3B', 'SS', 'LF', 'CF', 'RF']
P_POS = ['SP', 'RP', 'CP']
SEASONS = (2025, 2024)
H_COLS = ['cardId', 'name', 'team', 'year', 'cardType', 'grade', 'position', 'power', 'contact', 'run', 'defense', 'OVR']
P_COLS = ['cardId', 'name', 'team', 'year', 'cardType', 'grade', 'position', 'velo', 'stuff', 'control', 'stamina', 'OVR']

status.stage(4, 'run', '2025 · 2024 선수 고르는 중')
models, pstats, report = fit(2026, '26')
other = {s: season_players(s)[2] for s in (2026, 2025, 2024)}

existing_h = read_cards('HitterCards.csv')
existing_p = read_cards('PitcherCards.csv')
next_h = max(int(c['cardId']) for c in existing_h) + 1
next_p = max(int(c['cardId']) for c in existing_p) + 1

new_h, new_p, info = [], [], {}
for season in SEASONS:
    hc, ht = build_hitters(season, models, [other[s] for s in other if s != season])
    pc, pt = build_pitchers(season, models)
    info[season] = (ht, pt, len(hc), len(pc))
    yy = '%02d' % (season % 100)
    for c in hc:
        c['year'] = yy
    for c in pc:
        c['year'] = yy
    hc.sort(key=lambda c: (TEAM_ORDER.index(c['team']), H_POS.index(c['position']) if c['position'] in H_POS else 9, -c['PA']))
    pc.sort(key=lambda c: (TEAM_ORDER.index(c['team']), P_POS.index(c['position']), -c['IP']))
    for c in hc:
        c['cardId'] = next_h
        next_h += 1
    for c in pc:
        c['cardId'] = next_p
        next_p += 1
    new_h += hc
    new_p += pc

status.stage(4, 'ok', ' / '.join('%d: 타자 %d명(%d타석 이상) · 투수 %d명(%.0f이닝 이상)' % (s, info[s][2], info[s][0], info[s][3], info[s][1]) for s in SEASONS))
status.stage(5, 'ok', '파워 · 컨택 · 주루 · 수비 / 구속 · 구위 · 제구 · 체력 → OVR = 네 값 평균(내림) → 등급은 그 해 OVR 순위로 2026 과 같은 비율. 2026 일반 카드 범위를 넘은 값 %d개는 범위 끝으로 맞춤' % sum(CLAMPED.values()))

problems = []
keys = Counter((c['name'], c['team'], c['year']) for c in new_h + [c for c in existing_h if c['cardType'] == 'N'])
problems += ['타자 일반 카드 중복: %s %s %s' % k for k, v in keys.items() if v > 1]
keys = Counter((c['name'], c['team'], c['year']) for c in new_p + [c for c in existing_p if c['cardType'] == 'N'])
problems += ['투수 일반 카드 중복: %s %s %s' % k for k, v in keys.items() if v > 1]
special = {(c['name'], c['team'], c['year']): c['cardType'] for c in existing_h + existing_p if c['cardType'] != 'N'}
for c in new_h + new_p:
    kind = special.get((c['name'], c['team'], c['year']))
    if kind:
        c['memo'].append('같은 해 %s 카드 있음' % ('시그니쳐' if kind == 'S' else '골든글러브'))
overlap = Counter((c['year'], special[(c['name'], c['team'], c['year'])]) for c in new_h + new_p if (c['name'], c['team'], c['year']) in special)
status.note('같은 선수 · 같은 해에 이미 시그니쳐 · 골든글러브 카드가 있는 일반 카드: ' + ', '.join('20%s %s %d장' % (y, '시그' if k == 'S' else '골글', v) for (y, k), v in sorted(overlap.items(), reverse=True)) + ' — 일반은 그 해 뛴 선수 전부라 함께 넣었습니다. 빼길 원하시면 말씀해 주세요')
problems += ['포지션 미정: %s %s %s' % (c['name'], c['team'], c['year']) for c in new_h if c['position'] not in H_POS]
status.stage(6, 'warn' if problems else 'ok', '중복 · 포지션 미정 %d건' % len(problems) + (' — ' + ' / '.join(problems) if problems else ' · cardId 타자 %d~%d · 투수 %d~%d' % (new_h[0]['cardId'], new_h[-1]['cardId'], new_p[0]['cardId'], new_p[-1]['cardId'])))


def inn_text(inns):
    return ' · '.join('%s %d' % kv for kv in sorted(inns.items(), key=lambda kv: -kv[1]))


cards_view = {}
for season in SEASONS:
    yy = '%02d' % (season % 100)
    hs = [c for c in new_h if c['year'] == yy]
    ps = [c for c in new_p if c['year'] == yy]
    cards_view['%d 타자' % season] = {
        'headers': ['cardId', 'name', 'team', 'position', 'grade', 'power', 'contact', 'run', 'defense', 'OVR', '타석', '포지션별 수비 이닝', '메모'],
        'numeric': [0, 5, 6, 7, 8, 9, 10],
        'rows': [[c['cardId'], c['name'], c['team'], c['position'], c['grade'], c['power'], c['contact'], c['run'], c['defense'], c['OVR'], c['PA'], inn_text(c['inns']), ' / '.join(c['memo'])] for c in hs]}
    cards_view['%d 투수' % season] = {
        'headers': ['cardId', 'name', 'team', 'position', 'grade', 'velo', 'stuff', 'control', 'stamina', 'OVR', '이닝', '경기 · 선발 · 세이브', '메모'],
        'numeric': [0, 5, 6, 7, 8, 9, 10],
        'rows': [[c['cardId'], c['name'], c['team'], c['position'], c['grade'], c['velo'], c['stuff'], c['control'], c['stamina'], c['OVR'], c['IP'], '%d · %d · %d' % (c['G'], c['GS'], c['SV']), ' / '.join(c['memo'])] for c in ps]}
status.set_key('cards', cards_view)


def row(c, cols):
    values = dict(c, cardType='N')
    return [str(values[k]) for k in cols]


with io.open('new_hitters.csv', 'w', encoding='utf-8', newline='') as f:
    w = csv.writer(f, lineterminator='\n')
    w.writerow(H_COLS + ['타석', '포지션별 수비 이닝', '메모'])
    for c in new_h:
        w.writerow(row(c, H_COLS) + [c['PA'], inn_text(c['inns']), ' / '.join(c['memo'])])
with io.open('new_pitchers.csv', 'w', encoding='utf-8', newline='') as f:
    w = csv.writer(f, lineterminator='\n')
    w.writerow(P_COLS + ['이닝', '경기', '선발', '세이브', '메모'])
    for c in new_p:
        w.writerow(row(c, P_COLS) + [c['IP'], c['G'], c['GS'], c['SV'], ' / '.join(c['memo'])])
json.dump({'hitters': [row(c, H_COLS) for c in new_h], 'pitchers': [row(c, P_COLS) for c in new_p], 'clamped': dict(CLAMPED)},
          open('new_cards.json', 'w', encoding='utf-8'), ensure_ascii=False)
print('hitters', len(new_h), 'pitchers', len(new_p), 'clamped', dict(CLAMPED), 'problems', problems)
