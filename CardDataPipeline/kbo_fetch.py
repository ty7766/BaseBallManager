import html as H
import json
import os
import re
import time

import requests

BASE = 'https://www.koreabaseball.com'
P = 'ctl00$ctl00$ctl00$cphContents$cphContents$cphContents$'
CACHE = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'cache')
TEAMS = {'SS': '삼성', 'KT': 'KT', 'HT': '기아', 'LG': 'LG', 'OB': '두산', 'SK': 'SSG', 'LT': '롯데', 'NC': 'NC', 'HH': '한화', 'WO': '키움'}

session = requests.Session()
session.headers['User-Agent'] = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)'


def hidden_fields(text):
    fields = {}
    for tag in re.findall(r'<input[^>]*type="hidden"[^>]*>', text):
        name = re.search(r'name="([^"]+)"', tag)
        value = re.search(r'value="([^"]*)"', tag)
        if name:
            fields[name.group(1)] = H.unescape(value.group(1)) if value else ''
    return fields


def select_values(text):
    values = {}
    for m in re.finditer(r'<select[^>]*name="([^"]+)"[^>]*>(.*?)</select>', text, re.S):
        sel = re.search(r'<option[^>]*selected="selected"[^>]*value="([^"]*)"', m.group(2)) or \
              re.search(r'<option[^>]*value="([^"]*)"[^>]*selected="selected"', m.group(2)) or \
              re.search(r'<option[^>]*value="([^"]*)"', m.group(2))
        values[m.group(1)] = sel.group(1) if sel else ''
    return values


def postback(url, text, target, overrides):
    data = hidden_fields(text)
    data.update(select_values(text))
    data.update(overrides)
    data['__EVENTTARGET'] = target
    data['__EVENTARGUMENT'] = ''
    time.sleep(0.4)
    r = session.post(url, data=data, timeout=30)
    r.encoding = 'utf-8'
    return r.text


def parse_rows(text):
    m = re.search(r'<table[^>]*class="tData01[^"]*"[^>]*>(.*?)</table>', text, re.S)
    if not m:
        return []
    rows = []
    for tr in re.findall(r'<tr>(.*?)</tr>', m.group(1), re.S):
        tds = re.findall(r'<td([^>]*)>(.*?)</td>', tr, re.S)
        if not tds:
            continue
        row = {}
        for i, (attrs, inner) in enumerate(tds):
            pid = re.search(r'playerId=(\d+)', inner)
            if pid:
                row['playerId'] = pid.group(1)
                row['name'] = re.sub(r'<[^>]+>', '', inner).strip()
                continue
            key = re.search(r'data-id="([^"]+)"', attrs)
            val = H.unescape(re.sub(r'<[^>]+>', '', inner)).strip()
            if key:
                row[key.group(1)] = val
            else:
                row['col%d' % i] = val
        if 'playerId' in row:
            rows.append(row)
    return rows


def page_numbers(text):
    return sorted({int(n) for n in re.findall(r'ucPager\$btnNo(\d+)', text)})


def fetch_table(path, season, team, extra=None):
    """팀 · 시즌 하나의 전 선수 행. 캐시가 있으면 읽는다"""
    key = '%s_%s_%s%s.json' % (path.strip('/').replace('/', '_'), season, team, '_' + '_'.join('%s=%s' % kv for kv in sorted((extra or {}).items())) if extra else '')
    cache_path = os.path.join(CACHE, key)
    if os.path.exists(cache_path):
        return json.load(open(cache_path, encoding='utf-8'))

    url = BASE + path
    r = session.get(url, timeout=30)
    r.encoding = 'utf-8'
    text = r.text
    text = postback(url, text, P + 'ddlSeason$ddlSeason', {P + 'ddlSeason$ddlSeason': str(season)})
    text = postback(url, text, P + 'ddlTeam$ddlTeam', {P + 'ddlSeason$ddlSeason': str(season), P + 'ddlTeam$ddlTeam': team})
    for name, value in (extra or {}).items():
        text = postback(url, text, P + name, {P + 'ddlSeason$ddlSeason': str(season), P + 'ddlTeam$ddlTeam': team, P + name: value})

    rows = parse_rows(text)
    seen_pages = {1}
    pages = [n for n in page_numbers(text) if n not in seen_pages]
    while pages:
        n = pages.pop(0)
        text = postback(url, text, P + 'ucPager$btnNo%d' % n, {})
        seen_pages.add(n)
        rows += parse_rows(text)
        pages = [m for m in page_numbers(text) if m not in seen_pages]

    os.makedirs(CACHE, exist_ok=True)
    json.dump(rows, open(cache_path, 'w', encoding='utf-8'), ensure_ascii=False)
    return rows
