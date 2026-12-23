import json
import sys
from collections import Counter, defaultdict

import numpy as np

from card_model import (FIELD_POS, HITTER_INPUTS, PITCHER_INPUTS, Scaler, hitter_features, league_means,
                        pitcher_features, pitcher_league, read_cards, to_rating)
from season_data import season_players, primary_position

HITTER_TARGETS = ['power', 'contact', 'run', 'defense']
PITCHER_TARGETS = ['velo', 'stuff', 'control', 'stamina']


def match_cards(cards, players):
    """2026 카드 ↔ 2026 기록 (이름 + 팀, 안 되면 이름이 하나뿐일 때)"""
    by_name_team = defaultdict(list)
    by_name = defaultdict(list)
    for p in players.values():
        by_name_team[(p['name'], p['team'])].append(p)
        for team in p['teams']:
            if (p['name'], team) not in by_name_team or p not in by_name_team[(p['name'], team)]:
                by_name_team[(p['name'], team)].append(p)
        by_name[p['name']].append(p)
    pairs, missing = [], []
    for c in cards:
        hit = by_name_team.get((c['name'], c['team']), [])
        if len(hit) != 1:
            hit = by_name.get(c['name'], []) if len(by_name.get(c['name'], [])) == 1 else hit
        if len(hit) == 1:
            pairs.append((c, hit[0]))
        else:
            missing.append((c['name'], c['team'], len(hit)))
    return pairs, missing


def position_stats(features):
    """포지션별 수비 범위 · 수비율 평균 · 표준편차 (주전급만)"""
    stats = {}
    for pos in FIELD_POS:
        rows = [f for f in features if f['pos'] == pos and f['inn'] >= 200]
        rf = np.array([f['rf'] for f in rows]) if rows else np.array([0.0])
        fp = np.array([f['fp'] for f in rows]) if rows else np.array([0.97])
        cs = np.array([f['cs'] for f in rows]) if rows else np.array([0.25])
        stats[pos] = (rf.mean(), rf.std() or 1, fp.mean(), fp.std() or 1, cs.mean(), cs.std() or 1)
    return stats


def defense_vector(f, pos, pstats):
    rf_m, rf_s, fp_m, fp_s, cs_m, cs_s = pstats[pos]
    w = min(f['inn'] / 600.0, 1.0)
    onehot = [1.0 if pos == p else 0.0 for p in FIELD_POS]
    return onehot + [w * (f['rf'] - rf_m) / rf_s, w * (f['fp'] - fp_m) / fp_s,
                     w * ((f['cs'] - cs_m) / cs_s if pos == 'C' else 0.0)]


def hitter_rows(season):
    hitters, pitchers, defense = season_players(season)
    league = league_means(hitters)
    feats = {}
    for pid, h in hitters.items():
        if h.get('PA_CN', 0) <= 0:
            continue
        f = hitter_features(h, defense.get(pid, []), league)
        f['pid'] = pid
        feats[pid] = f
    return hitters, pitchers, defense, feats


def pitcher_rows(pitchers):
    league = pitcher_league(pitchers)
    return {pid: pitcher_features(p, league) for pid, p in pitchers.items() if p.get('IP', 0) > 0}


def role(p, f, closers):
    if p['id'] in closers:
        return 'CP'
    return 'SP' if f['gs'] >= 0.5 else 'RP'


def team_closers(pitchers, min_saves):
    """팀마다 세이브가 가장 많은 투수 (min_saves 이상)"""
    best = {}
    for pid, p in pitchers.items():
        sv = p.get('SV_CN', 0)
        if sv >= min_saves and (p['team'] not in best or sv > best[p['team']][1]):
            best[p['team']] = (pid, sv)
    return {pid for pid, _ in best.values()}


def fit(season=2026, card_year='26'):
    hitters, pitchers, defense, hf = hitter_rows(season)
    pf = pitcher_rows(pitchers)
    hcards = [c for c in read_cards('HitterCards.csv') if c['cardType'] == 'N' and c['year'] == card_year]
    pcards = [c for c in read_cards('PitcherCards.csv') if c['cardType'] == 'N' and c['year'] == card_year]

    hpairs, hmiss = match_cards(hcards, {k: v for k, v in hitters.items() if k in hf})
    ppairs, pmiss = match_cards(pcards, {k: v for k, v in pitchers.items() if k in pf})

    pstats = position_stats(list(hf.values()))
    models = {}
    for t in ['power', 'contact', 'run']:
        x = np.array([[hf[p['id']][k] for k in HITTER_INPUTS[t]] for c, p in hpairs])
        y = np.array([float(c[t]) for c, p in hpairs])
        models[t] = Scaler(x, y)
    x = np.array([defense_vector(hf[p['id']], c['position'], pstats) for c, p in hpairs])
    y = np.array([float(c['defense']) for c, p in hpairs])
    models['defense'] = Scaler(x, y)

    for t in PITCHER_TARGETS:
        x = np.array([[pf[p['id']][k] for k in PITCHER_INPUTS[t]] for c, p in ppairs])
        y = np.array([float(c[t]) for c, p in ppairs])
        models[t] = Scaler(x, y)

    report = {'hitter_matched': len(hpairs), 'hitter_missing': hmiss, 'pitcher_matched': len(ppairs), 'pitcher_missing': pmiss,
              'fit': {t: (round(m.r2, 3), round(m.corr_after, 3)) for t, m in models.items()}}

    agree = Counter()
    disagree = []
    for c, p in hpairs:
        pos, inns = primary_position(defense.get(p['id'], []))
        agree[pos == c['position']] += 1
        if pos != c['position']:
            disagree.append((c['name'], c['team'], c['position'], pos, {k: round(v) for k, v in inns.items()}))
    report['position_agree'] = dict(agree)
    report['position_disagree'] = disagree

    for min_sv in (1, 5, 10):
        closers = team_closers(pitchers, min_sv)
        r = Counter((c['position'], role(p, pf[p['id']], closers)) for c, p in ppairs)
        report['role_check_sv%d' % min_sv] = {'%s->%s' % k: v for k, v in sorted(r.items())}
    report['pitcher_cp_saves'] = sorted([(c['name'], c['team'], int(p.get('SV_CN', 0))) for c, p in ppairs if c['position'] == 'CP'], key=lambda x: -x[2])
    report['hitter_pa_min'] = sorted(int(p.get('PA_CN', 0)) for c, p in hpairs)[:10]
    report['pitcher_ip_min'] = sorted(round(p.get('IP', 0), 1) for c, p in ppairs)[:10]
    return models, pstats, report


if __name__ == '__main__':
    models, pstats, report = fit(2026)
    json.dump(report, open('fit_report.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(json.dumps({k: v for k, v in report.items() if k not in ('position_disagree',)}, ensure_ascii=False, indent=1)[:3000])
    print('disagree', len(report['position_disagree']))
    for d in report['position_disagree']:
        print(' ', d)
