import sys, time
from kbo_fetch import fetch_table, TEAMS
PATHS = ['/Record/Player/HitterBasic/Basic1.aspx', '/Record/Player/HitterBasic/Basic2.aspx', '/Record/Player/Runner/Basic.aspx',
         '/Record/Player/PitcherBasic/Basic1.aspx', '/Record/Player/PitcherBasic/Basic2.aspx', '/Record/Player/PitcherBasic/Detail1.aspx',
         '/Record/Player/Defense/Basic.aspx']
for season in (2026, 2025, 2024):
    for code in TEAMS:
        for path in PATHS:
            for attempt in range(3):
                try:
                    rows = fetch_table(path, season, code)
                    break
                except Exception as e:
                    print('retry', season, code, path, e, flush=True); time.sleep(3)
            print(season, code, path.split('/')[-2] + '/' + path.split('/')[-1], len(rows), flush=True)
print('DONE')
