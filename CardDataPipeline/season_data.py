import json
import os
from collections import defaultdict

from kbo_fetch import CACHE, TEAMS

POS_MAP = {'포수': 'C', '1루수': '1B', '2루수': '2B', '3루수': '3B', '유격수': 'SS',
           '좌익수': 'LF', '중견수': 'CF', '우익수': 'RF', '투수': 'P'}


def num(value):
    try:
        return float(str(value).replace(',', ''))
    except ValueError:
        return 0.0


def innings(value):
    value = str(value).strip()
    if not value or value == '-':
        return 0.0
    total = 0.0
    for part in value.split():
        if '/' in part:
            a, b = part.split('/')
            total += num(a) / num(b)
        else:
            total += num(part)
    return total


def load(path, season, code):
    name = '%s_%s_%s.json' % (path.strip('/').replace('/', '_'), season, code)
    return json.load(open(os.path.join(CACHE, name), encoding='utf-8'))


HITTER_KEYS = ['GAME_CN', 'PA_CN', 'AB_CN', 'RUN_CN', 'HIT_CN', 'H2_CN', 'H3_CN', 'HR_CN', 'TB_CN', 'RBI_CN', 'SH_CN', 'SF_CN',
               'BB_CN', 'IB_CN', 'HP_CN', 'KK_CN', 'GD_CN', 'SBA_CN', 'SB_CN', 'CS_CN']
PITCHER_KEYS = ['GAME_CN', 'W_CN', 'L_CN', 'SV_CN', 'HOLD_CN', 'HIT_CN', 'HR_CN', 'BB_CN', 'HP_CN', 'KK_CN', 'R_CN', 'ER_CN',
                'CG_CN', 'QS_CN', 'PA_CN', 'PIT_CN', 'IB_CN', 'WP_CN', 'START_CN', 'SVO_CN', 'GO_CN', 'FO_CN']


def season_players(season):
    """시즌 하나의 타자 · 투수 · 수비 기록 (playerId 기준, 이적 선수는 팀별 기록을 합친다)"""
    hitters = defaultdict(lambda: {'teams': defaultdict(float)})
    pitchers = defaultdict(lambda: {'teams': defaultdict(float)})
    defense = defaultdict(list)

    for code, team in TEAMS.items():
        for path, keys, store, weight_key in (
                ('/Record/Player/HitterBasic/Basic1.aspx', HITTER_KEYS, hitters, 'PA_CN'),
                ('/Record/Player/HitterBasic/Basic2.aspx', HITTER_KEYS, hitters, None),
                ('/Record/Player/Runner/Basic.aspx', HITTER_KEYS, hitters, None),
                ('/Record/Player/PitcherBasic/Basic1.aspx', PITCHER_KEYS, pitchers, 'INN2_CN'),
                ('/Record/Player/PitcherBasic/Basic2.aspx', PITCHER_KEYS, pitchers, None),
                ('/Record/Player/PitcherBasic/Detail1.aspx', PITCHER_KEYS, pitchers, None)):
            for row in load(path, season, code):
                p = store[row['playerId']]
                p['name'] = row['name']
                p['id'] = row['playerId']
                for k in keys:
                    if k in row and k != 'GAME_CN' or (k == 'GAME_CN' and weight_key and k in row):
                        p[k] = p.get(k, 0.0) + num(row[k])
                if weight_key == 'PA_CN':
                    p['teams'][team] += num(row.get('PA_CN', 0))
                if weight_key == 'INN2_CN':
                    ip = innings(row.get('INN2_CN', '0'))
                    p['IP'] = p.get('IP', 0.0) + ip
                    p['teams'][team] += ip
        for row in load('/Record/Player/Defense/Basic.aspx', season, code):
            defense[row['playerId']].append({
                'team': team,
                'pos': POS_MAP.get(row.get('POS_SC', ''), row.get('POS_SC', '')),
                'G': num(row.get('GAME_CN', 0)), 'GS': num(row.get('START_GAME_CN', 0)),
                'inn': innings(row.get('DEFEN_INN2_CN', '0')),
                'E': num(row.get('ERR_CN', 0)), 'PO': num(row.get('PO_CN', 0)), 'A': num(row.get('ASS_CN', 0)),
                'DP': num(row.get('GDP_CN', 0)), 'PB': num(row.get('PB_CN', 0)),
                'SB': num(row.get('SB_CN', 0)), 'CS': num(row.get('CS_CN', 0)),
            })

    for store in (hitters, pitchers):
        for p in store.values():
            p['team'] = max(p['teams'].items(), key=lambda kv: kv[1])[0] if p['teams'] else ''
    return dict(hitters), dict(pitchers), dict(defense)


def primary_position(defense_rows):
    """수비 이닝이 가장 많은 야수 포지션 (투수 제외). 이닝 · 경기 수 표도 함께"""
    by_pos = defaultdict(lambda: [0.0, 0.0])
    for d in defense_rows:
        if d['pos'] == 'P':
            continue
        by_pos[d['pos']][0] += d['inn']
        by_pos[d['pos']][1] += d['G']
    if not by_pos:
        return None, {}
    best = max(by_pos.items(), key=lambda kv: (kv[1][0], kv[1][1]))[0]
    return best, {k: v[0] for k, v in by_pos.items()}
