import datetime
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
PATH = os.path.join(HERE, 'status.json')

STAGES = [
    'KBO 기록실 페이지 구조 확인',
    '2026 · 2025 · 2024 기록 수집 (팀별 전 선수)',
    '2026 카드 값 ↔ 2026 실제 기록으로 환산식 맞추기',
    '포지션 규칙 검증 (2026 카드 포지션과 비교)',
    '2025 · 2024 선수 고르기 (출전량 순, 2026 과 같은 분량)',
    '능력치 · OVR · 등급 계산',
    '검토 (분포 · 포지션 · 동명이인)',
    '저장소 CSV 추가 + 드라이브 검토용 시트 올리기',
]


def load():
    if os.path.exists(PATH):
        return json.load(open(PATH, encoding='utf-8'))
    return {'stages': [{'name': n, 'status': 'wait', 'detail': ''} for n in STAGES], 'notes': []}


def save(state):
    state['updated'] = datetime.datetime.now().strftime('%H:%M:%S')
    tmp = PATH + '.tmp'
    json.dump(state, open(tmp, 'w', encoding='utf-8'), ensure_ascii=False)
    os.replace(tmp, PATH)


def stage(index, status, detail=None):
    state = load()
    state['stages'][index]['status'] = status
    if detail is not None:
        state['stages'][index]['detail'] = detail
    save(state)


def set_key(key, value):
    state = load()
    state[key] = value
    save(state)


def note(text):
    state = load()
    if text not in state['notes']:
        state['notes'].append(text)
    save(state)


if __name__ == '__main__':
    stage(int(sys.argv[1]), sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else None)
