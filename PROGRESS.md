# PROGRESS.md — 베이스볼 매니저 진행상황

> **읽는 순서**: 1장(현재 위치) → 2장(다음 할 일) → 필요 시 3~6장(규칙·결정·수치)
> 7장은 과거 이력 요약이므로 맥락이 필요할 때만 본다.
> 세션 1~43의 상세 기록은 git 히스토리(`PROGRESS.md` 이전 버전)에 남아 있다.

---

## 1. 현재 위치

| 로드맵 | 상태 |
|---|---|
| 1 데이터 레이어 / 2 인벤토리 / 3 뽑기 / 4 강화 / 5 훈련·돌파 | ✅ |
| 6 경기 시뮬레이션 엔진 / 7 인터럽트·수동 교체 | ✅ |
| 8 리그 시스템 (일정·순위표·진행·포스트시즌·저장) | ✅ |
| 10 골든글러브 제작 / 재화 / 분해 / 카드 조합 | ✅ |
| **9 경기 UI** | ✅ **구현 완료** (세션 52) |
| **UI 전체 (로비 · 수급 · 육성 · 가을야구)** | ✅ **구현 완료** (세션 53) — 화면 19장. 2-7 참고 |
| **UI 프리팹 전환** | ✅ **완료** (세션 56) — 화면 19장을 `Resources/UI/Screens` 에 구웠다. 2-0-C 참고 |
| **11 튜토리얼** | ⏭️ 미착수 (최종 작업). 새 게임 → 뽑기권 지급 → 안내 토스트까지는 흐름에 들어가 있다 |

**현재 트랙: 신규 기능** (12-23~, 브랜치 `feature/league-speed`, PR #27 · `fdb57c6` 머지 12-24) — 리그 배속 · 건너뛰기와 화면 손질 8건 (2-0-X), 연속 경기 · 경기 MVP (2-0-W), 업적 1차 (2-0-V2), 시작 선수단 · 라인업 교체 전용 (2-0-V3) 완료. 골든글러브 카드도 완료 (PR #28 · `7f9ff69`). **보상은 다른 기능을 다 만든 뒤 마지막에 한다** (12-25 작성자 결정. 추가 업적은 12-29 에 먼저 함)

**최근 (12-30, 브랜치 `feature/card-collection`): 도감 · 정렬** — 로비에 도감(획득 컬러 · 미획득 흑백), 모든 카드 목록에 정렬 버튼 (2-0-V14)

**바로 전 (완료, PR #37 · `36572db` 머지 12-30): 골든글러브 사진 마지막 4장** — 김선빈 · 최정 · 유한준 · 김혜성. 골든글러브 194명 중 184명 사진 · 10명 실루엣으로 끝 (기록은 선수 사진 항목의 12-30)

**그 전 (완료, PR #36 · `6a7e936` 머지 12-29, 브랜치 `feature/league`): 리그** — 난이도 선택 화면과 리그 엠블럼 · 경기 전 · 중계 · 경기 후 · 교체 화면 새 배치 (2-0-V13)

**그 전 (완료, PR #35 · `bf7848f` 머지 12-29, 브랜치 `feature/achievement`): 업적** — 6종 → 20종 · 깬 업적은 종류마다 한 줄 (2-0-V12)

**그 전 (완료, PR #34 · `103a880` 머지 12-29, 브랜치 `feature/golden-glove-craft`): 골든글러브 제작** — 카드 목록과 필터 · 미리보기 카드에 팀 로고 (2-0-V11)

**그 전 (완료, PR #33 · `84600d9` 머지 12-29, 브랜치 `feature/combine-dismantle`): 조합 · 분해** — 조합 등록 · 완료 연출 새로 · 키운 재료 확인 창 · 분해 화면과 완료 창 크게 (2-0-V10)

**그 전 (완료, PR #32 · `106817d` 머지 12-29, 브랜치 `feature/card-growth`): 강화 · 훈련** — 강화 포인트 게이지 · 등급별 훈련 상한과 일괄 훈련 · 강화 훈련 이펙트 (2-0-V9)

**그 전 (완료, PR #31 · `2a197f9` 머지 12-27, 브랜치 `feature/gacha`): 뽑기** — 확률 보기 창 · 천장 상자 · 뽑기권만 남긴 재화 줄 · 카드 뒷면 정리 (2-0-V8)

**그 전 (완료, PR #30 · `f692f35` 머지 12-27, 브랜치 `feature/lineup-inventory`): 라인업과 인벤토리** — 카드 보너스(팀 · 시그니쳐 · 골든글러브)와 상세 창 · 팀 OVR · 라인업 화면 새 배치 (2-0-V7)

**그 전 (완료, PR #29 · `9d2aaf2` 머지 12-27, 브랜치 `feature/club-level`): 구단 레벨 혜택을 없애고 5레벨 단위 업적으로** (2-0-V6). 그 앞은 **구단 레벨 · 팀 보너스** (2-0-V4)와 **화면 손질 8건 · 연도 보너스 · 닉네임 · 라인업 알림** (2-0-V5) — 구현 · 에디터 확인 · 병합 완료. 휴대폰은 작성자가 확인 (12-26)

**바로 전 (12-25, 브랜치 `feature/golden-glove-photos`): 골든글러브 사진** — 복원(워터마크 지우기 · 키우기) · 옛날 사진 색 보정 · 사진 없는 선수 실루엣 · 이호성(기아) 제외. 기록은 선수 사진 항목의 12-25

**그 전 (완료, PR #26 · `a3af0a8` 머지 12-23): 인게임 점검 18건** (12-21~, 메인 세션) — 작성자가 플레이하며 찾은 버그 · 어색한 점 · 기능 추가를 하나씩 처리한다. 노말 · 시그 카드 사진 772장은 위치까지 맞춰 끝났고 골든글러브는 194장 중 184장을 넣고 10장은 실루엣 (12-30)

**함께 진행: 일반 카드 데이터 채우기** (12-06~, 구글 시트 원본, 밸런스 세션) — 2025 · 2024 완료, 다음 연도는 작성자 지시 대기. 기록은 2장 맨 위

**완료 (브랜치 `feature/starting-signature`): 게임 설정 한곳 모으기** (11-29, 커밋 12-21) — 작성자가 정하는 수치를 씬 `게임 설정` 아래 11개 설정 오브젝트로

**바로 전 작업 (완료): 시작 시그니쳐 3장 중 1장 고르기** (11-29, 같은 브랜치 `805bd8e`)

**직전 트랙 (완료): 2차 리팩토링 · 최적화** (세션 70 착수, 브랜치 `feature/optimization`, PR #25 · `bda3e9e` 머지 11-29) — 계획은 2-0, 파일 목록은 1-1, 기준선은 1-2

**1차 트랙 (완료): 전체 코드 검수·리팩토링** (세션 41~48, 브랜치 `refactoring/Code-Structure-Refactoring`, PR #19 · `bff7059` 머지)

작성 순서(git 커밋 기준)대로 `.cs` 한 개씩 검수한다.
**세션 46부터 Claude가 검수 → 수정 적용 → 커밋까지 직접 수행한다.** (세션 45까지는 diff 제시만 하고 작성자가 반영)
시그니처 변경으로 깨지는 호출부도 **미루지 않고 그 자리에서 함께 고친다.**

| # | 파일 | 상태 |
|---|---|---|
| 1~6 | `CardType` · `CardGrade` · `CardMasterData` · `HitterMasterData` · `PitcherMasterData` · `CardCSVLoader` | ✅ |
| 7~10 | `CardInstance` · `CardDataManager` · `PlayerTypeFilter` · `CardFilter` | ✅ |
| 11 | `Inventory/InventoryManager` | ✅ (List → Dictionary 전환) |
| 12~14 | `GachaType` · `GachaResult` · `GachaManager` | ✅ |
| 15 | `Player/PlayerDataManager` | ✅ |
| 16 | `Enhance/EnhanceManager` | ✅ |
| 17~18 | `Train/TrainManager` · `Train/BreakthroughManager` | ✅ |
| 19~22 | `Line Up/` 4개 (포지션 enum·파서 · `LineUpManager` · `LineUpAutoFill`) | ✅ |
| 23~37 | `Simulation/` 15개 | ✅ |
| 38~43 | `ProbabilityModels/` 6개 (+ `RunnerLookup` 신규) | ✅ |
| 44~46 | `Builders/` 2개 · `Cards/CardStatsCalculator` | ✅ |
| 47~51 | `Record/` 5개 | ✅ |
| 52~72 | `League/` 21개 | ✅ (구조 수정 + 주석 규칙) |
| 73~77 | `Player/` · `Save/` 5개 | ✅ |
| 78~82 | `Currency/` · `Dismantle` · `Combine` · `GoldenGlove` · `Core` | ✅ (싱글톤 전환 + 주석 규칙) |

**전 파일 정밀 검수 완료 (1·2회차).**

**세션 48: 3회차 전수 검수 — 결함 9종을 하니스로 실측 확인한 뒤 전부 수정.** 검증 50건 전건 통과.
남은 미해결은 아래 2-1의 🔴 `StatBaseline` 드리프트 하나뿐이다 (코드가 아니라 데이터 문제).

### 1-1. 2차 리팩토링 · 최적화 대상 (세션 70, 11-18)

- 대상: 1차 머지(`bff7059`, 09-27) 이후 추가 · 수정된 `.cs` — 런타임 135개(약 26,000줄) + 에디터 도구 12개. `Plugins/Demigiant/DOTween` 모듈 9개는 외부 코드라 제외
- 방식: #1~#42 는 Claude 가 수정안을 완성 코드로 제시 → **작성자가 직접 입력** → Claude 가 Read 로 확인 · 컴파일 검증 (#37 만 Claude 작성). **#43 부터는 작성자 요청(11-22)으로 Claude 가 직접 수정 · 컴파일 · 프리팹 굽기 · 플레이 확인까지 한다**
- 순서: 1차와 같이 커밋 순. 같은 커밋 안에서는 로직 → `UI/Core` → `Widgets` → `Screens` → `Flow` (의존 받는 쪽 먼저)
- `미미` = 1차 때 전문을 본 파일에 시그니처 전파 · 주석 삭제만 있었던 것 → 바뀐 줄만 확인
- 기준선 먼저: 현재 코드로 개발 빌드를 폰에 깔고 화면별 프로파일러 수치를 기록한다. 기기에서 병목으로 드러난 파일은 순서와 무관하게 앞당긴다

| # | 파일 | 구분 | 줄 | 상태 |
|---|---|---|---|---|
| 1 | `Player/SubstitutionMode.cs` | 신규 | 8 | ✅ |
| 2 | `Simulation/HitterSnapshot.cs` | 수정 +16 −1 | 37 | ✅ |
| 3 | `Simulation/PitcherSnapshot.cs` | 수정 +16 −1 | 37 | ✅ |
| 4 | `Simulation/PitcherState.cs` | 수정 +1 −1 · 미미 | 83 | ✅ |
| 5 | `Builders/SimulationContextBuilder.cs` | 수정 +2 −2 · 미미 | 181 | ✅ |
| 6 | `Builders/AiRosterBuilder.cs` | 수정 +2 −2 · 미미 | 146 | ✅ |
| 7 | `Simulation/GamePlaybackDriver.cs` | 신규 | 173 | ✅ |
| 8 | `Player/PlayerSaveData.cs` | 수정 +21 −0 | 90 | ✅ |
| 9 | `Player/PlayerDataManager.cs` | 수정 +35 −1 | 114 | ✅ |
| 10 | `Player/PlayerSaveService.cs` | 수정 +60 −2 | 435 | ✅ |
| 11 | `League/LeagueManager.cs` | 수정 +57 −0 | 461 | ✅ |
| 12 | `Cards/CardMasterData.cs` | 수정 +24 −1 | 55 | ✅ |
| 13 | `Cards/HitterMasterData.cs` | 수정 +2 −2 · 미미 | 21 | ✅ |
| 14 | `Cards/PitcherMasterData.cs` | 수정 +2 −2 · 미미 | 21 | ✅ |
| 15 | `CSVParse/CardCSVLoader.cs` | 수정 +41 −4 | 219 | ✅ |
| 16 | `Simulation/GameSession.cs` | 수정 +5 −0 · 미미 | 102 | ✅ |
| 17 | `Simulation/LiveGameController.cs` | 수정 +32 −0 | 122 | ✅ |
| 18 | `League/LeagueRunner.cs` | 수정 +75 −0 | 159 | ✅ |
| 19 | `UI/Core/LeagueTierNames.cs` | 신규 | 26 | ✅ |
| 20 | `UI/Core/PlayerLabelFormat.cs` | 신규 | 34 | ✅ |
| 21 | `UI/Core/UiPalette.cs` | 신규 | 186 | ✅ |
| 22 | `UI/Core/UiSprites.cs` | 신규 | 81 | ✅ |
| 23 | `UI/Core/UiFontProvider.cs` | 신규 | 105 | ✅ |
| 24 | `UI/Core/PlayLogTextProvider.cs` | 신규 | 103 | ✅ |
| 25 | `UI/Core/UiBuilder.cs` | 신규 | 349 | ✅ |
| 26 | `UI/Core/UiRouter.cs` | 신규 | 88 | ✅ |
| 27 | `UI/Widgets/UiRowState.cs` | 신규 | 11 | ✅ |
| 28 | `UI/Widgets/CardVisualLookup.cs` | 신규 | 49 | ✅ |
| 29 | `UI/Widgets/StaminaBarView.cs` | 신규 | 76 | ✅ |
| 30 | `UI/Widgets/TeamEmblemView.cs` | 신규 | 85 | ✅ |
| 31 | `UI/Widgets/PlayerChipView.cs` | 신규 | 112 | ✅ |
| 32 | `UI/Widgets/BaseDiamondView.cs` | 신규 | 126 | ✅ |
| 33 | `UI/Widgets/StatTableView.cs` | 신규 | 156 | ✅ |
| 34 | `UI/Widgets/LineScoreView.cs` | 신규 | 180 | ✅ |
| 35 | `UI/Widgets/ScoreboardView.cs` | 신규 | 218 | ✅ |
| 36 | `UI/Widgets/LineupRowView.cs` | 신규 | 229 | ✅ |
| 37 | `UI/Widgets/PlayLogView.cs` | 신규 | 376 | ✅ Claude 작성(작성자 요청) · 줄 칸 32개를 돌려 쓰는 구조 + `PlayLogRowView` · `PlayLogEntry` · `PlayLogEntryKind` 신규. 중계 GameObject 경기당 약 700 → 224 · 첫 경기 TMP 생성 약 300 → 0. `LiveGameScreen` 프리팹 다시 구움. 플레이 확인 중 기존 버그 수정: 경기 초반(내용 < 뷰포트) 정규화 위치가 소수점 오차로 1 이 돼 최신 따라가기가 저절로 풀림 → 맨 아래에서 올라간 거리(40px)로 판정 |
| 38 | `UI/Screens/TitleScreen.cs` | 신규 | 231 | ✅ private 주석 3개 |
| 39 | `UI/Screens/TeamSelectScreen.cs` | 신규 | 154 | ✅ `EnsureButton` 반복마다 같은 격자 폭·왼쪽 계산을 반복문 밖으로 · 주석 3개 |
| 40 | `UI/Screens/LeagueScreen.cs` | 신규 | 278 | ✅ 리그 없음 갈래가 지난 리그의 티어·진행 글자·순위표를 남기던 문제 → 글자 비우기 + `_standings.Fill` 맨 위로 · 콜백 필드 순서 · 주석 8개 |
| 41 | `UI/Screens/PreGameScreen.cs` | 신규 | 291 | ✅ 콜백 필드 순서 · 주석 3개 |
| 42 | `UI/Screens/LiveGameScreen.cs` | 신규 | 247 | ✅ 다음 타자 글자를 타석마다 `NameWithYear` 로 새로 만들던 것 → 캐시된 `DisplayName` (타석당 할당 2 → 0) · 필드 순서 |
| 43 | `UI/Screens/PauseSubstitutionScreen.cs` | 신규 | 537 | ✅ 내 팀/상대 명단 삼항 8곳 + 현재 투수 삼항 3곳 → `Open` 때 `CacheRosters` · `GetCurrentPitcher` · 선택 없음 `-1` 10곳 → `NoSelection` · 주자 문구 `+=` 조립 → 8칸 표(할당 0) · 패널 비율 상수화. 프리팹 다시 구워 ID 제외 4만 3,697줄 동일 확인 |
| 44 | `UI/Screens/PostGameScreen.cs` | 신규 | 289 | ✅ 다음 경기에도 지난 투수 탭 · 가로 스크롤이 남던 문제 → `OnHidden` 초기화(+ `StatTableView.ResetScroll`) · 타율 `.000` 형식 + 고정 문화권(쉼표 소수점 기기 대비, `StandingsRowView` 승률도) · 열거자 박싱 제거 |
| 45 | `UI/Flow/RosterBootstrapper.cs` | 신규 | 70 | ✅ 빠른 시작마다 이미 받은 튜토리얼 보상을 다시 요청해 경고를 찍던 호출 제거 · 뽑기권 부족은 `LogWarning` · 낡은 요약 갱신 |
| 46 | `UI/Flow/AppFlowController.cs` | 신규 | 546 | ✅ `_currentGame` + `_hasCurrentGame` → `LeagueGame?` (경기 끝나면 비움) · 껍데기 메서드 2개 제거 · `EnterLeague` 저장을 null 검사 헬퍼로 · 생명주기 순서 · 주석 22개 |
| 47 | `UI/GameUiBootstrap.cs` | 신규 | 97 | ✅ public `CreateCanvas` 위치 · `GetComponent` → 캐스팅 · 주석 |
| 48 | `Gacha/GachaResult.cs` | 수정 +16 −0 | 33 | ✅ `NoInstanceId` 를 `InventoryManager.InvalidInstanceId` 로 묶음 (같은 뜻의 -1 이 두 곳에 따로 있던 것) |
| 49 | `Gacha/GachaManager.cs` | 수정 +42 −10 | 401 | ✅ 바뀐 줄(기록 · instanceId 담기) 문제 없음. 인벤토리 공간은 `CanRoll` 이 먼저 확인해 `AddCard` 실패 경로 없음 |
| 50 | `UI/Core/CardDisplayInfo.cs` | 신규 | 213 | ✅ AI 카드 표시 정보마다 `new CardInstance` (+ 훈련 배열) → 정적 빈 카드 1개 재사용. 중계 칩이 AI 타자마다 부르던 할당 제거 (플레이 실측 2만 회 0B, 예전 회당 약 48B · 값 6장 동일) · 멤버 순서 |
| 51 | `UI/Core/PlayerPhotoProvider.cs` | 신규 | 124 | ✅ 변경 없음 (원본 12장 LRU 는 List 로 충분 · 대기 콜백 묶기 · 주석 규칙 충족) |
| 52 | `UI/Widgets/ToastView.cs` | 신규 | 80 | ✅ 안내 2개가 같은 프레임에 뜨면 올라오던 중간 위치를 목표로 읽어 토스트가 40px 아래에 굳던 문제 · 사라지는 중에 온 새 안내가 같이 꺼지던 문제 → 연출을 들고 있다 끊고 제자리에서 시작 (플레이 확인) · 안 쓰는 `Root` 제거. 함께: `AppFlowController.OnClaimSeasonRewards` 가 순위 보상 안내를 곧바로 "다음 리그" 안내로 덮어쓰던 것 수정 |
| 53 | `UI/Widgets/CurrencyBarView.cs` | 신규 | 119 | ✅ public `Refresh` 를 `BuildWidget` 위로 |
| 54 | `UI/Widgets/CardView.cs` | 신규 | 824 | ✅ 그리드 스크롤마다 칸을 다시 그릴 때 만들던 문자열 4개(OVR · 로고 경로 · 이름+연도 · 강화) → 공용 `NumberTexts`(신규, 0~999) · 카드별 이름 / 팀별 경로 / 단계별 강화 글자 캐시 · 두 자리 OVR 최대 폭 글자를 카드마다 10번 재던 것 → 전체 1번 · `SetCard` `in` 전달 · 뒷면 막대 좌표 상수화 · 안 쓰는 `parent` 매개변수 · 멤버 순서 · 주석. 프리팹 다시 구워 ID 제외 동일 확인 · 플레이에서 칸 글자 확인. 메모: 라인업 카드는 뒷면을 만들고 뒤집지 않음 → #62 에서 |
| 55 | `UI/Widgets/CardCellView.cs` | 신규 | 226 | ✅ 칸을 붙일 때마다 `OnClicked` · `OnLongPressed` 대리자를 4개씩 새로 만들던 것 → 생성자에서 한 번 · 중복 클릭 설정 제거 · public 멤버 위치 · "2초" 낡은 주석 · 주석 |
| 56 | `UI/Widgets/CardGridView.cs` | 신규 | 474 | ✅ `RefreshBlocked` 가 칸마다 인벤토리 · 마스터를 다시 조회하던 것 → 이미 든 `_items` 사용 · `-1` → `NoSlot` · 직렬화 필드 순서 · 안 쓰는 `parent` · 기본값 매개변수 제거 · 열거자 박싱 1곳 · 주석. 프리팹 3개 다시 구워 ID 제외 동일 |
| 57 | `UI/Screens/CardPickerScreen.cs` | 신규 | 192 | ✅ 필드 순서 · 목록 `readonly` · 요약 정정(고를 수 없는 카드는 흐리게가 아니라 목록에서 뺀다) · 주석 |
| 58 | `UI/Screens/CardDetailScreen.cs` | 신규 | 114 | ✅ 뒤집은 채로 닫고 다른 카드를 열면 앞면인데 "다시 누르면 앞면으로" 안내가 남던 문제 → 열 때 앞면 안내로 (플레이 확인) · 필드 순서 · 주석 |
| 59 | `UI/Screens/LobbyScreen.cs` | 신규 | 201 | ✅ 주석 1개. 엠블럼 `SetTeam` 은 같은 팀이면 건너뛰어 매번 불러도 됨 |
| 60 | `UI/Screens/InventoryScreen.cs` | 신규 | 188 | ✅ 확장 버튼 비용 "골드 1000" → "골드 1,000" (확인 창과 같은 표기) · 필드 순서 · `HandleBack` 위치 · 주석 |
| 61 | `UI/Screens/GachaScreen.cs` | 신규 | 453 | ✅ 뽑기 · 배너 넘김마다 카드 마스터 325장을 훑고 정렬하던 대표 카드 모으기 → 배너 종류 · 내 팀이 바뀔 때만 (플레이: 배너 왕복 · 뽑기 뒤에도 같은 3장) · 컴포넌트 `?.` → null 검사 · 이전/다음 배너 · 실패 안내 중복 묶기 · 미리 읽기 코루틴 중첩 정리 · 점 줄 1080 → 설계 폭 · 주석 |
| 62 | `UI/Screens/LineUpScreen.cs` | 신규 | 647 | ✅ 칸 카드 25장이 한 번도 안 뒤집는 뒷면(장당 28개)까지 만들던 것 → 앞면만 (화면 Transform 약 1,539 → 839, 플레이 실측) · `Refresh` 마다 칸 동작 람다 약 60개를 새로 넘기던 것 → 칸을 만들 때 한 번 · 중복 타순 조회 2번 → 1번 · 칸 수를 `LineUpManager` 상수로 · 안 쓰는 상수 2개 · 자동 편성 분기 묶기 · 멤버 순서 · 주석. 플레이: 칸 누르기 → 선택 모달 · 타순 ◀▶ 중복 표시 · 길게 누르기 → 상세 · X · 자동 편성 정상 |
| 63 | `UI/Screens/EnhanceScreen.cs` | 신규 | 568 | ✅ 메달 글자 태그가 `CardView` 와 따로 정의돼 있던 것 → `EnhanceBadgeStyle.GetLevelText`(단계별 캐시) 하나로 · `CreatePreviewText` 를 훈련 화면과 함께 부모 `TargetWorkScreen` 으로 · 최대 단계 안내 중복 묶기 · 주석. 플레이: 같은 카드 재료로 +0 → +1 · 재료 소모 · 메달 갱신 |
| 64 | `UI/Screens/TrainScreen.cs` | 신규 | 390 | ✅ `CreatePreviewText` 부모로 · 스탯 값 `NumberTexts` · "최대 훈련" 글자 / 비용 칩 수 상수 재사용 · `CancelTween` 의 중복 null 검사 · 중첩 enum 위치 · 주석. 플레이: Lv.1 → 2 · 오른 스탯 +2 표시. 강화 · 훈련 · 라인업 프리팹 다시 구워 ID 제외 동일 |
| 65 | `UI/Screens/CombineScreen.cs` | 신규 | 578 | ✅ 재료가 바뀔 때마다 배선 자식을 `foreach`(박싱) + `GetComponent` 로 훑던 것 → 관 조각 배열 캐시 · 확률 배열 매번 할당 → 필드 · 등급 글자 · 색을 `CardStyle` 공용으로(`CardView` 와 중복) · 잠금/라인업 판정과 작아지며 사라지는 연출을 분해 화면과 함께 `CardWorkScreen.GetUnusableReason` · `UiEffects.ShrinkAndHide` 로 · 스프라이트 `?.` → null 검사 · 주석. 플레이: 3장 → 1장 · 확률 50/45/5% |
| 66 | `UI/Screens/DismantleScreen.cs` | 신규 | 365 | ✅ 공통 판정 · 연출 사용 · 컴포넌트 `?.` → null 검사 · 재화 아이콘 경로를 `CurrencyIcons`(신규)로 · 주석. 플레이: 1장 분해 포인트 +300 |
| 67 | `UI/Screens/GoldenGloveCraftScreen.cs` | 신규 | 545 | ✅ 재화 아이콘 · 팀 로고 경로를 공용으로 — 아이콘 경로가 재화 줄 · 훈련 · 분해 · 골글 · 강화 전용 카드 칸 6곳, 로고 앞부분이 5곳에 따로 있던 것 → `CurrencyIcons.GetPath` · `UiSprites.GetTeamLogo`(카드 그리드의 팀별 경로 캐시도 이리로) · 주석. 플레이: 비용 아이콘 · 로고 10개 정상 |
| 68 | `UI/Screens/PostSeasonScreen.cs` | 신규 | 253 | ✅ 우승 연출이 앱을 켠 뒤 첫 포스트시즌에만 터지던 문제(플래그가 다시 안 꺼짐) → 연출한 포스트시즌 객체를 기억해 새 시즌엔 다시 · 필드 순서 · 시리즈 줄 문자열 3조각 → 1개 · 주석. 7개 화면 다시 구워 ID 제외 동일 |
| 69 | `UI/Core/UiEase.cs` | 신규 | 52 | ✅ 변경 없음 |
| 70 | `UI/Core/UiTween.cs` | 신규 | 64 | ✅ 이징을 안 넘긴 트윈마다 기본 이징 대리자를 새로 만들던 것 → 정적 1개 · `IsDone` 위치 |
| 71 | `UI/Core/UiAnimator.cs` | 신규 | 79 | ✅ 끝난 트윈을 뒤에서부터 `RemoveAt`(같은 프레임에 여럿 끝나면 O(n²)) → 순서를 지키는 `RemoveAll` 1번(O(n), 조건 대리자 정적) · 메서드 안 주석 → 필드 주석 |
| 72 | `UI/Core/UiEffectKind.cs` | 신규 | 16 | ✅ 변경 없음 |
| 73 | `UI/Core/UiParticleSettings.cs` | 신규 | 88 | ✅ 터질 때마다 `"Fx/" + "star"` 를 이어 붙이던 것 → 상수 결합(컴파일 때 끝) |
| 74 | `UI/Core/UiEffects.cs` | 신규 | 241 | ✅ 호출 없는 `Spin` · `RotateZ` 제거 · 스피너 프레임 8장을 부를 때마다 경로를 만들어 찾던 것 → 경로별 1회 캐시 · `CountUp` 이 매 프레임 문자열을 만들던 것 → 숫자가 바뀐 프레임만 · `Flash` 수동 보간 → `Color.LerpUnclamped` · `ShrinkAndHide` 추가(#65) |
| 75 | `UI/Widgets/UiEffectLayer.cs` | 신규 | 278 | ✅ 조각 160개를 돌려 쓸 때 날아가던 조각의 앞 트윈을 안 끊어, 동시 160개를 넘으면 앞 트윈이 새로 날아가던 조각을 꺼 버리던 문제 → 조각별 트윈 배열로 끊고 시작 (플레이: 256개 분사 후 첫 수명이 지나도 160개 유지) · 넘친 목록 잘라내기 제거 · 안 쓰는 `Root` 제거 |
| 76 | `UI/Core/UiEventBinder.cs` | 신규 | 55 | ✅ 요약 정정 (Awake 마다 → 처음 켜질 때 한 번) |
| 77 | `UI/Core/UiWidgetBehaviour.cs` | 신규 | 85 | ✅ 화면 공통 부모와 같은 코드(루트 · 처음 켜질 때 묶기 · Bind 3종)가 두 벌이던 것 → `UiScreenBehaviour` 가 이것을 상속 · `SetVisible` virtual · 묶기 건너뛰기 `SkipEventBinding` |
| 78 | `UI/Core/UiScreenBehaviour.cs` | 신규 | 201 | ✅ 위 상속으로 중복 약 40줄 제거 · `SetVisible` override · 멤버 순서. 플레이: 타이틀 · 인벤토리 · 로비 버튼이 프리팹 경로로 묶여 화면 전환 정상 |
| 79 | `UI/Core/UiTabStyle.cs` | 신규 | 33 | ✅ 변경 없음 (탭 갱신 때만 불림) |
| 80 | `Player/GameFlowManager.cs` | 수정 +65 −3 | 211 | ✅ 바뀐 줄(자동 저장 시점 · 시그 뽑기권 · 테스트 재화) 문제 없음. ⚠️ 7단계 출시 빌드 전 씬 값 확인: 테스트 재화 일괄 999,999 · 튜토리얼 뽑기권 500 / 시그 200 |
| 81 | `Line Up/LineUpManager.cs` | 수정 +50 −31 | 479 | ✅ 중복 타순 검사 두 개 중 `HasDuplicateBattingOrder` 만 범위(1~9) 확인 없이 `1 << 타순` 을 써 범위 밖 값에서 둘이 다른 답을 낼 수 있던 것 → 같은 범위 기준 |
| 82 | `UI/Core/CardMaterials.cs` | 신규 | 129 | ✅ 변경 없음 (스타일별 1회 복제 · 공유) |
| 83 | `UI/Core/CardTextMaterials.cs` | 신규 | 79 | ✅ 변경 없음 |
| 84 | `UI/Core/EnhanceBadgeStyle.cs` | 신규 | 53 | ✅ 메달 글자 `GetLevelText` 추가(#63) · 자체 `Hex` 사본 제거 |
| 85 | `UI/Widgets/CardStyle.cs` | 신규 | 133 | ✅ `GetGradeLabel` 추가(#65) · `Hex` 가 `UiPalette` · `EnhanceBadgeStyle` · 여기 세 곳에 똑같이 있던 것 → `UiPalette.Hex` 하나를 공개해 공용 |
| 86 | `UI/Widgets/GachaRevealCard.cs` | 신규 | 758 | ✅ 새 결과를 깔 때 뒤집기 · 번짐 · 폭발 트윈만 끊고 공개 번쩍임 · 희귀 카드 튀어 오름은 안 붙잡아 두어, 공개 0.3초 안에 다음 결과가 깔리면 옛 연출이 새 카드의 번쩍임 색 · 눌림 크기를 덮던 것 → 다섯 트윈을 함께 끊는 `CancelRevealTweens` · 정적 머티리얼 필드 위치 · 주석 |
| 87 | `UI/Widgets/GachaRevealView.cs` | 신규 | 314 | ✅ 상수 · 프로퍼티 순서 · 주석 3개 |
| 88 | `Gacha/GachaHistoryEntry.cs` | 신규 | 23 | ✅ 프로퍼티 위치 |
| 89 | `Gacha/GachaHistory.cs` | 신규 | 45 | ✅ public `Restore` 에 null 이 오면 `AddRange` 가 예외 → 빈 기록으로 (세이브 경로는 이미 빈 목록을 넘김) |
| 90 | `UI/Widgets/GachaHistoryPanel.cs` | 신규 | 286 | ✅ 시간 `HH:mm` 의 `:` 가 기기 언어의 시간 구분자로 바뀔 수 있던 것 → 고정 문화권 · 등급 · 종류 글자를 `CardStyle.GetGradeLabel` · `GetTypeLabel`(신규, 조합 화면과 공용)로 · 주석 |
| 91 | `GoldenGlove/GoldenGloveCraftManager.cs` | 수정 +2 −1 · 미미 | 151 | ✅ 바뀐 줄(만든 골글 카드 자동 잠금) 문제 없음 |
| 92 | `UI/Core/UiPressFeedback.cs` | 신규 | 105 | ✅ 주석 3개 |
| 93 | `UI/Widgets/GachaLightParticles.cs` | 신규 | 193 | ✅ 주석 1개 |
| 94 | `Inventory/CardFilter.cs` | 수정 +49 −24 | 79 | ✅ 공개 조건 집합 4개 중 첫 번째에만 붙어 있던 요약 → 네 집합 모두 설명 |
| 95 | `UI/Widgets/CardFilterButtonView.cs` | 신규 | 134 | ✅ 배지 숫자 `NumberTexts` · 그림 경로 상수 · 주석 |
| 96 | `UI/Widgets/CardFilterPanel.cs` | 신규 | 256 | ✅ 10개 구단 이름이 `GameFlowManager` · `UiPalette`(팀 색 순서) · 골글 제작 · 여기 네 곳에 따로 있던 것 → `League/LeagueTeams`(신규) 하나로 · 중첩 클래스 · public `Close` 위치 · 주석. 플레이: 팀 선택 10팀 · 필터 팀 칸 · 로고 10개 · 팀 색 정상, 골글 · 팀 선택 프리팹 다시 구워 ID 제외 동일 |
| 97 | `Enhance/EnhanceManager.cs` | 수정 +100 −54 | 263 | ✅ 바뀐 줄(여러 재료 · 묶음 한 번에, 소모 전 전체 검사) 문제 없음 |
| 98 | `UI/Widgets/EnhanceCardTileView.cs` | 신규 | 206 | ✅ 전용 카드 종류마다 등급 글자 · 희귀도 색을 따로 매기던 것 → 종류 · 등급만 매기고 `CardStyle.GetRarityLabel`(신규, 뽑기 기록과 공용) · `GetRarityColor` · 아이콘 경로 `CurrencyIcons`(#67) · 주석 |
| 99 | `UI/Screens/CardWorkScreen.cs` | 신규 | 439 | ✅ 공통 판정 `GetUnusableReason` 추가(#65) · 작업 칸 규격 상수 묶음 사이에 끼었던 사유 상수 위치 · 주석 6개 |
| 100 | `Combine/CombineManager.cs` | 수정 +42 −1 | 220 | ✅ 새 확률 계산 맞음 · `IReadOnlyList` 열거자 박싱 → 인덱스 |
| 101 | `UI/Screens/TargetWorkScreen.cs` | 신규 | 246 | ✅ 주석 8개 |
| 102 | `Dismantle/DismantleManager.cs` | 수정 +6 −0 · 미미 | 174 | ✅ 바뀐 줄(미리보기 프로퍼티 2개) 문제 없음 |
| 103 | `UI/Core/ScreenBlur.cs` | 신규 | 67 | ✅ 변경 없음 |
| 104 | `UI/Widgets/RewardLine.cs` | 신규 | 14 | ✅ 변경 없음 |
| 105 | `UI/Widgets/RewardPopupView.cs` | 신규 | 232 | ✅ 닫히는 페이드 트윈을 안 붙잡아 두어, 닫히는 도중 다시 열면 끝난 페이드가 새로 연 창을 닫던 문제 · 닫기 두 번이면 페이드가 겹치던 문제 → 트윈을 들고 있다 끊기 (플레이 확인) · 줄 폭 재기 한 줄 3번 → 1번 · 열거자 박싱 |
| 106 | `UI/Widgets/TeamSelectButtonView.cs` | 신규 | 136 | ✅ 엠블럼 경로 앞부분이 여기 · `BroadcastPanel` · `TeamEmblemTokenView` 세 곳에 있던 것 → `UiSprites.GetTeamEmblem`(팀별 경로 캐시) · 칸 모양 틀을 `UiBuilder.CreateShapeMask` 로 (#111 과 같은 코드) |
| 107 | `UI/Widgets/TitleKeyArtView.cs` | 신규 | 425 | ✅ 붓질 지우기 트윈이 매 프레임 `"_Progress"` 문자열 이름으로 머티리얼을 읽고 쓰던 것 → 공용 `WipeReveal`(신규, 속성 번호 · 드러내기 트윈)로 · `_Falloff` 도 번호 · 주석 10개. 플레이: 등장 연출 끝까지 붓질 진행 1.00 |
| 108 | `UI/Core/UiFlipbook.cs` | 신규 | 38 | ✅ 변경 없음 |
| 109 | `UI/Widgets/TitleEmblemView.cs` | 신규 | 437 | ✅ 같은 `WipeTween` 이 키 아트와 따로 있던 것 → `WipeReveal` 공용(이징만 넘김) · 속성 번호 · 주석 8개 |
| 110 | `UI/Widgets/AppBackdrop.cs` | 신규 | 75 | ✅ 변경 없음 |
| 111 | `UI/Widgets/LobbyMenuTileView.cs` | 신규 | 113 | ✅ 팀 선택 칸과 글자 하나 다르지 않던 모양 틀 → `UiBuilder.CreateShapeMask` · 프로퍼티 위치 |
| 112 | `UI/Widgets/TeamEmblemTokenView.cs` | 신규 | 217 | ✅ 엠블럼 공용 경로 · 생명주기 주석. ⚠️ 7단계 측정 항목: 로비에서 1024² 렌더 텍스처를 매 프레임 다시 그림 (해상도 · 빈도 줄일 여지, 측정 전엔 손대지 않음) |
| 113 | `UI/Core/AlphaContour.cs` | 신규 | 193 | ✅ 주석 2개 |
| 114 | `UI/Widgets/EmblemTokenMesh.cs` | 신규 | 237 | ✅ 주석 2개 |
| 115 | `Simulation/SimulationBatterLog.cs` | 수정 +2 −2 · 미미 | 58 | ✅ 바뀐 줄(캐시된 `DisplayName` 사용) 문제 없음 |
| 116 | `Simulation/SimulationStealLog.cs` | 수정 +2 −2 · 미미 | 38 | ✅ 위와 같음 |
| 117 | `ProbabilityModels/StealCalculator.cs` | 수정 +2 −2 · 미미 | 80 | ✅ 위와 같음 |
| 118 | `Simulation/GameSimulator.cs` | 수정 +3 −3 · 미미 | 259 | ✅ 위와 같음 |
| 119 | `UI/Core/BroadcastPanel.cs` | 신규 | 136 | ✅ 엠블럼 공용 경로(#106) |
| 120 | `UI/Widgets/MatchLineupColumnView.cs` | 신규 | 102 | ✅ 변경 없음 |
| 121 | `UI/Widgets/MatchLineupRowView.cs` | 신규 | 140 | ✅ 숫자 `NumberTexts` · 주석 |
| 122 | `UI/Widgets/ModeSwitchView.cs` | 신규 | 149 | ✅ using · 주석 2개 |
| 123 | `UI/Widgets/PlayerFaceView.cs` | 신규 | 82 | ✅ 변경 없음 |
| 124 | `UI/Widgets/StandingsRowView.cs` | 신규 | 125 | ✅ 게임차 `ToString("0.0")` 가 기기 언어에 따라 `1,5` 가 될 수 있던 것 → 고정 문화권 (승률은 #44) · 정수 칸 `NumberTexts` · 주석 |
| 125 | `UI/Widgets/StandingsTableView.cs` | 신규 | 66 | ✅ 변경 없음 |
| 126 | `UI/Widgets/SubstitutionPreviewView.cs` | 신규 | 133 | ✅ 변경 없음 |
| 127 | `Core/AppFrameRate.cs` | 신규 | 17 | ✅ 변경 없음 |
| 128 | `Core/SingletonBehaviour.cs` | 수정 +0 −2 · 미미 | 28 | ✅ 바뀐 줄(메서드 안 주석 제거)만 |
| 129 | `ProbabilityModels/BaseRunningCalculator.cs` | 수정 +0 −1 · 미미 | 240 | ✅ 위와 같음 |
| 130 | `Cards/CardDataManager.cs` | 수정 +0 −2 · 미미 | 106 | ✅ 위와 같음 |
| 131 | `League/LeagueSaveService.cs` | 수정 +0 −1 · 미미 | 196 | ✅ 위와 같음 |
| 132 | `Save/LocalFileStorage.cs` | 수정 +0 −1 · 미미 | 145 | ✅ 바뀐 줄(주석 제거)만. 작업 트리의 빈 줄 공백 변경은 원래부터 있던 것이라 손대지 않음 |
| 133 | `UI/Widgets/ConfirmPopupView.cs` | 신규 | 204 | ✅ 변경 없음 (페이드 트윈 끊기가 이미 맞음 — #105 가 이 방식을 따름) |
| 134 | `UI/Widgets/GachaBannerView.cs` | 신규 | 303 | ✅ 변경 없음 |
| 135 | `UI/Widgets/GachaRevealStage.cs` | 신규 | 232 | ✅ 로비 요소를 덮을 때 `foreach (Transform …)` 박싱 → 인덱스 · 주석 2개. 로비 · 리그 · 경기 전 · 경기 후 · 타이틀 프리팹 다시 구워 ID 제외 동일 |

**에디터 도구 (빌드에 안 들어감 — 성능 영향 없음, 마지막에 선택)**

| # | 파일 | 구분 | 줄 | 상태 |
|---|---|---|---|---|
| 136 | `Editor/StatBaselineValidator.cs` | 수정 +4 −4 · 미미 | 381 | ✅ 바뀐 줄(스냅샷 생성자 인자) 문제 없음 |
| 137 | `Editor/UiFontAssetBuilder.cs` | 신규 | 230 | ✅ 변경 없음 |
| 138 | `Editor/UiPrefabBaker.cs` | 신규 | 212 | ✅ 굽기 캔버스를 손으로 다시 짜던 것 → 런타임과 같은 `GameUiBootstrap.CreateCanvas` · 화면 이름 등록 순서 `ScreenNames` 공개 (씬 배치 도구와 공용) · 안 쓰는 using. 다시 구운 로비 ID 제외 동일 |
| 139 | `Editor/UiSceneBuilder.cs` | 신규 | 148 | ✅ 화면 이름 19개를 굽기 도구와 따로 들던 것 → `UiPrefabBaker.ScreenNames` · BOM 없던 파일에 BOM · 주석 3개 |
| 140 | `Editor/PlayerPhotoImporter.cs` | 신규 | 42 | ✅ 변경 없음 |
| 141 | `Editor/CardArtImporter.cs` | 신규 | 53 | ✅ 주석 1개 |
| 142 | `Editor/UiArtImporter.cs` | 신규 | 59 | ✅ 변경 없음 |
| 143 | `Editor/MobileTextureFormatImporter.cs` | 신규 | 72 | ✅ BOM 없던 파일에 BOM (임포터는 코드 변경만으로 다시 가져오지 않는다 — `GetVersion` 기준) |
| 144 | `Editor/AiRosterSeedImporter.cs` | 수정 +0 −11 | 465 | ✅ 바뀐 줄(메서드 안 주석 제거)만 |
| 145 | `Editor/AiRosterValidator.cs` | 수정 +0 −9 | 284 | ✅ 위와 같음 |
| 146 | `Editor/CardIdDrawer.cs` | 수정 +0 −9 | 143 | ✅ 위와 같음 |
| 147 | `Editor/CardSearchDropdown.cs` | 수정 +0 −5 · 미미 | 66 | ✅ 위와 같음 |

### 1-2. 최적화 전 기준선 (세션 70, 11-18)

**조건**: 개발 빌드(`Builds/Android/BaseBallManager_dev.apk`, IL2CPP · Vulkan) · Galaxy S21+(SM-G996N) · PC Profiler 를 USB(`adb forward tcp:34999 localabstract:Unity-com.DefaultCompany.BaseBallManager` → `<Enter IP>` `127.0.0.1:34999`)로 연결. 캡처 사진 5장은 `ProfilerCaptures/baseline_2026-11-18/`(git 제외, 로컬 전용).
폰 화면에서는 URP 렌더링 디버거(세 손가락 두 번 탭 → Display Stats)로 FPS · CPU · GPU · 병목 비율을 본다. 메모리는 PC Profiler 에서만 보인다.

| 항목 | 실측 | 해석 |
|---|---|---|
| 가만히 있을 때 | 프레임 15.5~17.8ms 중 대기(`WaitForTargetFPS` · `Gfx.WaitForPresentOnGfxThread`) 9.4~11.8ms → **실제 일 약 4.5~6ms** · GC 할당 0B | 60프레임 유지, 여유 약 10ms. 평상시 FPS 는 문제 아님 |
| 뽑기 누른 순간 | CPU 66ms 초과 1프레임 + 같은 프레임에 메모리 계단 상승 · GC 할당 스파이크 | 연출 에셋 불러오기 · 생성이 한 프레임에 몰림 (원인 함수는 그 프레임 Hierarchy 로 확정 필요) |
| 뽑기 이후 | Highlights GPU 줄 노란 표시가 거의 매 프레임 (다른 화면엔 없음) | GPU 시간이 16.6ms 초과. 화면을 덮는 반투명 층 겹침(오버드로) 추정 — Frame Debugger · 렌더링 디버거 GPU Frame 으로 확인 |
| 화면 첫 진입 | 인벤토리 · 강화 · 훈련 · 돌파 처음 들어갈 때 CPU 피크 (작성자 관찰) | 추정: 카드 아트 · 썸네일 동기 로드(`Resources.Load`) + 칸 생성 + 새 글자 아틀라스 굽기. 피크 프레임 Hierarchy 로 확정 필요 |
| 리그 진행 | 평상시 실제 일 약 4.9ms · CPU 빨간 표시(16.6ms 초과) 주기적으로 약 10곳 · 정점 · 삼각형 수가 계단식으로 계속 증가 | 경기 중 주기적 끊김 원인 미확정. 중계 줄이 쌓이며 그리는 양이 느는 것으로 보임 — 상한 확인 필요 |
| 렌더링 | 가벼운 화면 배치 17 · SetPass 9 / 사진 3 시점 배치 58 · SetPass 51 / 리그 배치 44 · SetPass 31 | SetPass 가 배치 수에 가깝다 = 재질(셰이더)이 자주 바뀌어 묶이지 못함. UI 배칭 단계에서 다룬다 |
| 메모리 (사진 3) | 총 1.33GB = 추적 1.06GB(사용) + 추적 밖 156MB. 텍스처 218장 303MB · 관리 힙 29.8MB · **Other 0.66GB** · 프로파일러 38MB · GameObject 6,184 | 관리 힙은 작다(GC 문제 없음). Other 의 대부분은 **폰트 엔진**으로 판명 (1-2-1) |
| 메모리 (리그) | 1.05~1.06GB → 리그 진입 후 1.37GB. 그중 텍스처 증가는 약 25MB | 약 300MB 가 텍스처 밖에서 늘었다 → 폰트 엔진 증가로 판명 (1-2-1) |

#### 1-2-1. 전체 실측 (세션 70, 폰을 adb 로 직접 조작 · 앱 새로 시작 → 로비 → 인벤토리 · 강화 · 훈련 → 뽑기 10회 → 로비 → 리그 경기)

방법: 프로파일러 프레임 데이터를 에디터 코드로 읽음(`ProfilerDriver.GetRawFrameDataView` — 카운터 `CPU Main Thread Frame Time` · `GPU Frame Time` · 배치 · 메모리, 튄 프레임은 마커별 자기 시간). 메모리는 Memory Profiler 1.2.0 으로 폰에서 스냅샷 3장(`ProfilerCaptures/mem1~3*.snap`, git 제외). 폰 세이브는 백업 → 측정 → 복원(md5 일치 확인).

| 화면 | CPU 메인(평균) | GPU(평균 · 16.7ms 초과 비율) | 배치 / SetPass | 비고 |
|---|---|---|---|---|
| 로비 | 6.6ms | 8.0~8.4ms · 0% | 47~58 / 30 | 여유 있음 |
| 인벤토리 | 7.5ms | 11.5ms · **21%** (p95 17.4) | **215 / 123** | 카드 칸마다 재질이 달라 묶이지 않음 → GPU 부담 |
| 강화 | — | — | 177 / — | 인벤토리와 같은 카드 목록 |
| 뽑기 배너 | 6.7ms | 12.2ms · 2% | 67 / 34 | |
| 뽑기 공개(10장 뒤집기) | 7.8ms | 12.3ms · **23%** (최대 22.6) | 최대 181 / 97 | **GPU 병목** — 이 구간 30ms대 프레임은 CPU 일이 거의 없음 |
| 리그 경기 관전 | 7.3ms | 8.0ms · 0% | 44 / 31 | 15초에 GC 615KB · 삼각형 1711→1787 증가 |

**순간 멈춤 (원인 마커 = 그 프레임의 자기 시간 상위)**

| 순간 | 프레임 | 원인 |
|---|---|---|
| 훈련 화면 진입 | **372ms** | `File.Read` 84ms(썸네일 · 카드 그림 동기 로드) · `GameObject.AddComponent` 46ms(카드 칸을 코드로 조립) · 클릭 처리 C# 39ms · `TransformChangeSystem` 38ms · `Image.OnEnable` 20ms · TMP `Awake` 13ms · **`GC.Collect` 10.5ms** · 그 프레임 GC 할당 2.3MB |
| 로비 복귀 | 29~71ms | `AppFlowController.Update` 안 C# 53ms(자기 시간 — 사진 일괄 해제 `UnloadAll` · 자동 저장 추정) · GC 183KB · 텍스처 285→255MB |
| 뽑기 화면 진입 | 58ms | `File.Read` 22ms(배너 그림 로드) |
| 경기 중 | 52ms | `File.Read` 22ms(경기 중 그림 첫 로드) · 새 한글 글자 래스터화(`TMP.TryAddCharacter` · `GlyphRasterizer`) |
| 뽑기 누른 순간 | (작성자 캡처 66ms+) | 이번 측정은 기록 버퍼(33초) 밖이라 놓침 |

**메모리 — 'Other 0.66GB' 의 정체: 폰트 엔진**

| 스냅샷 | 폰트 엔진 (Layout Tables + Substitution) | 텍스처(Texture2D) | RenderTexture | 관리 힙 | GameObject |
|---|---|---|---|---|---|
| ① 앱 시작 직후 로비 | **518MB** (488 + 30) | 177장 약 210MB | 약 42MB | 24.6MB | 4,722 |
| ② 화면 순회 후 로비 | **575MB** (542 + 33) | — | — | 43.8MB | 7,733 |
| ③ 리그 경기 중 | **805MB** (759 + 46) | 216장 약 275MB | 약 36MB | 43.8MB | 8,078 |

- 🔴 **폰트 엔진이 최대 메모리 소비원**이고 새 글자가 화면에 나올수록 계속 커진다(리그 +230MB). 두 TMP 폰트 에셋 모두 `m_GetFontFeatures: 1`(OpenType 커닝 · 대체 표를 실행 중에 읽음). 원본 폰트의 GPOS 표는 Pretendard 112KB / 이사만루 2KB → **Pretendard 의 클래스 커닝을 글자 쌍으로 펼쳐 저장하는 것으로 추정**. 확인 방법: `UiKoreanFont` 의 Get Font Features 를 끄고 같은 순서로 재측정
- 🔴 카드 그림 1398×1957 무압축(RGBA32 + 밉맵) **장당 15.7MB 실측**, 앱 시작 직후 로비에서 이미 8장(약 126MB) · 리그에선 9장. 한 번 올라오면 내려가지 않음(`UiSprites` 캐시)
- 🟠 URP 가 화면 크기(1080×2400) HDR 중간 버퍼 2장(`B10G11R11`) + 깊이 버퍼 + 2D 라이트 텍스처(540×1200)를 매 프레임 쓰고 마지막에 화면으로 복사(`BlitFinalToBackBuffer`) — UI 전용 게임엔 불필요할 가능성. 메모리 약 36~42MB + GPU 대역폭. 로비 GPU 8ms 의 일부로 추정
- 🟡 GameObject 가 화면을 돌 때마다 늘고(4.7k → 8.1k) 줄지 않음 — 카드 칸 · 중계 줄을 한 번 만들면 들고 있는 구조
- 개발 빌드 측정 비용: 프로파일러 32~36MB · `Profiler.FlushMemoryCounters` 프레임당 1~2ms (출시 빌드엔 없음)


---

## 2. 다음 할 일

### 2-0-V14. 📖 도감 · 정렬 (12-30, 브랜치 `feature/card-collection`) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| 요청 | 처리 |
|---|---|
| 로비에 도감 버튼 | 업적 줄을 둘로 나눠 `도감` · `업적`. 새 화면 `CardCollectionScreen` — 전체 2,071장, 위에 `획득 N / M` 과 퍼센트 · 막대(필터를 걸면 그 조건 안에서 센다), 정렬 · 필터, 카드를 누르면 상세 |
| 획득은 컬러 · 미획득은 흑백 | 카드 전체(배경 · 사진 · 로고 · 별 · 글자)를 흑백으로. 광택 · 테두리 빛도 끈다. 상세 앞면 · 뒷면도 흑백 |
| 모든 인벤토리에 정렬 | 인벤토리 · 강화 · 훈련 · 조합 · 분해 · 라인업 카드 선택 · 골든글러브 목록 · 도감. 기준 버튼(누르면 목록) + 방향 화살표. 필터 버튼과 묶어 `CardListToolbarView` 하나로 쓴다 |

- 정렬 기준: 획득 · OVR · 등급 · 강화 · 훈련 · 연도 · 팀 · 이름. 화면마다 쓰는 기준은 `CardSortKeys` (첫 번째가 기본). 라인업과 골든글러브 목록은 OVR, 나머지는 획득순이 기본. 값이 같으면 OVR → 이름 → 연도
- 화면을 떠나면 정렬도 기본으로 돌아간다. 강화 재료 목록은 같은 카드만 나와 정렬 · 필터를 숨긴다
- 📝 한 번 얻은 카드는 분해하거나 재료로 써도 도감에 남는다. `CardCollectionManager` 가 얻은 순서대로 카드 번호만 저장한다(`CollectedCardIds`). 예전 저장에는 없으니 지금 가진 카드를 합쳐서 시작한다
- 📝 등록하는 곳은 `InventoryManager.AddCard` 하나 — 뽑기 · 조합 · 제작 · 시작 지급이 모두 여기를 지난다
- 📝 흑백은 카드를 따로 그리지 않고 머티리얼만 바꾼다 (`CardGray.shader`, 사진은 `CardPhoto.shader` 의 `_Grayscale`). 골든글러브는 색을 빼면 배경이 어두워져 OVR 글자를 흰색으로 새긴다 (`CardStyle.IsLightGrayBase`)
- 📝 **사진 메모리** — 목록용 사진 한 장이 0.65MB 라, 도감을 끝까지 내리면 956장 약 620MB 가 쌓인다. 도감에서만 160장까지 들고 있다가 넘으면 오래 안 본 것부터 120장까지 내린다 (`PlayerPhotoProvider`, LRU). 화면에 보이는 28 ~ 32장은 방금 쓴 것이라 내려가지 않는다. 실측: 2,071장을 끝까지 내렸다 올라와도 최대 158장 · 103MB, 깨진 사진 0
- 실측(에디터): 2,071장 정렬 1ms 안쪽
- 긴 목록에서 스크롤 막대가 너무 짧아지지 않게 최소 길이를 두었다
- 씬 `GameCanvas` 에 빠져 있던 `LeagueSelectScreen` 도 함께 놓았다 (전에는 실행 중에 만들어졌다)
- 확인(에디터, 9:19 와 1080×1920): 화면 8곳의 정렬 · 방향 · 뒤로가기 · 나가면 초기화, 라인업 자리 25곳의 후보 수, 도감 필터와 획득 수, 상세 앞뒤, 카드를 없앤 뒤 도감 유지, 저장 → 불러오기, 도감 기록이 없는 저장 불러오기, 콘솔 오류 0

### 2-0-V13. ⚾ 리그 (12-29, 브랜치 `feature/league`, PR #36 · `6a7e936` 머지 12-29) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| 화면 | 처리 |
|---|---|
| 난이도 선택 (새 화면) | `LeagueSelectScreen` — 리그 7줄(엠블럼 · 색 · 1 2 3 단계). 깨지 못한 단계는 자물쇠. 처음엔 열린 것 중 가장 높은 단계가 골라져 있다. 엠블럼 7장은 `render_league_emblems.py` 로 직접 렌더링 |
| 리그 | `다음 경기` · `HOME` / `AWAY` 크게, 상대 로고 · 순위표 로고 크게, 1 ~ 5위 숫자 금색, 제목 옆에 리그 엠블럼, `경기 시작` 볼드 |
| 경기 전 | 타순표 한 장으로(`MatchLineupTableView`) — 타순 숫자가 가운데, 원정 쪽은 거울처럼. 타순 제목 제거, 선수 · 선발을 누르면 카드 상세, `로비로` 추가 |
| 중계 | 스코어보드 낮게, 회 표시는 박스 없이 이사만루. 투수 · 타자는 실제 카드로 크게, OVR 은 작게. 아웃 카운트를 루 위로, 루는 공격 팀 색, 체력 바는 둥글게, 공격 줄에 팀 색 그라데이션 |
| 경기 후 | 위쪽을 중계와 같은 스코어보드로(`FinalScoreboardView`), 구단 경험치는 그 아래 한 줄. 표는 줄 수만큼만, 줄무늬를 숫자까지, 숫자 크게, 이닝 열 넓게. 탭 크게, AWAY · HOME 에 팀 로고와 색. `한번 더 하기` 는 남은 경기가 없으면 사라진다 |
| 교체 | 실제 카드로 크게. 투수는 2열(선발 + 중계 5), 마무리는 한 줄 전체. 마무리로 바꾸기 전 확인 창. 실제로 바뀌면 예약 문구 아래에 `교체가 완료되었습니다` |
| MVP | 카드 아래 이름 · 연도 · 팀 문구 제거 |

- 📝 리그 입장이 여는 화면: 치르는 중이거나 **시즌 보상을 안 받은** 리그가 있으면 그 리그 → 진행 중인 포스트시즌 → 난이도 선택. 전에는 보상을 받지 않고 나갔다 오면 새 리그가 시작돼 보상과 포스트시즌이 사라졌다
- 📝 마무리가 오르면 더 바꿀 수 없는 것을 문구만이 아니라 규칙으로 막는다 (`GameSimulator.ApplyPitcherSubstitution`). 자동 교체는 원래부터 마무리를 내리지 않는다
- 📝 교체 화면의 투수 목록에는 등판 중인 선발도 넣었다. 중계가 5명이라 2열이면 한 칸이 비기 때문
- 버그 수정: 도루 실패로 공격이 끝나면 예약한 교체가 공수 교대 뒤로 밀려 반대쪽에 적용되던 것
- 투수 · 타자 카드는 `CardView` 를 줄여 쓴다. 따로 그리던 간단한 카드 모양은 중계 · 교체 화면에서 없앴다
- 순위표 · 스코어보드의 팀 로고는 실행 중에 불러온다 (프리팹에 넣지 않는다)
- 확인(에디터, 9:19 와 1080×1920): 잠긴 단계 · 단계 고르기 · 카드 상세 · 로비로, 투수 · 타자 교체와 두 문구, 마무리 확인 창 취소 · 확인 · 이후 잠금, 이긴 경기 · 진 경기 · 시즌 마지막 경기, 보상 받기 전 나갔다 오기, 포스트시즌 중 나갔다 오기 · 저장 → 불러오기, 콘솔 오류 0

### 2-0-V12. 🏅 업적 2차 (12-29, 브랜치 `feature/achievement`, PR #35 · `bf7848f` 머지 12-29) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| # | 요청 | 처리 |
|---|---|---|
| 1 | 숫자만 다른 깬 업적이 하나하나 쌓임 | 깬 단계는 업적마다 마지막 것 한 줄만 (`AchievementListView`). 줄 수가 업적 수의 두 배를 넘지 않는다 |
| 2 | 업적을 다양하게 | 7종 69단계 → 20종 151단계. 표는 기획서 9.4 |

- 이미 쌓던 기록으로 만든 것 6종 — 정규시즌 1위 · 한국시리즈 우승 · 훈련돌파 · 조합 · 분해 · 골든글러브 제작. 지금까지 한 만큼 바로 인정된다
- 새 기록 8개 (`PlayRecordType` 14 ~ 21) 로 만든 것 7종 — 카드 N강 · 훈련 N레벨 카드 · 팀 OVR · 시그니쳐 카드 N장 · 무실점 승리 · 한 경기 N점 · N연승
- 📝 카드 N강 · 훈련 레벨 · 팀 OVR 은 횟수가 아니라 **최고 기록**이다. 올리는 곳은 `GrowthRecorder` 하나 — 강화 · 훈련 · 라인업 교체 · 자동 편성 뒤와 불러올 때 부른다. 카드를 재료로 쓰거나 라인업을 낮춰도 내려가지 않는다
- 📝 팀 OVR 은 라인업 화면에 보이는 소수 첫째 자리까지 맞춘 뒤 버린다. 빈칸이 있으면 세지 않는다 (좋은 카드 몇 장만 놓인 평균이 기록되지 않게)
- 📝 연승은 지금 이어지는 연승(`CurrentWinStreak`)도 저장해야 앱을 껐다 켜도 이어진다. 연속 경기 결과의 `최다 연승` 과 같이 비겨도 끊긴다. 정규시즌 · 포스트시즌을 이어서 센다
- 업적 아이콘 9개 추가 (`render_lobby_icons.py`, 원본 `icons_src/authored`). 승리는 트로피 → 체크 방패로 바꿔 골든글러브 제작과 겹치지 않는다. 다섯 자리 보상이 칸을 넘어 보상 칸을 150 → 184 로
- 목표를 정한 근거: 새 게임의 팀 OVR 58 ~ 61, 새 게임 팀의 한 경기 득점 가운데 값 3 · 상위 10% 7 · 최고 14 (880경기). 보상 수량은 임의 값
- 확인(에디터): 경기 69 · 뽑기 90 · 조합 · 분해 · 제작 · 강화 · 훈련 · 돌파 · 라인업 교체 · 자동 편성을 실제 매니저로 돌려 기록 129건 일치, 저장 → 불러오기 뒤 그대로, 예전 저장에서 강화 10 · 훈련 100 · 팀 OVR 66 인정, 하나씩 · 모두 받기, 151단계 글자가 모두 칸 안, 콘솔 오류 0

### 2-0-V11. 🧤 골든글러브 제작 (12-29, 브랜치 `feature/golden-glove-craft`, PR #34 · `103a880` 머지 12-29) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| # | 요청 | 처리 |
|---|---|---|
| 1 | '랜덤' → '무작위' | 제작 방식 탭 · 기획서 4장 |
| 2 | "팀을 정하려면 ~" 문구 삭제 | |
| 3 | "전체 골든글러브 카드 중 ~" 크게 | 34 → 44, 밝은 글자 |
| 4 | 미리보기 카드의 로고 자리 | 무작위 · 팀을 고르기 전에는 물음표(`Card/icon_team_unknown`), 팀을 누를 때마다 그 팀 로고 (`CardView.SetSilhouette(종류, 팀)`). 보통 카드 로고의 1.3배로, 모서리 여백은 그대로 두고 안쪽으로 커진다. 바뀔 때 로고가 톡 튀어나오며 같은 모양이 한 겹 퍼지고 카드에 옅은 광택이 지나간다 (0.45초). 방식이나 팀을 바꾸면 방금 만든 카드를 치우고 미리보기로 돌아온다 |
| 5 | 카드 목록 버튼 · 필터 | 제작 화면 오른쪽 위 `카드 목록` → 가운데 뜨는 창 `GoldenGloveListPopupView` (폭 960, 카드 세 줄 반). 제작으로 나올 수 있는 395장을 OVR 높은 순으로. 필터는 포지션 9칸 · 팀 10칸. 카드를 누르면 상세 보기(자물쇠 없음) |

- 목록은 처음에 전체 화면으로 만들었다가 너무 커서 다른 창들과 같은 흐린 배경 팝업(`BlurPopupView`)으로 바꿨다. 닫으면 고르던 팀이 그대로 남고, 필터 · 스크롤은 닫을 때 비운다
- 골든글러브 카드 바탕이 밝아 바탕 그림에만 0.87 을 곱해 살짝 어둡게 (`CardStyle.BaseTint`). 사진 · 월계수 · 이름 띠 · 글자는 그대로
- 목록 카드는 **제작 후보와 같은 조건**(`GoldenGloveCraftManager.CollectCards`)으로 모아, 목록에 있는데 안 나오거나 그 반대가 생기지 않는다
- 카드 목록 칸(`CardGridView`)은 보유 카드 번호로만 깔 수 있었다. `SetMasterCards` 로 보유하지 않은 카드도 깔고, 누르면 `cardId` 를 넘긴다
- 필터 창(`CardFilterPanel`)에 넣을 항목을 화면이 정한다 (`CardFilterSections`). 골든글러브는 모두 5성이라 등급 · 종류 대신 포지션 · 팀. 투수는 선발 · 마무리를 나누지 않는다
- 필터에서 고른 글자 칸이 밝은 바탕에 밝은 글자라 안 읽히던 것을 진한 글자로 (인벤토리 등 모든 필터 창 공통)
- 확인: 전체 395장 · 포지션 9개 합 395 · 팀 10개 합 395 · 여러 개 고르기(투수 + 좌익수, 기아 + 두산 = 32장) 일치, 제작 · 결과 뒤 팀 바꾸기 · 상세 앞뒤 · 뒤로가기 순서(상세 → 필터 창 → 목록 → 로비) 스크린샷, 콘솔 오류 0

### 2-0-V10. 🧩 조합 · 분해 (12-29, 브랜치 `feature/combine-dismantle`, PR #33 · `84600d9` 머지 12-29) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

작성자 요청 10건 (조합 7 · 분해 3).

| # | 요청 | 처리 |
|---|---|---|
| 조합 1 | 카드 등록할 때 간단한 연출 | 재료 칸 안에서 하얀 카드 모양이 솟고 빛이 걷히며 카드가 드러난다(0.36초). 둘레로 테두리가 한 겹 퍼지고, 이어서 배선이 결과 칸까지 흰 선으로 차오른다. 처음엔 목록에서 날아오게 했다가 작성자 요청으로 제자리에서 생기게 바꿨다. 3장이 다 차면 `?` 칸이 한 번 반응 |
| 조합 2 · 3 | `0 / 3` 제거, 그 자리에 "조합할 카드를 선택하세요" | 왼쪽 안내는 재료를 다 채우면 사라진다 |
| 조합 4 | 강화 · 훈련한 카드가 섞이면 확인 창 | 강화 화면과 같은 창. 판정 · 문구를 `CardWorkScreen.ConfirmGrownMaterials` 로 옮겨 강화 · 조합이 함께 쓴다 |
| 조합 5 | "3장을 모두 넣으면 확률이 보입니다" 제거 | 노말은 3장을 채우면 오른쪽에 확률 막대만 |
| 조합 6 | 완료 문구 | `이름 '연도 카드를 획득했습니다` |
| 조합 7 | 완료 연출 추가 · 이펙트 교체 | `CombineRevealView` — 재료 3장이 떠올라 뒷면으로 뒤집히고 → 가운데로 겹쳐 한 장이 된 뒤 → 결과 카드로 뒤집힌다. 등급색 띠가 카드 뒤를 쓸고 별이 하나씩 찍힌다. 승급으로 오른 별은 한 박자 늦게 크게 찍힌다. 끝나면 결과 칸으로 들어간다 (약 3초, 화면을 누르면 4배속) |
| 분해 1 | "훈련 카드는 장마다 N% …" 제거 | |
| 분해 2 | 위 칸 살짝 아래로 · 담은 카드 줄 크게 | 24 내리고 줄 높이 236 → 280, 카드 폭 136 → 168 |
| 분해 3 | 완료 창 글씨가 잘 안 보임 | `RewardPopupView` — 창 900 → 980, 제목 · 수량 34 → 48 굵게, 닫기 안내 22 → 30 굵게 · 더 진한 색. 업적 보상 창도 같은 창이라 함께 커진다 |

- **빛 이펙트를 쓰지 않는다**: 가산 합성 플립북 · 흐르는 빛 대신 카드의 움직임과 단색 면 · 선만으로 만든다. 새 그림 없이 메시 두 개 — `CardOutlineGraphic`(카드 모양 테두리, 크기를 키워도 선이 또렷하다) · `SlantedBandGraphic`(비스듬한 띠)
- 지운 것: `UiEffectKind.Combine*` 3종, `fx_combine_absorb` · `fx_combine_forge` · `flow_stream` 그림, `render_combine_fx.py` · `render_combine_art.py`. 뽑기 이펙트가 빌려 쓰던 붓 함수는 `Design/ui_assets/fx_shapes.py` 로 옮겼다
- `CombineScreen` 의 매 프레임 `Update`(빛 물줄기 밀기)가 없어졌다. 등록 연출 때만 트윈이 돈다
- 확인 창은 `CardWorkScreen.AskConfirm` 하나로 — 뒤로가기로 먼저 닫기 · 화면을 떠나면 닫기를 화면마다 되풀이하지 않는다
- 무대는 화면 맨 위에 깔리고 누름을 받는다. 카드(`CardView`)에 버튼이 있어 카드 위를 누르면 빨리 넘기기가 안 되던 것을 `CanvasGroup.blocksRaycasts = false` 로 막았다
- 확인: 재료 등록 · 노말 3성 / 승급 / 시그 / 골글 완료 연출 장면 · 확인 창 취소와 확인 · 빨리 넘기기 · 분해 완료 창(재화 3종 · 12종) 스크린샷 9:16 · 9:19, 강화 157 · 훈련 268건 재확인 통과, 콘솔 오류 0

### 2-0-V9. ⬆️ 강화 · 훈련 · 돌파 (12-28~, 브랜치 `feature/card-growth`, PR #32 · `106817d` 머지 12-29) — ✅ 강화 · 훈련 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| 한 일 | 파일 |
|---|---|
| 강화를 장수에서 포인트로. 종류 · 등급마다 1~9강 · 10강 필요 포인트와 재료 1장 · 전용 카드 1장의 포인트를 따로 둠 | `EnhancePointRule` · `EnhanceSettings` · `EnhanceManager` |
| 덜 채운 포인트는 카드에 남고, 넘친 포인트는 다음 단계로 이월 | `EnhanceProgress` · `CardInstance.EnhancePoint` · `CardInstanceSaveData.EnhancePoint` |
| 강화 화면의 단계 칸 10개를 포인트 막대로 (모은 만큼 흰색 · 채울 만큼 금색). 딱 맞게 채우면 꽉 찬 막대, 최대면 MAX | `EnhanceGaugeView` · `EnhanceScreen` |
| 재료 카드마다 채워지는 포인트를 쪽지로, 전용 카드는 1장씩 넣고 뺌 | `EnhanceScreen` · `EnhanceCardTileView` |
| 강화 · 훈련한 카드가 재료에 섞이면 확인 창 | `EnhanceScreen` · `ConfirmPopupView` |
| 훈련 상한 · 돌파 카드 · 비용을 종류 · 등급마다 따로. 상한 3성 20/30 · 4성 30/40 · 5성 50/60 · 시그 50/80 · 골글 50/100 | `TrainRule` · `TrainSettings` · `TrainManager` · `BreakthroughManager` |
| 올릴 단계를 아래 버튼 위 슬라이더(− · +)로 골라 한 번에 훈련. 막대의 금색과 "Lv.12 → 22" 로 오를 단계를, 비용 칸에 전체 비용을 미리 보임. 슬라이더 손잡이는 양옆 − · + 와 같은 모양의 흰 버튼이고 그 안에 고른 단계 수를 적음 (아래 버튼은 "훈련" 만). 상한에 닿으면 같은 줄에 돌파 안내 | `StepSliderView` · `TrainScreen` · `CardWorkScreen.WorkFooter` |
| 세부 능력치 글자 키움. 강화 · 훈련 모두 이름 34 · 값 44 · 줄 높이 60 으로 같음 (12-29). 강화의 "아래에서 재료를 고르세요" 문구 뺌 | `EnhanceScreen` · `TrainScreen` |
| 강화 · 훈련의 세부 능력치 숫자를 이사만루로. 세 자리는 카드 OVR 처럼 두 자리 폭에 맞춰 가로로만 눌러 칸을 넘지 않음 | `CardNumberTexts` · `EnhanceScreen` · `TrainScreen` |
| 재료 카드의 포인트 쪽지(+1,000)를 큰 금색 이사만루로. 강화 카드 칸은 왼쪽 위에 보유 장수(옆 카드 OVR 과 같은 자리), 아래에 1장이 채우는 포인트만 | `EnhanceScreen` · `EnhanceCardTileView` |
| 카드 앞면 강화 육각형을 키우고(240 → 292 → 322) 조금 내림. + 기호는 숫자의 60% → 80%. 팀 로고와 가운데를 맞춤. 강화 화면의 큰 육각형도 140 → 150. 카드가 들어간 화면 프리팹 7개 다시 구움 | `CardView` |
| 강화 화면을 세 묶음(이름 + 육각형 / 포인트 막대 / 능력치)으로 나눠 묶음 사이를 벌림. OVR 줄은 카드에 이미 있어 뺌 (12-29). 능력치 값 · 화살표 · 오를 값은 세로로 줄을 맞추고, 강화 연출 중에도 남아 단계마다 오름. "강화 카드 N장" 문구를 빼고 버려지는 포인트가 있을 때의 경고만 남김 | `EnhanceScreen` |
| 훈련 화면도 세 묶음(이름 + 단계 막대 / 능력치 / 비용)으로 나눠 묶음 사이를 벌림 | `TrainScreen` |
| 팀 로고 크기를 눈에 보이는 크기로 통일. 긴 변만 맞춰 롯데 · 한화는 크고 기아 · 키움은 작아 보이던 것을 10개 나란히 놓고 팀별 배율로 보정. 카드 · 순위표 · 경기 · 구단 배지 · 필터 · 골글 팀 지정이 같은 값을 씀 | `TeamLogoSizing` · `CardView` · `TeamEmblemView` · `TeamLogoBadgeView` · `TeamLogoTileView` |
| 강화 · 훈련 연출. 카드 자리에서 1초 안팎으로 끝남. **강화**: 막대가 차는 동안 불꽃이 카드로 빨려 들며 기운이 차오르고, 단계가 오르면 얇은 충격파 한 번 + 튀는 불꽃 + 광택. 색은 오른 단계의 육각형 색(동 · 은 · 금 · 홀로). 포인트만 채우면 기운만 짧게 솟음. **훈련**: 하늘색 기운이 솟고 카드에서 오른 능력치로 빛줄기가 날아가, 닿는 순간 값이 오르고 +N 이 뜸. **돌파**: 금색 충격파 | `CardUpgradeFxView` · `SparkFieldGraphic` · `UpgradeFxStyle` · `EnergyAura.shader` · `UpgradeImpact.shader` · `render_upgrade_fx.py` |
| 카드 뒷면 스탯 막대가 꽉 차는 값 150 → 200. 100레벨 골든글러브도 넘치지 않음 | `CardView` |

- 📝 강화 전용 카드는 5장이 +1 이던 것이 1장이 +1 로 바뀌었다 (작성자가 정한 포인트를 그대로 따른 결과). 얻는 양은 그대로라 풀강이 전보다 빠르다 — 수치는 테스트 때 다시 본다
- 📝 전용 카드는 지금처럼 대상의 종류 · 등급에 맞는 것만 쓴다. 등급이 다른 재료는 같은 선수 카드만 된다
- 📝 예전 세이브에는 포인트가 없어 0부터 시작한다. 강화 단계는 그대로
- 강화 확인: 다섯 종류의 필요 포인트 · 단계 상승 · 이월 · 초과 · 실패 시 재료가 그대로인지 157항목, 계산식은 무작위 10만 번 대조. 저장 → 불러오기, 9:19 · 9:16 화면, 콘솔 오류 0
- 📝 훈련 상한을 나눈 이유(작성자): 모든 카드가 30/50 이면 능력치가 낮은 시그니쳐를 쓸 이유가 없고, 팀에 상관없이 OVR 높은 카드만 쓰는 게임이 된다
- 📝 연출은 화면을 덮는 무대 대신 카드 자리에서만 돈다 (작성자: "너무 과하지 않게"). 기운과 충격파는 노이즈 한 장을 셰이더가 흘려 그리고, 불꽃은 위치를 시각의 함수로 구해 메시 하나로 그린다 — 불꽃마다 오브젝트를 두지 않아 한 번에 그려지고, 끝나면 스스로 꺼진다
- 📝 옛 조각 파티클의 강화 · 승급 종류(`UiEffectKind.Enhance` · `GradeUp`)는 쓰는 곳이 없어져 지웠다
- 📝 등급별 비용은 5성을 전과 같은 값(포인트 1,000 · 훈련 카드 2)에 두고 강화 포인트와 같은 비율로 잡은 임의 값. 레벨에 비례해 늘어 골든글러브 1 → 100 은 990만 포인트 · 훈련 카드 19,800장이다 — 테스트 때 다시 본다
- 📝 슬라이더 오른쪽 끝은 상한이 아니라 가진 재화로 올릴 수 있는 만큼이다. 카드를 바꾸거나 화면을 나가면 1레벨로 돌아온다 (끝까지 민 채로 다른 카드에 재화를 다 쓰는 실수 방지)
- ⏭️ 추가 예정(작성자): **재훈련**(무작위로 나뉜 훈련 스탯을 다시 나누기) · **리그 난이도 조정**(카드가 강해진 만큼 쉬워짐, 나중에)
- 훈련 확인: 다섯 종류의 상한 · 비용 합 · 재화 부족 · 돌파 전후 · 한 레벨씩 올린 것과 한 번에 올린 것의 비용 비교 268항목, 9:19 · 9:16 화면, 콘솔 오류 0

### 2-0-V8. 🎟️ 뽑기 (12-27, 브랜치 `feature/gacha`) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| 한 일 | 파일 |
|---|---|
| 확률 보기 버튼과 창 — 지금 배너의 등급 · 시그니쳐별 확률을 귀한 순서로 | `GachaOddsPopupView` · `GachaOdds` · `GachaManager.CollectOdds` |
| 기록 · 확률 보기 버튼을 흰색으로, 기록 132×64 → 156×80 | `GachaBannerCarouselView` |
| 천장 안내를 배너 안 "10회 뽑기 시 4성 이상 1장 확정" 오른쪽 상자로. 시그니쳐 배너는 실제 규칙대로 "자팀 시그니쳐 확정까지" | `GachaBannerView.SetPity` · `GachaScreen` |
| 재화 줄은 뽑기권 두 칸만 한 줄을 반씩 채움. 아이콘과 숫자를 칸 가운데에 두어 좌우 여백이 같음 (로비 재화 줄도 같은 위젯). 뽑기 화면은 아이콘 44 → 62 · 숫자 28 → 40 | `CurrencyBarView.TicketsOnly` · `GachaScreen` |
| 카드 뒷면: 별을 맨 위로 · "SSG · CP" 순서 · 강화와 훈련을 한 줄씩 · 숫자는 이사만루체 | `CardView` |
| 상세 보기 안내 문구를 카드 아래로. 뒤의 뽑기 결과가 글자와 겹쳐 비치던 것을 막으려고 배경을 더 가림 (0.94 → 0.985) | `CardDetailScreen` |

- 📝 확률 창의 숫자는 `게임 설정 > 뽑기` 값에서 바로 계산한다. 5성은 뽑기 계산과 똑같이 나머지 등급을 뺀 몫이라, 설정을 바꾸면 창도 따라 바뀐다
- 확인: 종류마다 20만 번 뽑아 창의 확률과 비교 — 차이 0.2%p 이내. 10회 뽑으면 천장 상자가 37 → 27. 9:19 · 9:16 화면에서 겹치는 곳 없음

### 2-0-V7. 🧢 라인업과 인벤토리 (12-27, 브랜치 `feature/lineup-inventory`) — ✅ 구현 · 에디터 확인 완료 (휴대폰 확인 전)

| 한 일 | 파일 |
|---|---|
| 시그니쳐 · 골든글러브 보너스 추가. 팀 보너스와 묶어 `카드 보너스` 로 | `CardBonusManager`(옛 `TeamBonusManager`) · `CardBonusKind` · `SignatureBonusSettings` · `GoldenGloveBonusSettings` |
| 카드 보너스 상세 창 — 보너스마다 받는 능력치와 거기 들어간 카드. 카드는 짙은 칸 안에 한 줄이고 넘치면 옆으로 민다. 없으면 같은 칸에 "카드 미보유". 보너스 색은 칸 왼쪽 위 직각삼각형 | `CardBonusPopupView` · `UiBuilder.CreateHorizontalScroll` · `corner_triangle.png` |
| 라인업 화면 배치: 탭 키움, 보너스 버튼 → 팀 OVR 칸 → 자동 편성 · 로비로 순으로 아래에 모음, 투수 행 간격 50 → 96 · 열 간격 44 → 14 · 카드 폭 160 → 192 | `LineUpScreen` |
| 카드 위 포지션에 하얀 이름표 + 검회색 글자 (야구장 선과 겹쳐 안 보이던 것) | `LineUpScreen.FieldSlot` · `UiPalette.TextOnLight` |
| 라인업 상태 배지. 빈 자리가 많으면 "외 N자리" | `LineUpStateBadgeView` · `LineUpProblem` |
| 보너스 숫자를 이사만루체로, 연도 버튼은 "2024년" 만, 연도 창과 연도 칸 키움 | `LineUpBonusView` · `YearBonusPopupView` |
| 팀 OVR (벤치까지 25장 평균, 소수 첫째 자리) | `LineUpCards.GetAverageOvr` · `LineUpScreen` |
| "N장 더 넣으면 +N" 삭제. 다음 단계를 찾던 계산과 `LineUpBonusStatus` 도 삭제 | `LineUpBonusSettings` · `YearBonusPopupView` |
| 씬: `게임 설정` 아래 `시그니쳐 보너스` · `골든글러브 보너스`, `구단 > CardBonusManager` 에 연결 | `GameScene` |

- 📝 평균은 카드에 적힌 OVR 로 낸다. 이 화면의 카드 숫자에 카드 · 연도 보너스가 없어서, 평균에만 넣으면 숫자가 서로 맞지 않는다
- 확인: 평균 OVR 은 25장을 따로 계산한 값과 일치. 경기 입력에 들어간 선수 21명의 OVR 이 카드 OVR + 카드 보너스 + 연도 보너스와 일치. 9:19 · 9:16 화면에서 겹치는 곳 없음. 상세 창에 14장 + 9장일 때 옆으로 끝까지 밀리고, 다시 열면 맨 앞부터

### 2-0-V6. 🏅 구단 레벨 혜택 → 5레벨 단위 업적 (12-27, 브랜치 `feature/club-level`) — ✅ 구현 · 에디터 확인 완료

| 한 일 | 파일 |
|---|---|
| 카드 보유 한도 · 라인업 능력치 혜택 삭제 (계산 · 설정 칸 · 두 창의 혜택 줄) | `ClubLevelManager` · `ClubLevelSettings` · `InventoryManager` · `SimulationContextBuilder` · `ClubLevelPopupView` · `ClubLevelUpPopupView` |
| 업적 `구단 N레벨 달성` 10단계 (5 ~ 50레벨, 골드) | `Achievements.csv` · `PlayRecordType.ClubLevelReached` |

- 📝 업적은 누적 기록만 본다. 그래서 레벨이 바뀌는 곳(시작 · 경험치 획득 · 불러오기)에서 `ClubLevelManager.RecordLevel` 이 최고 기록을 올린다. 업적이 생기기 전 저장도 불러올 때 지금 레벨까지 인정된다
- 📝 불러오기는 누적 기록 → 구단 레벨 순서여야 한다. 거꾸로면 누적 기록 복원이 레벨 기록을 지운다 (`PlayerSaveService`)
- 확인: 12레벨 저장을 이어하면 5 · 10레벨 업적이 바로 열림 → 받기 → 골드 500 → 저장 · 불러오기 유지 / 새 게임 1/5 → 경기로 5레벨 → 레벨 업 창 · 업적 빨간 점 / 보유 한도 200 그대로

### 2-0-V5. 🎽 화면 손질 8건 · 연도 보너스 · 닉네임 · 라인업 알림 (12-26, 브랜치 `feature/club-level`) — ✅ 구현 완료

규칙과 수치는 기획서 5장(닉네임) · 6.4 타순 · 6.5(팀 · 연도 보너스).

| 한 일 | 파일 |
|---|---|
| 구단 배지 그림을 방패 → 내 구단 로고로 (로비 · 구단 레벨 창 · 레벨 업 창 · 경기 결과 · 연속 경기 결과) | `TeamLogoBadgeView` · `ClubLevelRingView` |
| 구단 레벨 창에서 경험치 안내 문구를 빼고 닉네임 표시 | `ClubLevelPopupView` |
| 로비의 라인업 상태 문구를 없애고 문제가 있으면 라인업 칸에 빨간 점. 까닭은 라인업 화면 오른쪽 위와 리그 입장 불가 메시지에 | `LineUpProblem` · `LobbyScreen` · `LineUpScreen` · `AppFlowController` |
| 뽑기 배너를 화살표 · 밀기 방향으로 슬라이드. 화살표 그림 72 → 100, 누르는 자리 190×200 | `GachaBannerCarouselView` (넘김을 `GachaBannerView` 에서 옮김) · `GachaScreen` |
| 시그 · 골글을 드는 동안 빛살 · 부챗살 빛 · 반짝임 · 어두워지는 무대. 밀지 않고 눌러도 천천히 들린 뒤 넘어간다 | `GachaRevealCard` · `GachaRevealStage` · `Fx/card_spill_fan` |
| 카드 이름과 연도 띄어 쓰기 · 타순 9번 ↔ 1번 순환 · 자동 편성 문구 | `CardView` · `LineUpScreen` |
| 팀 보너스를 타자 · 투수로 나눔, 연도 보너스 추가 (게임 설정 자식 14개) | `LineUpBonusSettings`(공통) · `TeamBonusSettings` · `YearBonusSettings` · `YearBonusManager` · `LineUpCards` · `LineUpRole` · `YearBonusPopupView` |
| 새 게임 닉네임 입력, 예전 저장은 로비에서 묻기 | `NicknamePopupView` · `PlayerNickname` · `UiBuilder.CreateTextInput` |

- 📝 구단 로고는 저장소에 올리지 않는 그림이라 프리팹에 굽지 않고 실행 중에 경로로 읽는다. 없으면 방패가 나온다
- 📝 KT · 두산 · 롯데 로고는 어두운 바탕에서 안 보여 밝은 원판 위에 올렸다
- 🐛 카드의 연도는 뒤 두 자리(24)로 적혀 있어 네 자리(2024)와 바로 견주면 늘 0장이었다 → `YearBonusManager.IsYear`
- 🐛 뽑기 빛 알갱이가 점으로만 보였다. 파티클 렌더러의 기본 크기 제한(`maxParticleSize` 0.5)이 UIParticle 로 그릴 때 알갱이를 잘랐다 → 제한을 풀었다. 일반 카드 알갱이도 이제 제 크기로 보인다
- 🐛 끌기로 보는 거리가 10픽셀 고정이라 화면이 촘촘한 폰에서 누르다 살짝 흔들리면 버튼이 눌리지 않았다 → 화소 밀도에 맞춘다 (`GameUiBootstrap.FitDragThreshold`). 폰에서 작성자가 확인 (12-26)
- ⚠️ 보너스가 가장 클 때는 팀 +7 · 연도 +5 = +12. 수치는 알파 · 베타 테스트 때 정한다 (12-26 작성자)
- ✅ 확인(에디터): 새 게임 닉네임(빈 값 · 특수문자 거절) → 팀 선택, 닉네임 없는 예전 저장, 저장 → 이어하기, 타자 +2 가 타자 · 벤치 14명에게만 · 투수 +3 이 투수 7명에게만 들어가고 AI 팀은 그대로, 타순 순환, 빨간 점과 입장 불가 메시지, 배너 넘기기(화살표 · 밀기, 약 60fps), 시그 · 골글 · 일반 들추기 비교, 경기 · 연속 경기 결과

### 2-0-V4. 🛡️ 구단 레벨 · 팀 보너스 (12-26, 브랜치 `feature/club-level`) — ✅ 구현 완료

규칙과 수치는 기획서 6.5(팀 보너스) · 9.5(구단 레벨). **구단 레벨 혜택(보유 한도 · 능력치)은 12-27 에 없앴다 (2-0-V6).**

| 한 일 | 파일 |
|---|---|
| 조정 수치 (게임 설정 자식 2개 추가 → 모두 13개) | `ClubLevelSettings` · `TeamBonusSettings` (`ClubExpReward` · `LineUpBonusStep`) |
| 누적 경험치 · 레벨 · 혜택 계산 | `ClubLevelManager` (`ClubLevelProgress` · `ClubExpGain`) |
| 라인업의 내 구단 카드 세기 | `TeamBonusManager` (`LineUpBonusStatus`) |
| 라인업 전원 능력치에 두 보너스 더하기 (AI 팀 제외) | `SimulationContextBuilder.GetLineUpBonus` |
| 내 경기를 마치면 경험치 (정규 · 포스트시즌 · 연속 경기) | `LeagueManager.RecordPlayerGame` |
| 보유 한도 = 산 한도 + 레벨 혜택, 저장은 산 한도만 | `InventoryManager.OwnedCapacity` · `PlayerSaveData.ClubExp` |
| 로비 왼쪽 위 배지 · 혜택 창 · 레벨 업 창 | `ClubLevelRingView` · `ClubLevelPopupView` · `ClubLevelUpPopupView` · 아이콘 `icon_club` |
| 라인업 화면 팀 보너스 칸 | `LineUpBonusView` · `LineUpScreen` |
| 경기 후 · 연속 경기 결과에 얻은 경험치 | `PostGameScreen` · `ConsecutiveGameScreen` |
| MVP 창의 도는 빛살을 레벨 업 창과 함께 쓰게 뺌. 둥근 배지용 번짐 그림 추가 | `CelebrationLightView` · `Fx/round_bloom` |
| 씬: `게임 설정` 아래 `구단 레벨` · `팀 보너스`, 새 루트 `구단` 아래 매니저 2개 | `GameScene` |

- 📝 레벨이 아니라 **누적 경험치만 저장**한다. 필요 경험치 수치를 고쳐도 저장을 바꿀 필요가 없다
- 📝 레벨 업 창은 결과 화면에서 바로 띄우지 않고 로비 · 리그 화면으로 돌아올 때 띄운다. 결과 · MVP 창과 겹치지 않고, 어느 길로 돌아와도 한 곳(`AppFlowController.AnnounceClubLevelUp`)에서 처리된다
- 📝 난이도 실측 (경기 코드로 7,200경기씩, 육성 = 강화 · 훈련으로 오른 능력치). 최대 보너스 +12 는 육성 12점과 같은 값이다

| 리그 (AI 보정) | 육성 | 보너스 없음 | +6 | +12 (25장 + 50레벨) |
|---|---|---|---|---|
| 메이저 3 (+19) | +20 | .547 | .829 | .964 |
| 레전드 3 (+30) | +20 | .082 | .294 | .606 |
| 레전드 3 (+30) | +30 | .487 | .790 | .943 |
| 레전드 3 (+30) | +45 (강화 10 · 훈련 50) | .976 | | |

- ⚠️ 자동 편성은 카드 능력치만 보고 고른다. 팀 · 연도 보너스는 따지지 않는다
- ✅ 확인(에디터): 구단 경험치가 없는 예전 저장 불러오기, 경기 · 연속 경기 경험치, 레벨 업 창, 저장 → 불러오기, 새 게임은 1레벨부터, 23레벨에서 내 선수 21명의 네 능력치가 모두 +2 이고 AI 팀은 그대로, 게임 설정 인스펙터 두 묶음

### 2-0-V3. 🧢 시작 선수단 · 라인업 교체 전용 (12-24, 브랜치 `feature/league-speed`, `479ba3e`) — ✅ 구현 완료

뽑기 운에 따라 빈 포지션이 남으면 리그에 들어갈 수 없던 문제를 없앴다. 규칙은 기획서 5 · 6.3.

| 한 일 | 파일 |
|---|---|
| 라인업 한 칸을 가리키는 값 (자리 이름 · 설 수 있는 카드 판정) | `LineUpSlot` · `LineUpSlotKind` |
| 빈칸 채우기 — 가진 카드 먼저, 없으면 다른 구단의 무작위 3성 지급 | `LineUpGapFiller` |
| 교체 · 맞바꾸기 `Place` · `CanPlace`, 비우기 3종(`Remove…`) 삭제 | `LineUpManager` |
| 다 고른 뒤에만 바꾸는 자동 편성 (실패하면 그대로) | `LineUpAutoFill` |
| 새 게임 · 이어하기에서 빈칸 채우기, 등급 설정 | `GameFlowManager` · `NewGameSettings` |
| X · 전체 비우기 삭제, 라인업 카드에 "벤치 2 자리와 교체" 쪽지 | `LineUpScreen` · `CardPickerScreen` · `CardGridView` · `CardCellView` |
| 빠른 시작 삭제 (코드 · 로비 칸 · 아이콘) | `RosterBootstrapper` 삭제 · `LobbyScreen` · `AppFlowController` |

- 📝 칸에 카드를 넣는 길은 `Place` 하나다. 먼저 검사하고 한 번에 바꾸므로 도중에 빈칸이 남지 않는다
- 📝 X 가 없어지면 벤치 ↔ 선발, 선발 로테이션 순서를 바꿀 길도 없어져 두 칸 맞바꾸기를 넣었다
- 🐞 함께 고친 버그: 새 게임을 시작해도 이전 게임의 리그 저장이 남아, 이어하기를 하면 이전 구단으로 바뀌었다. 새 게임이 리그 저장을 지우고(`GameFlowManager`), 구단이 다른 리그 저장은 불러오지 않는다(`LeagueManager.IsPlayerTeamSave`)
- ✅ 확인(에디터): 10개 구단 × 시작 카드 4가지 × 50회 = 2,000번 무작위 생성에서 규칙 위반 0건, 새 게임 → 리그 → 3경기 → 저장 → 이어하기, 빈칸 있는 예전 저장, 맞바꾸기, 자동 편성, 분해 차단. 휴대폰은 확인 전

### 2-0-V2. 🏅 업적 1차 (12-23, 브랜치 `feature/league-speed`, `93c0fe3`) — ✅ 구현 완료

반복형 업적 6종 59단계. 로비 `빠른 시작` 줄을 둘로 나눠 `업적` 칸을 넣었다. 목표 · 보상 표는 기획서 9.4.

| 무엇 | 파일 |
|---|---|
| 누적 기록 12종. 숫자만 쌓고 업적은 모른다 | `PlayRecordType` · `PlayRecordManager` |
| 업적 표 · 읽기 · 달성 판정과 수령 | `Achievements.csv` · `AchievementSeries` · `AchievementStep` · `AchievementCsvLoader` · `AchievementManager` |
| CSV 읽기를 카드와 업적이 같이 쓰게 분리 | `CsvReader` · `CsvRow` (`CardCSVLoader` 에서 꺼냄) |
| 화면 · 목록 · 줄 · 글자 · 알림 점 | `AchievementScreen` · `AchievementListView` · `AchievementRowView` · `AchievementRowState` · `AchievementTexts` · `LobbyMenuTileView.AddBadge` |
| 재화 설명 창 (공통, 12-24) — 이름 · 보유량 · 쓰임새 · 획득처 | `CurrencyInfoTrigger` · `CurrencyInfoPopupView` · `CurrencyGuide` |
| 을 · 를 고르기 | `KoreanParticles` |
| 보상 창이 한 줄에 안 들어가면 다음 줄로 (전에는 5종째부터 버려졌다) | `RewardPopupView` |

- 📝 달성 여부는 저장하지 않는다. 저장하는 것은 누적 기록과 받은 단계 수뿐이고, `기록 >= 다음 목표` 로 그때그때 구한다. 표의 목표를 고쳐도 세이브가 어긋나지 않는다
- 📝 업적은 배열이다. 목표가 오름차순이라 다음 단계 하나만 비교하면 되어, 로비 알림 점 확인이 업적 수만큼의 비교로 끝난다
- 📝 세이브에는 업적을 순서가 아니라 `id` 로 적는다. 표에서 뺀 업적의 수령 기록도 버리지 않아, 되돌렸을 때 보상을 두 번 주지 않는다. **`id` 와 `PlayRecordType` 번호는 한 번 정하면 바꾸지 않는다**
- 📝 (12-24) 받은 보상은 아래 안내 대신 가운데 창으로 알린다. 이미 깬 단계는 없애지 않고 목록 아래에 검은 막 · 체크 · `완료` 를 씌워 남긴다. 줄은 화면에 보이는 만큼만 만들어 스크롤하며 돌려쓴다 (세로가 긴 화면에서 12줄)
- 📝 (12-24) 재화를 보여 주는 칸에는 `CurrencyInfoTrigger.Attach` 를 붙인다. 창은 `AppFlowController` 가 하나만 갖고 띄운다. 강화 카드 칸은 누르기가 재료 넣기라 길게 눌러야 뜬다 (`AttachForHold`). **재화 획득처를 바꾸면 `CurrencyGuide` 도 고친다** (업적 이름은 표에서 자동)
- 📝 새 업적은 이미 쌓는 기록이면 CSV 줄만, 새 기록이면 enum 한 줄 + 성공한 자리에 `PlayRecordManager.Add` 한 줄을 더한다
- 보상 합계: 일반 뽑기권 730, 시그니쳐 뽑기권 51, 훈련 카드 895, 시그니쳐 강화 카드 100
- ⚠️ 기댓값 계산 (티어마다 2시즌씩 끝까지): 훈련 횟수가 업적 없이 약 24회, 업적이 있으면 약 121회. 훈련 카드가 막힌 곳이라 경기 업적 보상을 포인트 대신 훈련 카드로 정했다 (포인트로 주면 57만이 남고 훈련은 71회). 그래도 20장을 고르게 올리면 Lv 8 까지라 돌파(Lv 30)는 멀다 — 훈련 비용은 작성자가 정할 일이라 그대로 둠
- 확인 (에디터): 업적 이전 세이브 불러오기, 기록 12종이 실제 행동과 일치 (AI 끼리의 포스트시즌 경기는 안 셈), 하나씩 · 모두 받기, 저장 → 불러오기 뒤 수령 상태, 알림 점, 뒤로 가기, 완료 상태, 카드 CSV 매수 그대로 (타자 1207 · 투수 866), 오류 0. 폰에서는 아직 확인하지 않음

### 2-0-W. 🔁 연속 경기 · 경기 MVP (12-23, 브랜치 `feature/league-speed`) — ✅ 구현 완료

리그 화면 맨 아래 줄이 `경기 시작` + `연속 경기` 두 칸이 됐다. 연속 경기는 1 ~ 남은 경기 수를 숫자 입력이나 슬라이더로 골라 한 번에 치른다.

| 무엇 | 파일 |
|---|---|
| 여러 경기를 프레임마다 9ms 씩 나눠 돌리고 진행률을 알린다. 경기가 적어도 고리가 도는 게 보이게 최소 1.4초 | `ConsecutiveGameDriver` |
| 묶음 성적 (승패무 · 최다 연승 · 순위 변화 · 받은 재화) | `ConsecutiveGameResult` |
| 경기 수 창 · 진행/결과 화면 · 승률 고리 · 승패무 칸 | `ConsecutiveGamePopupView` · `ConsecutiveGameScreen` · `ConsecutiveRingView` · `ResultCountTileView` |
| 이긴 경기의 MVP 고르기 · 창 | `GameMvpSelector` · `MvpScoreWeights` · `GameMvp` · `GameMvpPopupView` |
| 흐린 배경 팝업 공통 부모. 확인 창 · 보상 창이 갖고 있던 같은 코드를 합쳤다 | `BlurPopupView` |
| 아이콘 5종 · 고리 그림 | `render_lobby_icons.py` · `render_button_art.py` (`progress_ring`) |

- 📝 경기 규칙 · 경기당 보상은 한 경기씩 할 때와 같은 `LeagueManager.SimulateNextGame` 을 쓴다. 저장은 끝난 뒤 한 번, 도중에 앱이 내려가면 그때까지 치른 경기와 보상이 함께 저장된다
- 📝 MVP 점수는 `게임 설정 > 리그 보상 · 운영 > 경기 MVP` 에서 조정한다. 칸이 13개라 설정 창이 표 대신 한 줄씩 펼치게 했다 (`GameSettingsEditor.DrawStructRows`)
- 실측 (에디터): 경기 하루(5경기)가 1ms 안팎이라 60경기도 최소 연출 시간 1.4초에 끝난다. MVP 500경기씩: 베이직 1 은 이긴 281경기 중 투수 67번(24%), 프로 1 은 204경기 중 81번(40%)
- 확인: 1 ~ 최대 범위 · 빈 칸 · 0 · 초과 입력, 숫자 외 글자 거부, 시즌 마지막 경기까지 진행 뒤 시즌 보상 칸, 진행 중 뒤로가기 무시, MVP 뜨기 전에 화면을 떠나면 안 뜸, 진 경기 MVP 없음, 수동 모드. 폰에서는 아직 확인하지 않았다 (숫자 자판 포함)

### 2-0-X. ⏩ 리그 배속 · 건너뛰기 (12-23, 브랜치 `feature/league-speed`) — ✅ 구현 완료

경기 중 화면의 배속 버튼으로 1 → 2 → 4 → 1배속을 돌려 고른다. 수동 · 자동 교체 모두에서 쓰고, 보여 주던 타석부터 바로 바뀐다.

| # | 작업 | 상태 |
|---|---|---|
| 1 | `GamePlaybackDriver` 배속 값 · 기다리는 도중에도 바로 바뀌는 타이머 | ✅ |
| 2 | `LiveGameScreen` 배속 버튼 · `AppFlowController` 연결 · 타석 간격과 배속 단계는 `게임 설정 > 리그 보상 · 운영 > 경기 배속` | ✅ |
| 3 | 고른 배속 저장 (`PlayerDataManager` · `PlayerSaveData`). 옛 세이브엔 칸이 없어 0 이므로 1배속으로 읽는다 | ✅ |
| 4 | 4배속에서 겹치는 연출 정리 · 기획서 8.5 갱신 | ✅ |

- 📝 `Time.timeScale` 을 쓰지 않는다: UI 연출은 `unscaledDeltaTime` 이라 빨라지지 않고, 전역 값이라 경기를 떠날 때 되돌려야 한다
- 📝 건너뛰기 버튼 (12-23 작성자 결정으로 "스킵 없음" 규칙을 바꿈): 남은 타석을 `GamePlaybackDriver.SkipToEnd` 가 한 번에 돌리고 바로 경기 후 화면으로 간다. 수동 모드여도 투수 교체는 원래 규칙대로 자동으로 이뤄진다. 예약해 둔 일시정지는 버린다
- 📝 타석 간격은 `GameUiBootstrap` 에서 게임 설정으로 옮겼다 (1.2초 그대로)
- 겹침 정리: 연속 득점 번쩍임은 앞 것을 끊고 새로 시작 (`ScoreboardView`), 도루 점은 앞 도루를 끊고, 교체 화면이 덮거나 화면을 떠나면 멈춘다 (도착 폭발이 결과 화면 위에 나타나던 문제)
- 실측 (에디터 플레이): 타석 간격 1.20 · 0.61 · 0.31초, 0.6초 기다린 뒤 2배속으로 바꾸면 총 0.91초. 폰에서는 아직 확인하지 않았다

**같은 브랜치에서 함께: 화면 손질 8건 (12-23, 작성자 지적)**

| # | 내용 | 상태 |
|---|---|---|
| 1 | 시작 시그니쳐 등장: 한 장씩 내려찍기 → 3장이 함께 아래에서 떠오르며 또렷해진다 (0.7초). 사진을 읽는 긴 첫 프레임이 연출 앞부분을 먹지 않게 두 프레임 뒤에 시작 (`StartingSignatureScreen`) | ✅ 화면 확인 |
| 2 | 고르지 않은 2장 배율 0.85 → **0.68**, 간격 36 → **64**(위아래 44 → 60), 자리 바꿈 0.36 → **0.55초** · 튕김 없이 부드럽게 (`UiEase.InOutSine`) | ✅ 화면 확인 |
| 3 | 골든글러브 실루엣: 타격 자세 → **정면으로 선 모자 쓴 선수**, 안쪽 선 없이 검회색 한 가지 (`render_player_silhouette.py`). 팔이 얇고 챙이 헬멧처럼 넓다는 지적으로 한 번 더 그림: 웹의 정면 실루엣 비율을 참고해 팔 · 목을 굵게, 챙은 귀 너비 가까이로, 색은 조금 더 어둡게 | ✅ 화면 확인 |
| 4 | 팀 로고 칸: 로고를 키워 왼쪽 밖으로 넘기고(너비 68% 만 보임), 팀끼리 밝기를 맞춘 색을 넓게 깔아 그라데이션 세기를 통일 (`TeamLogoTileView` · `TeamColorBackdrop.PaintLogoTile` · `UiPalette.GetTeamTileColor`). 카드 필터 창도 같은 칸이라 함께 바뀐다 | ✅ 화면 확인 |
| 5 | '골든글러브 카드 1장을 만듭니다' 문구 삭제. 만든 뒤의 팀 · 이름은 그대로 | ✅ 화면 확인 |
| 6 | 배속 버튼 글자 → 살짝 겹친 옆세모 1 · 2 · 3개 (`icon_speed_1~3`, `render_button_art.py`) | ✅ 화면 확인 |
| 7 | 일시정지 버튼 글자 → 아이콘. 예약되면 스피너, 자동 교체면 흐린 아이콘 | ✅ 화면 확인 |
| 8 | 건너뛰기 버튼 | ✅ 화면 확인 |

### 2-0-Y. 🎮 인게임 점검 (12-23~, 메인 세션)

작성자가 플레이하며 적어 주는 수정 목록을 하나씩 처리한다. 다음은 새 브랜치에서 신규 기능: 리그 배속 → 골든글러브 카드 → 업적 → 보상.

| # | 내용 | 상태 |
|---|---|---|
| 1 | 인트로(타이틀) 선수 등장 때 흰 번쩍임이 강함 → `TitleKeyArtView` 번쩍임 최대 투명도 주인공 0.45 → **0.3** · 나머지 0.28 → **0.18** (상수 `HeroFlashAlpha` · `PlayerFlashAlpha`) | ✅ |
| 2 | 시작 시그니쳐: 3장이 한 장씩 내려앉고, 고른 카드는 가운데 위로 크게 · 나머지는 아래 작게. 다시 고르면 두 장이 자리를 맞바꾼다. 아래 요약 문구 삭제 (`StartingSignatureScreen` · `CardCellView`) | ✅ 화면 확인 |
| 3 | 시그니쳐 사진 네온: 원래 있었으나 배경과 색이 비슷하고 약해 안 보임 → 색 `#FF2E8A` · 세기를 카드 종류별로 (`CardStyle` · `CardMaterials`) | ✅ 화면 확인 |
| 4 | 뽑기 시작 빛: 실제로 초당 약 18장짜리 그림이라 끊겨 보였다 → 48장(약 56장/초)으로 다시 그림 (`fx_gacha_summon` 7×7, `GachaRevealStage`) | ✅ 화면 확인 |
| 5 | 뽑기 문구 → `자팀 5성 확정 획득까지 N회` | ✅ 화면 확인 |
| 6 | 카드 길게 누르기: 게이지가 0.15초 → **0.4초** 뒤부터 뜬다, 상세까지 0.8 → 0.95초 (`CardView`, 모든 화면 공통) | ✅ 코드 (손으로 누르는 감은 작성자 확인) |
| 7 | 분해 때 터지는 알갱이 효과 삭제 · 시그니쳐/골든글러브가 섞이면 한 번 더 확인 (`DismantleScreen`) | ✅ 화면 확인 |
| 8 | 골든글러브 제작: 물음표 → 실제 카드 배경 + 직접 그린 타자 실루엣(`player_silhouette`) · 제작할 때 굵은 광택 (`CardView.SetSilhouette` · `PlayGloss`, `CardGloss.mat`) | ✅ 화면 확인 |
| 9 | 팀 로고 칸(골든글러브 팀 지정 · 카드 필터): 흰 테두리 제거 · 보이는 넓이 기준 같은 크기 · 왼쪽에 크게 + 팀 색 그라데이션 (`TeamLogoTileView` · `TeamColorBackdrop`) | ✅ 화면 확인 |
| 10 | 연도 · 팀이 달라도 같은 선수는 라인업에 한 번만 (`PlayerIdentity`, 배치 · 자동 편성 · 불러오기 모두). 다른 팀 동명이인 13건은 다른 선수로 처리. 이미 중복된 세이브는 뒤 카드가 빠져 빈 자리가 된다 | ✅ 화면 확인 |
| 11 | 훈련 화면 이름 글자 크게 · 로비 `리그 입장` 굵게 | ✅ 화면 확인 |
| 12 | 리그 화면 수동/자동 전환 때 화면 전체가 깜빡임: 화면을 다시 띄우며 페이드가 돌던 것 → 스위치와 설명만 갱신. 이미 떠 있는 화면은 페이드하지 않는다 (`UiScreenBehaviour` · `LeagueScreen.RefreshMode`) | ✅ 화면 확인 |
| 13 | 경기 화면 선수 판을 타자/투수 고정 → 원정/홈 자리로. 위 엠블럼과 늘 같은 쪽 (`MatchupSideView`) | ✅ 공격 · 수비 모두 확인 |
| 14 | 교체 화면: 제목 `교체`, `OUT` · `IN` 만 남김 | ✅ 화면 확인 |

- 정리 (12-23): `Assets/_Recovery`(Unity 비정상 종료 때 남는 씬 백업 6개) 휴지통. 지금 씬에 없는 값은 `0 (3)` 의 옛 수치(11-30 이전 · 커밋 `805bd8e` 에도 있음)뿐이라 옮기지 않았다
- 작성자가 씬 이름을 `SampleScene` → **`GameScene`** 으로 바꿨다 (12-23, GUID 그대로). 빌드 씬 목록 · 문서 표기도 맞췄다
- 질문: Game 뷰를 확대하면 글자 · 카드 테두리가 계단처럼 보임 → Game 뷰가 창 크기(약 370×782)로 그리고 확대는 픽셀을 그대로 키우는 것이라 정상. 폰은 화면 해상도로 그린다. 에디터에서 확인하려면 Game 뷰 해상도를 폰과 같은 고정값으로

### 2-0-Z. 🃏 카드 데이터 밸런스 · 정립 (12-12, 구글 시트 원본)

12-06~12-10 일반 카드 2025 · 2024 입력(작성자 체크아웃의 미커밋 기록)에 이어지는 작업. 시트 → 드라이브 CSV 내보내기로 저장소 CSV 를 통째 교체했다 (작성자 지시 12-12).

**✅ 완료**
- 저장소 CSV 교체: 시트보다 뒤처져 있던 것(2024 · 2025 일반 카드 · 2026 포지션/보직 수정 · 2018~2010 시그)까지 한 번에 반영 → 타자 705 → **1,215줄** · 투수 387 → **891줄**
- 시그니쳐 2018~2010 채움: 타자 **194장**(시트 행 1022~1215) · 투수 **170장**(722~891). 포지션 + 능력치 4개를 그 해 KBO 공식 기록으로
  - 기존 시그 능력치가 원시 기록(리그 평균 대비 아님)의 선형식이라 같은 식으로 채움 (기존 시그 재현 R² 0.95~0.996)
  - 투수 구속은 공식 기록에 없어 탈삼진 · 볼넷 · 보직으로 추정 (스탯티즈는 계정 제한 2027-01-11 까지 사용 금지)
  - 채운 평균 OVR: 타자 66.2 · 투수 68.0
- 이상 수정: 시그 13장 포지션(수비 이닝 최다 기준) · 최원준 SP → RP · 동명이인 A·B(김태훈A 투수 · 김태훈B 타자 · ~~이병규A · B~~ → 12-20 한 명으로 되돌림, KBO 선수 번호 작은 쪽이 A) · 엘버스 → 앨버스(KBO 표기) · OVR 수식 빈 행 채움
- 검증: 기대값 대조 불일치 0 · xlsx 로 OVR 전 행 공유 수식 확인(값 덮어쓰기 없음) · 로더 규칙(정수 · cardType · grade · 포지션 · cardId 중복 · 강백호 1B) 오류 0
- 사진: `photo_adjust.json` 키 김태훈_삼성 → 김태훈A_삼성 · `사진_수집_목록.md` 재생성 → 남음 195 → **546** (노말 · 시그 351 · 골글 195)

**⏭️ 남은 일**
- ✅ (12-12) 작성자 체크아웃 `feature/starting-signature` 에 `7eebc38` 로 들여옴 + gitignore 된 사진 7개(`Photos/` · `Photos/Thumb/` png · meta, `PhotoPipeline/input` · `output` · `output/thumb`) 와 `output/_report.json` 키를 김태훈_삼성 → 김태훈A_삼성 으로 바꿈
- ~~밸런스 제안 3건~~ → **작성자 결정(12-12): 모두 적용 안 함**
  - A. 2024 · 2025 일반 카드를 2026 분포에 다시 맞춤 — 안 함
  - B. 일반 카드보다 약한 시그(타자 24/72 · 투수 13/63 · 골글 타자 3/16) 일괄 보정 — 안 함
  - C. 옛 시대 골글 +3~4 — 안 함

📝 결정: 저장소 CSV 는 손으로 고치지 않고 시트 → 드라이브 CSV 내보내기로만 교체 (BOM 없음 · CRLF · 끝 줄바꿈 없음). 동명이인 A·B 는 **같은 팀일 때만**(작성자 결정 12-13, 사진 키 `이름_팀` 에 연도가 없어 연도가 달라도 같은 팀이면 붙임 · 다른 팀이면 이름만), KBO 선수 번호 작은 쪽이 A — 12-13 두산 김동주 추가: 투수(51230) 김동주A · 타자(98218, 골글 3 · 시그 2) 김동주B. **카드 능력치는 그 해 기록 그대로 — 일반 카드보다 약한 시그 · 연도별 강약 차이도 의도된 것으로 두고 등급 · 연도 보정을 하지 않는다** (작성자 "약한 시그도 있고 해야지")

**카드 제작 (사진) · LG 이병규 한 명으로 (12-20, 메인 세션)**
- 📝 세션 역할(작성자 12-20): 카드밸런스 점검 세션은 능력치 밸런스 · 카드 추가만, 메인 세션은 카드 제작(사진 누끼 · 설치)
- 사진: 작성자가 넣은 기아 ~ KT 새 사진 **238장** 누끼 → **237장** 게임 폴더 설치(`Photos/` · `Photos/Thumb/` 474개). 실패 1 (천성호_KT — 헬멧 가드에 얼굴이 가린 옆모습 · 530px · OSEN 로고, 다른 사진 필요). 전 장 팀 유니폼 대조 이상 없음
  - 파일명 정리: `.jpg.crdownload` 3개(김규연_한화 · 김태균_한화 · 오재일_두산 — 끝까지 받아진 JPEG 라 이름만) · 코엔윈: 작성자 결정으로 카드 이름을 붙여 씀 — 투수 시트 행 429 `코엔 윈` → `코엔윈` → 내보내기로 `PitcherCards.csv` 교체(바뀐 줄 1개), 사진 키 `코엔윈_LG`
  - NC 28장 추가 → 28장 설치(전 장 NC 유니폼 확인). 원본이 작은 것: 박시원 x2.7 · 찰리 x2.0
  - 2024 · 2025 일반 카드 줄이기: 작성자가 `CardDataPipeline/일반카드_2024_2025_목록.md`(650줄 · 팀별 타석/이닝 순 · ▽ = 타자 300타석 · 선발 100이닝 · 불펜 50이닝 미만)에서 **31장** 지움(타자 7 · 투수 24) → 시트 행 삭제 · 내보내기로 CSV 교체(타자 1,214 → **1,207장** · 투수 890 → **866장**, 지운 31줄 말고 바뀐 줄 없음 대조). AI 로스터 · 시작 시그 표는 그 번호를 안 씀
    - 사진: 남은 카드가 안 쓰게 된 키 17개(고종욱 · 김석환 · 김건국 · 김대유 · 김사윤 · 김시훈 · 라우어_기아 · 김대한 · 김민규 · 양재훈 · 정철원_두산 · 김대호 · 육선엽 · 이상민_삼성 · 박시영 · 성재헌 · 육청명_KT)의 input · output · thumb · Photos · Photos/Thumb 85개를 휴지통으로 · `_report.json` 에서도 뺌. 박민 · 박준영 · 레예스 · 황동재 · 백승현 · 김성민 · 김강현은 다른 해 카드가 같은 키를 써서 사진 유지
    - ⚠️ 지운 카드를 가진 세이브는 불러올 때 그 카드가 빠진다
  - `사진_수집_목록.md` 재생성: 노말 · 시그는 키움 · 롯데만 남음 · 전체 남음 280 → (31장 정리 뒤) **274** · 필요 967 · 있음 693 · 흐림/잘림 107 · 이름 안 맞는 파일 0
  - 키움 43 · 롯데 36 = **79장** 누끼 → 79장 설치(158개). 전 장 팀 유니폼 대조 이상 없음(키움 = 넥센 · 키움 · 롯데 = 자이언츠 · 부산 특별 유니폼) → **노말 · 시그 사진 772 중 771 게임 설치 (빠진 것 천성호_KT 1장)**
  - `사진_수집_목록.md` 재생성: 필요 967 · 있음 772 · **남음 195 (골글만)** · 실패 1 · 흐림/잘림 124 · 이름 안 맞는 파일 0
  - 새 카드 983장(2024 · 2025 노말 · 2010~2018 시그)을 게임 카드 모습으로 팀별 29장 렌더해 작성자 검수 → **사진 크기 조정 179장** (`PhotoPipeline/photo_adjust.json`). 기준 = 언급 안 한 카드 592장(기존 2026 포함)의 머리 높이 · 몸 면적 중앙값 → 사진마다 배율 계산(더 크게 1.10~1.30 · 살짝 작게 0.88~0.95 · 너무 큼 0.78~0.92, 자동 하단 보정 배율은 수동 배율에 합침, 키운 뒤 머리 위 여백 3.5% 확보). 다시 재니 "더 크게" 묶음 중앙값이 기준과 같아짐(1.01 · 기준 분포 1.01)
    - 따로 손본 것: 조성환_롯데(광고판 글자를 얼굴로 잡음 → `face: 0`) · 김강민_한화(뒤 선수 지움 `erase`) · 정대현_SSG(전신샷 → zoom 1.42 · 왼쪽 0.05) · 전민재_두산(뒷모습이라 얼굴이 작게 잡혀 너무 큼 → zoom 0.58 · 아래 0.07) · 소사_LG(키우고 위로) · 전미르_롯데(위로 0.04)
  - 12-21: 천성호_KT 새 사진(jpg 800×1200)으로 교체 · 설치, 기존 webp 는 휴지통 → **노말 · 시그 사진 772장 전부 설치 (실패 0)**. 목록 재생성: 흐림/잘림 124 → **134** (크기를 키운 만큼 저해상도 배율이 올라감). 0-2 목록 134장을 카드 상세 크기(700px)로 렌더해 작성자에게 전달 — 작성자가 보고 다시 구할 사진 선별
  - **사진 위치 조정 창** (12-21, `Assets/Editor/PhotoAdjust/`, 메뉴 `Tools/BaseBallManager/사진 위치 조정`): 누끼는 파이썬이 따고, 작성자가 카드 위에서 끌기(이동) · 휠(크기)로 자리만 맞추고 F 로 저장, W / S 로 목록 위 · 아래 선수. 목록은 이름 · 팀 · 카드 종류로 거른다. 사진 1장은 한 종류에만 나온다 — 일반 · 시그니쳐가 함께 쓰는 사진 167장은 일반에만 (일반 533 · 시그니쳐 239 · 골든글러브 0 = 772). 에디터 전용이라 게임 성능 · 빌드 영향 없음
    - `PhotoAdjustWindow`(창) · `PhotoCardPreview`(게임과 같은 카드를 임시 씬에 그림) · `PhotoPipelineRunner`(파이썬 실행 · 저장 줄 세우기) · `PhotoPlacement`(배율 · 이동). `CardDisplayInfo.TryCreateFromMaster(CardMasterData)` 추가 — 매니저 없이 카드 표시 정보 생성
    - `build_photos.py`: `--cutout 키`(틀에 자르기 전 누끼를 `PhotoPipeline/cutout/` 에) · `--move 키 배율 오른쪽 아래`(조정표에 적고 다시 만들어 설치). 손으로 맞춘 사진은 조정표에 `hand`(원본 파일 크기)가 붙어 자동 정렬을 끄고 값 그대로 쓴다. **원본 사진이 바뀌면 hand 값은 무시** (새 사진에 옛 자리를 쓰지 않게)
    - **저화질 사진 교체 1차** (12-21): 작성자가 새로 구한 42장 누끼 다시 따서 설치 · 확장자가 다른 이전 본 12장 휴지통 · 옛 위치값 23개 비움. 흐림/잘림 134 → 117
    - **위치 맞추기 끝** (12-21): 작성자가 창에서 772장 중 **747장** 위치 저장 · 나머지 25장은 자동 위치 그대로. 게임 폴더 사진과 결과물 일치 772 / 772 · 저장 실패 0. 흐림/잘림 117 → **172** (사진을 키운 만큼 저해상도 배율이 올라간 것 — 새로 나빠진 원본은 없다)
    - ⚠️ Unity 창이 뒤로 가 있으면 Windows 가 누끼 프로그램을 절전 상태로 돌려 한 장 22초 → 90초로 느려진다 (절전 제외를 걸자 다시 22초)
    - `build_photos.py` 의 `face` 에 `[눈 x, 눈 y, 얼굴 높이]`(원본 픽셀)도 쓸 수 있다 — 헬멧 보호대에 가려 얼굴 검출이 안 되는 사진용 (첫 사용 김재환_SSG)
    - ⚠️ 누끼 프로그램은 **한 번에 하나만** 돌린다. 여러 장을 이어 처리하면 메모리를 크게 써서, 둘을 겹치자 32GB 중 0.4GB만 남았다 (12-21)
    - 📝 사진 교체 방식(작성자 12-21): 저화질은 작성자가 새 사진을 `input/` 에 올린다. 확장자가 같으면 덮어쓰고, 다르면 이전 본을 남겨 두므로 **Claude 가 두 장을 비교해 이전 본을 지운다**. 그 사이 `build_photos.py` 는 나중에 넣은 쪽을 쓴다
    - 확인: 기존 방식 6장 다시 만들어 픽셀 차이 0 · 창 미리보기와 저장 결과 차이 0.03% 이하 · 저장 약 4초(누끼가 준비된 뒤) · 누끼 첫 준비 20초~1분대(준비 전에 저장하고 넘어가면 저장이 그만큼 걸림, 12-21 실사용 이정훈 83초. 이후 3초, 앞으로 새로 만드는 사진은 미리 남겨 둠)
  - 📝 사진 순서(작성자 12-20 "1 - 3 - 2 순임"): ① 노말 · 시그 사진 다 넣기 ✅ → ② 흐림/잘림 중 골라 다시 구하기 ✅ (12-21, 42장 교체 · 위치 저장) → ③ **골든글러브 195장** ⏭️
  - 12-25: 작성자가 수집 목록에서 `0-2. 다시 구하면 좋은 사진`(172장)을 지움 → 다시 만들어도 되살아나지 않게 `make_collection_list.py` 에서도 뺐다 (개수는 실행할 때 출력). 목록에는 골든글러브 195장만 남는다
  - 12-25: **기아(해태) 이호성 제외** (작성자 결정, 앞으로도 넣지 않는다). 골든글러브 90 CF(460) · 91 RF(503) 두 장을 구글 시트에서 지우고 `HitterCards.csv` 교체 → 타자 1,205장 · 골든글러브 395장, 골든글러브 사진 필요 195 → 194. 삼성 투수 이호성은 다른 선수라 유지
  - 12-25: **골든글러브 사진 181장 제작 · 설치** (작성자가 모은 원본, 194장 중 13장은 아직 사진이 없음 — `사진_수집_목록.md`)
    - 📝 작성자 규칙: 옛 선수라 더 구할 수 없으니 **다른 사진으로 바꾸지 않는다**. 저화질은 키우고, 워터마크는 지워 메운다. 위치는 작성자가 창에서 맞춘다
    - 대조: 골든글러브 카드 395장을 KBO 공식 수상 명단과 비교(연도 · 게임 계보로 바꾼 팀 · 포지션) → 전부 일치. 사진은 얼굴이 아니라 등 이름 · 등번호 · 유니폼 · 사진 설명으로 확인 → 다른 선수로 보이는 사진 없음. 등번호를 공식 자료로 못 찾은 6명(고원부 · 이강돈 · 송구홍 · 신경식 · 이명수 · 김상훈_LG)은 팀 · 시대만 맞음
    - 사람은 맞지만 다른 팀 옷: 김경기_키움(SK 와이번스) · 정구선_키움(롯데)
    - 새 단계 `restore_photos.py` (`upscaler.py` · `restore_marks.json`): 원본 `input/` 은 그대로 두고 → 워터마크 · 필름 먼지 73장 지우고 메움(LaMa) → Real-ESRGAN 4배 → 얼굴 240px 로 줄여 `restored/` 에 저장. 얼굴을 새로 그려 넣는 복원 모델은 닮은 다른 얼굴이 될 수 있어 쓰지 않았다. `build_photos.py` 는 `restored/` 에 있으면 그것을 먼저 쓴다
    - `photo_adjust.json` 에 `add`(모델이 지운 배트 · 팔 · 공을 되살릴 다각형) · `cut`(도려낼 다각형) 추가. 사진 기준 비율이라 위치를 옮겨도 따라간다. 이 두 가지와 얼굴 지정으로 22장을 손봤다
    - 검수: 누끼 181장을 복원본과 나란히 확대해 확인. 노말 · 시그 사진 파일은 바뀌지 않음(설치 전후 목록 대조)
    - ⚠️ 실제 선수 사진이라 저장소 · 배포본에 넣지 않는다 (`restored/` 도 gitignore)
  - 12-25: **옛날 사진 색 보정 92장** (작성자: 뿌옇거나 흰색이 많이 섞인 옛날 사진의 명도 · 채도 · 선명도를 다른 사진과 맞추기) — 2002년까지 수상한 80장 + 그 뒤 사진 중 뿌연 12장
    - `photo_tone.py`(신규) 가 출력할 때만 입힌다. 값은 `photo_adjust.json` 의 `tone`(검은점 · 흰점 · 밝기 · 흰색 누르기 · 색 · 살색 · 명암 · 선명도). 원본 · 복원본 · 누끼 · 작성자가 맞춘 위치는 그대로라 `tone` 을 지우고 다시 만들면 보정 전으로 돌아간다. 위치 조정 창 미리보기에도 같은 색이 나온다
    - 보정량은 노말 · 시그 사진의 얼굴 피부 · 검은점 · 잔무늬를 재서 정했다. 필름 입자는 키우지 않고, 빨간 유니폼은 살색 보정을 뺐다 (유니폼까지 바래서)
    - 확인: 92장 윤곽 · 위치가 보정 전과 같음 · 나머지 사진 파일 그대로 · 카드에 얹어 전부 봄. 전준호_롯데 헬멧 위 글씨 조각은 `cut` 으로 지움
  - 12-25: **사진 없는 골든글러브 선수는 실루엣** (작성자 결정, 10명: 이명수_두산(사진이 79×256 이라 다시 만들어도 어색함 · 원본은 `input/안씀/` 에 둠) / 김종모 · 차영화_기아 / 김용달 · 김용운 · 이광은_LG / 김일권_키움 / 김성관 · 박계원 · 홍문종_롯데)
    - `PlayerPhotoProvider` 가 사진 파일이 없으면 `player_silhouette` 한 장을 같이 돌려준다. 사진을 넣으면 저절로 바뀐다. 아직 못 구한 4명(김선빈_기아 · 최정_SSG · 유한준_KT · 김혜성_키움)은 12-30 에 넣었다. 타이틀 그림은 예전처럼 사진이 없으면 비운다
    - 목록을 다시 만들면 작성자가 적은 `(사진 없음)` 이 지워지던 것 수정 — `make_collection_list.py` 가 표시를 읽어 `3. 사진 없음` 으로 옮기고 남은 수에서 뺀다 (필요 966 · 있음 952 · 실루엣 10 · 남음 4)
  - 12-30: **남은 4장 제작 · 설치 → 골든글러브 사진 끝** (필요 966 · 있음 956 · 실루엣 10 · 남음 0)
    - 김혜성은 모델이 지운 배트를 `add` 로 살리고, 흰 바지가 이름 띠 오른쪽의 비치는 부분으로 드러나 띠 윗선을 따라 `cut`. 위치를 위로 옮기면 잘린 선이 보이니 `cut` 도 함께 고친다
    - 김선빈은 오른손이 카드 끝에 걸려 왼쪽으로, 유한준은 든 주먹이 포지션 글자를 가려 살짝 줄이고 오른쪽으로 옮김
  - ⏭️ 작성자가 위치를 다시 볼 사진(아래 · 옆 · 위가 잘려 보임): 12-25 답변에 목록을 드림
- 이병규: 2014 LG 에 이병규가 둘(큰 이병규 97109 · 작은 이병규 76100)이라 시그 '14 에 타석 많은 작은 이병규 기록이 들어가 A·B 가 생겼던 것 → **작성자 결정: LG 이병규는 큰 이병규 한 명**. 시트 3줄(행 1129 · 1187 · 1205) 이름 `이병규` · '14(1130) 는 큰 이병규 2014 기록으로 RF 47/70/43/62 OVR 55 (기존 LF 72/83/50/61 OVR 66, 기존 시그 194장 재현식 R² 0.97~0.99) → 내보내기로 `HitterCards.csv` 교체(바뀐 줄 3개)

**일반 카드 데이터 2025 · 2024 (12-06 ~ 12-10) — 구글 시트에 입력 완료, 저장소 CSV 는 아직**
- 원본은 구글 드라이브 시트 **HitterCards · PitcherCards** (Claude 가 드라이브 커넥터로 읽고, 브라우저 창에서 입력). 저장소 `Assets/Resources/Data/*.csv` 는 작성자가 시트에서 내보낼 때 갱신 — **작성자 지시: Claude 가 CSV 에 넣지 않는다**
- 추가: 2025 · 2024 일반 카드 타자 316장(cardId 707~1022) · 투수 334장(50387~50720). 해마다 타자 158 · 투수 167 (2026 과 같은 분량). KBO 공식 기록실 기록 → 2026 카드 눈금에 맞춘 환산식. 만든 도구 · 규칙은 `CardDataPipeline/README.md`
- 고침: 2026 타자 포지션 51명(공식 수비 이닝 최다로) · 2026 투수 보직 14명 · 강백호 '24 · '25 일반 · '24 시그 → 1B (**작성자: 강백호는 절대 포수 금지**) · 타자 시트에 2B 로 남아 있던 투수 김민준 행 삭제 · 투수 시트에 김민준(50386) 추가(11-16 수정분을 시트에도 반영)
- 같은 해 시그 · 골글이 있는 선수도 일반 카드를 넣는다 (작성자 확인)
- ⚠️ 2026 포지션이 바뀐 카드가 기존 세이브 라인업에 있으면 불러올 때 그 칸이 비워진다 (포지션 불일치 배치 거부) — 다시 편성하면 된다
- ⏭️ 다음: 작성자가 연도를 정해 주면 같은 방식으로 일반 카드 추가. **2000년 이전은 공식 수비 기록이 없어 포지션 출처를 먼저 찾아 보고**. 시그니쳐는 작성자가 연도 · 이름을 적으면 포지션 · 능력치만 채운다

**게임 설정 한곳 모으기 (11-29, `feature/starting-signature`)**
- 씬 맨 위 `게임 설정`(`GameSettingsHub`) 아래 자식 14개. **수치를 바꿀 때는 여기만 본다** — 매니저 인스펙터에는 설정 연결 칸만 남았다

  | 자식 오브젝트 | 설정 클래스 | 읽는 매니저 | 담긴 값 |
  |---|---|---|---|
  | 새 게임 지급 | `NewGameSettings` | `GameFlowManager` | 튜토리얼 완료 때 재화마다 지급량 (뽑기권 · 골드 · 포인트 · 골글 P · 육성 재료 7종) |
  | 시작 시그니쳐 | `StartingSignatureSettings` | `GameFlowManager` | `StartingSignatureTable` 연결 + 3칸 표 펼침 |
  | 뽑기 | `GachaSettings` | `GachaManager` | 일반 3·4·5성 / 시그 4·5성 / 5성 시그 확률 · 천장 · 기록 수 |
  | 강화 | `EnhanceSettings` | `EnhanceManager` | 최대 레벨 · 종류와 등급별 필요 포인트 · 재료 포인트 |
  | 훈련 · 돌파 | `TrainSettings` | `TrainManager` | 종류 · 등급별 훈련 상한 · 돌파 카드 · 비용 (표) · 스탯 분배 |
  | 조합 | `CombineSettings` | `CombineManager` | 재료 수 · 승급 확률 |
  | 분해 | `DismantleSettings` | `DismantleManager` | 등급 포인트 · 종류 배수 · 육성 회수 · 훈련 카드 · 골글 포인트 |
  | 골든글러브 제작 | `GoldenGloveCraftSettings` | `GoldenGloveCraftManager` | 일반 · 팀 선택 제작 비용 |
  | 인벤토리 | `InventorySettings` | `InventoryManager` | 기본 한도 · 확장 칸 · 확장 골드 |
  | 리그 보상 · 운영 | `LeagueSettings` | `LeagueManager` | 해금 순위 · 우승 골글 강화 카드 · 강화 카드 등급 분배 · 포스트시즌 5단계 보상 · 투수 교체 기준 |
  | 리그 티어 · 난이도 | `LeagueTierSettings` | `LeagueManager` · `AiRosterManager` | `LeagueTierTable` 연결 + 21티어 표 펼침 (난이도 곡선 · 묶음별 1·2·3단계 비교 · 순위 배수) |

- 인스펙터: 공용 `GameSettingsEditor` 가 `[Header]` 마다 묶음 카드, `[Setting("이름", "단위")]` 한글 줄, `[Percent]` % 슬라이더, `[Share]` 비율 막대 + 합계 검사, 같은 구조체 연속은 표, `[InlineAsset]` 연결한 표 펼침. 부모 `게임 설정` 은 설정 목록 카드(누르면 그 설정으로 이동 · 경고 수 배지). `LeagueTierTableEditor` 신규
- 새 게임 재화는 "테스트 재화 일괄 999,999" 한 칸이었던 것을 **재화마다 한 칸**으로 나눴다 (값은 그대로 999,999 — 출시 전 0 으로)
- 씬 값은 옮기기 전 매니저 값 그대로 옮겼다 (전 항목 대조). `GachaManager.OnValidate` 의 확률 합 경고는 인스펙터 합계 검사로 대체
- 플레이 중 바꾼 값: 매번 읽는 값(확률 · 비용 · 천장 등)은 바로 반영. 깨어날 때 읽는 값(인벤토리 기본 한도 · 리그 보상 서비스의 해금 순위 · 강화 카드 등급 분배)은 다음 실행부터
- 넣지 않은 것: 경기 시뮬 확률 상수(`StatBaseline` · `BatterOutcomeCalculator` 등)는 순수 C# 코어의 상수라 그대로 둔다 (A3 재측정 대상) · 경기 연출 속도(`GamePlaybackDriver`)
- 확인: 컴파일 · 인스펙터 캡처(목록 · 뽑기 · 리그 보상 · 리그 티어 · 시작 시그니쳐) · 에디터 플레이(세이브 백업 · 복원)로 새 게임 지급 · 한도 · 10회 뽑기 · 자동 편성 · 리그 시작 · 경기 1일 · 훈련/돌파/강화/분해/골글 비용이 설정 값 그대로

**시작 시그니쳐 3장 중 1장 고르기 (11-29, `feature/starting-signature`)**
- 흐름: 타이틀 → 팀 선택 → **시작 시그니쳐 화면**(`StartingSignatureScreen`, 그 팀 후보 카드 한 줄 · 누르면 테두리 + 나머지 흐리게 · 이름 · 포지션 · OVR 요약) → "이 카드로 시작" → 로비. 새 게임은 카드를 고른 순간에 만든다(`GameFlowManager.StartNewGame(팀, cardId)`). 후보가 하나도 없는 팀은 화면을 건너뛰고 카드 없이 시작
- 뒤로가기: 시작 시그니쳐 → 팀 선택(고르던 팀 유지) → 타이틀. ⚠️ 원래 팀 선택에서 뒤로가기를 누르면 게임 없이 로비로 갔다 — 함께 고침
- 표: `StartingSignatureEntry` 가 팀명 + `_cardIds`(후보 3칸, `StartingSignatureTable.CandidateSlotCount`). `GetCandidateCardIds` 는 빈 칸 · 중복을 빼고 칸 순서로 최대 3장. `GameFlowManager` 는 마스터에 없는 번호를 빼고(오류 로그), 후보가 아닌 카드로 시작하려 하면 거부
- 인스펙터 `StartingSignatureTableEditor`: 10팀 × 3칸(팀 색 띠 · 선수 사진 · 이름 · 연도 · 포지션 · OVR). 칸을 누르면 그 팀 시그니쳐만 OVR 높은 순(다른 칸에 든 카드는 빠짐), × 로 비움. 위쪽에 채운 칸 수 · 팀별 최고 OVR 차이. 경고: 없는 cardId · 시그니쳐 아님 · 다른 팀 · 같은 카드 두 칸 · 10팀에 없는 팀명
- `CardEntry` 에 연도 · 카드 종류 · OVR · 사진 키, `CardSearchDropdown` 에 팀 폴더 없는 한 줄 목록 옵션
- 프리팹: `StartingSignatureScreen` 새로 구움 · `TeamSelectScreen` 안내 문구 바꿔 다시 구움. 씬에 팀 선택 다음 순서로 배치
- 확인: 에디터 플레이(세이브 백업 · 복원)로 기아 후보 3장 → 3번째 선택 → 로비 · 인벤토리에 그 카드 1장, 뒤로가기 순서, 후보 없는 팀 바로 시작, 후보 아닌 카드 거부
- ✅ 작성자가 10팀 × 3장 입력 (A2) — 30장 모두 자기 팀 시그니쳐 · 없는 번호 · 중복 0. 팀별 최고 OVR 65 (기아) ~ 72 (KT · 키움), 차이 7

### 2-0. ✅ 최적화 계획 (세션 70 수립 · 기준선은 1-2-1 · PR #25 머지) (세션 70 수립 · 기준선은 1-2-1)

**모든 단계 공통 진행 방식**
1. Claude 가 What · How · Why 와 수정 코드를 제시 → **작성자가 직접 입력** → Claude 가 Read 로 검수 · 컴파일 확인
2. 단계가 끝날 때마다 개발 빌드로 폰 재측정 — 1-2-1 과 같은 순서 · 5분 이내 · 결과를 "후" 로 기록
3. 한 단계 = 한 커밋. 측정으로 효과가 확인되지 않으면 되돌린다
4. 순서는 **효과(실측 크기) ÷ 수고** 가 큰 것부터. 측정 전에 추측으로 고치지 않는다

| 단계 | 대상 (실측 근거) | 방법 | 확인 지표 |
|---|---|---|---|
| 0 | 정리 | Memory Profiler 패키지 · `.gitignore`(`/ProfilerCaptures/`) · 기준선 기록 커밋 | — |
| 1 | 🔴 폰트 엔진 518 → 805MB (최대 소비원, 글자가 늘수록 증가) | ✅ 완료 · `UiKoreanFont` Get Font Features 끔 → 폰 실측 **805 → 0.1MB** (아래 기록) · 영문 자간 이상 없음 | Font Engine 루트 크기 · 리그 후 증가량 |
| 2 | 🔴 카드 그림 장당 15.7MB 무압축 × 8~9장 상주 | ✅ ① 안 됨 확인 → ② 2048 캔버스 + 카드 칸 스프라이트 + ASTC 4×4 + 밉맵 · 홀로 uv 보정 → 폰 실측 **장당 15.7 → 5.3MB**, Texture2D −76MB (아래 기록) | Texture Memory · 그리드/상세 화질 |
| 3 | 🟠 URP 중간 버퍼(HDR 2장 · 깊이 · 2D 라이트) + 최종 복사 | ✅ HDR 끔 · 2D 렌더러 깊이/스텐실 끔 · Global Light 2D 삭제 → URP 렌더 텍스처 **35.9 → 0MB**, 로비 GPU 8.46 → 7.15ms (아래 기록) | GPU ms(로비 8ms) · RenderTexture 메모리 |
| 4 | 🔴 화면 첫 진입 372ms · 로비 복귀 53ms | ✅ 1차 · 계측(`BBM.*`) → 카드 폰트 커닝 끔 · 카드 칸 복제 · 카드 그림 · 첫 페이지 썸네일 · 로고 미리 읽기 · 썸네일 백그라운드 읽기 → 인벤토리 첫 진입 **620 → 195ms**. ✅ 2차 · 글자 미리 그리기 · 뽑기 무대 · 공개 카드 미리 만들기 → 인벤토리 **145ms** · 10회 뽑기 **324 → 41ms** (아래 기록). 진입 프레임 할당은 6단계에서 코드로 줄이고 7단계 폰 측정으로 확인 | 진입 프레임 최대 ms · 그 프레임 GC 할당 |
| 5 | 🟠 GPU 초과: 인벤토리 21% · 뽑기 공개 23% / 인벤토리 배치 215 · SetPass 123 | ✅ 사진 + 사진 뒤 그림자 한 장으로 합침(사진 칸이 카드 안으로 들어와 카드끼리 묶임) · 광택 띠 먼 곳 계산 생략 · 테두리 모양대로 자른 메시 · 뽑기 공개 무대 밑 가려진 로비 · 배경 끄기 → 인벤토리 배치 **214 → 68** · GPU 일량 −27%, 뽑기 공개 GPU 16.7ms 초과 **26 → 0%** · GPU 일량 −71% (아래 기록) | GPU 16.7ms 초과 비율 · 배치/SetPass |
| 6 | 2차 리팩토링 목록 147개 (1-1, 런타임 135 + 에디터 도구 12) | ✅ 전 파일 검수 완료 (#1~#42 작성자 입력 · #43~ Claude 직접) · **카드 칸 공용 풀** → 칸 **136 → 28** · 캔버스 Transform **7,051 → 3,703** · 강화/훈련/조합/분해/카드 선택 첫 진입 **26~37 → 8~22ms** (아래 기록). 핫패스 할당은 에디터에서 잴 수 없어 코드 분석으로 줄였고 7단계 폰 측정에서 확인 | 파일별 ✅ |
| 7 | 마무리 | ✅ 같은 순서로 최종 측정 · 전후 비교 표 · 출시 빌드 크기 (아래 기록) · PR #25 로 `develop` 머지 (11-29, `bda3e9e`) | — |

- 아직 못 잡은 순간(뽑기 누른 프레임 · 인벤토리/강화 첫 진입)은 4단계에서 `ProfilerMarker` 를 넣은 뒤 다시 잰다

**1단계 진행 기록 (세션 70)**
- 에디터 A/B(Get Font Features 켬 → 끔, 같은 플레이 경로): Font Engine Layout Tables 1,944.6 → 1,998.8MB 로 **차이 없음 → 무효 실험**. 폰트 엔진 메모리는 해제되지 않아 A 에서 쌓인 것이 같은 에디터 프로세스의 B 에 그대로 남았다. 네이티브 누적 메모리는 **새 프로세스(폰 앱 재시작)에서 비교**해야 한다
- 에디터 단독 시험 (임시 TMP 에셋 · `GetTotalAllocatedMemoryLong` 증감):
  - 기능 끔: 글자 100자 +1MB / 이사만루 기능 켬: 100자 +2.1MB
  - **Pretendard 기능 켬: 새 에셋에서 첫 기능 조회 때 약 +60MB**, 같은 에셋에 20자를 한 번에 넣으면 +0.1MB. 에셋을 지워도 메모리가 돌아오지 않는다
  - → Pretendard + Get Font Features 가 원인일 가능성이 높다 (폰 실측으로 확정 — 아래)
- ⚠️ 에디터 크래시: 에디터 스냅샷(각 1.8GB) 2개 분석 + 폰트 시험으로 에디터가 6.9GB 까지 찬 상태에서 `Unrecoverable D3D12 device error`(Present 중). 에디터 프로세스 스냅샷은 찍지도 분석하지도 않는다
- **폰 실측 (UiKoreanFont Get Font Features 끔 개발 빌드, 1-2-1 과 같은 순서 · 같은 분석 코드로 전후 6장 모두 다시 읽음)**

  | 스냅샷 | 폰트 엔진 켬 → 끔 | 네이티브 루트 합계 켬 → 끔 |
  |---|---|---|
  | ① 앱 시작 직후 로비 | 517.7 → **0.0MB** | 693.8 → 166.0MB |
  | ② 화면 순회 후 로비 | 575.2 → **0.1MB** | 760.5 → 179.0MB |
  | ③ 리그 경기 중 | 805.1 → **0.1MB** | 993.1 → 181.6MB |

  - 원인 확정: **Pretendard 의 Get Font Features**. 끄자 폰트 엔진이 사라지고, 새 글자가 계속 나오는 리그에서도 늘지 않는다. 남은 0.1MB 는 `CardFont`(이사만루, 기능 켬 · GPOS 2KB) 몫 → `CardFont` 는 그대로 둔다
  - 끈 대가: Pretendard 의 커닝(글자 쌍 간격 보정) · 합자를 실행 중에 쓰지 않는다. 한글은 영향이 거의 없고 영문 · 숫자 일부 쌍(AV, To 등) 간격이 미세하게 달라질 수 있다 → 눈 확인
  - ⚠️ 비교 한계: 켬 쪽 ① 은 앱이 이미 로비에 한동안 있던 상태에서 찍어 GameObject 4,722 / 2,144 · Texture2D 177 / 152 로 출발점이 달랐다. GameObject · 텍스처 차이는 폰트 설정 효과로 보지 않는다. 폰트 엔진은 끔 쪽이 모든 지점에서 0 이라 출발점 차이와 무관하게 확정
  - 새 APK 가 481 → 502MB 로 컸지만 압축 내용 합계는 480.51MB 로 같다. 늘어난 20.75MB 는 `libil2cpp.so` 크기와 같아 빌드 도구가 바뀐 파일을 덧붙이며 남긴 빈 공간으로 추정 (7단계 출시 빌드 크기 잴 때 클린 빌드로 확인)
  - 측정물: `ProfilerCaptures/fontOff_mem1~3*.snap`, 켬 쪽 APK 는 `Builds/Android/BaseBallManager_dev_fontOn.apk` 로 보관
  - 작성자 눈 확인: 영문 · 숫자 자간 이상 없음
  - 따라 정리: `UiFontAssetBuilder` 가 본문 폰트를 다시 만들 때도 `getFontFeatures = false` (메뉴를 다시 돌려도 켜지지 않게) · `UiFontProvider` 의 OS 폰트 대체 경로 삭제 (Pretendard 자산이 게임에 들어 있고, 모바일엔 그 OS 폰트도 없어 쓰이지 않던 코드 — 자산이 없으면 LogError + TMP 기본 폰트)
- 플레이테스트 반영: 카드 포지션 글자 104 → 120 (OVR 218 대비 0.48 → 0.55). 카드가 든 프리팹 7장 다시 구움 — fileID 를 빼고 비교해 포지션 글자 크기 · 칸 높이만 바뀐 것 확인, 내용 변화 없는 나머지 7장은 되돌림
- 효과 수치는 단계마다 실측으로 확정한다. 계획 단계의 기대치는 추정이다

**2단계 진행 기록 (세션 70) — 카드 그림 압축 (조건: 화질이 눈에 띄게 떨어지면 안 됨)**
- 원인 확인 (임시 폴더에서 같은 임포트 설정으로 시험, Android 대상): 1398×1957 + 밉맵 + ASTC 4×4 지정 → **RGBA32 로 풀림 (13.91MB)**. 4의 배수(1400×1960 · 1396×1956)여도 같음. 밉맵을 끄면 ASTC(2.62MB), 2048 정사각 캔버스면 밉맵을 켜도 ASTC(5.33MB)
- 안 쓴 방법: 밉맵 끔(그리드 150~330폭으로 줄일 때 무늬가 지글거림) · 1024 캔버스로 축소(장당 1.3MB 지만 QHD 폰 상세 화면에서 흐려질 수 있음)
- 화질 실측 (ASTC 4×4 Best 를 풀어 원본과 비교, 프리멀티플라이 RGB · 카드 칸만):

  | 그림 | 원본 크기 PSNR | 상세(700) 크기 | 그리드(350) 크기 | 최대 오차 (상위 0.1%) |
  |---|---|---|---|---|
  | 노멀 4성 배경 | 46.5dB | 51.8 | 57.0 | 23 (8) |
  | 시그 배경 | 49.5dB | 54.6 | 59.9 | 19 (6) |
  | 노멀 4성 전경 | 59.3dB | 64.2 | 68.7 | 35 (3.6) |
  | 카드 뒷면 | 59.4dB | 65.0 | 67.9 | 4 (1) |
  | 골글 장식 | 49.7dB | 53.7 | 57.0 | 51 (8.9) |

  오차가 가장 큰 지점을 3배 확대해도 원본과 구분 안 됨. 작성자 폰 화면 확인 완료
- 적용
  - 그림: 카드 큰 그림 12장(배경 5 · 전경 5 · 골글 장식 · 뒷면)을 2048×2048 캔버스 **왼쪽 아래에 원본 그대로**, 남는 오른쪽 · 위 칸은 가장자리 픽셀을 늘여 채움 (밉맵 가장자리에 빈 칸이 섞이지 않게). 카드 칸 픽셀은 원본과 완전히 같음 확인
  - `card_shape.py`: `POT_CANVAS` · `pad()` · `load_card()` · `save_pot()` — `apply()` 가 모양을 깎고 캔버스에 담는다(여러 번 돌려도 결과 같음). `render_gacha_art.py` 는 뒷면을 그린 뒤 `pad()`, `render_card_art.py` 는 기존대로 `apply()` 를 거친다
  - `CardArtImporter`: 원본이 2048 정사각이면 Multiple 모드 + 카드 칸 (0, 0, 1398, 1957) 스프라이트 하나 (Single 모드는 영역 지정을 무시함 — 시험 확인). `IsFullCardArt()` 공개
  - `MobileTextureFormatImporter`: 카드 큰 그림 → ASTC 4×4
  - `CardMaterials.GetHolo`: 홀로 결은 uv 로 그리므로 카드 칸이 캔버스 일부만 차지하는 비율만큼 `_HoloScale` 을 키움 (0.6, 0.35 → 0.88, 0.37). 카드 칸이 (0, 0) 에서 시작해 결의 위상도 같다
  - 프리팹 · 씬에 카드 그림 직접 참조 없음 (12장 GUID 검색 0건) → 다시 굽기 불필요. 불러오기(`Resources.Load<Sprite>`)도 그대로 동작
- 폰 실측 (같은 세이브 · 같은 순서, 폰트 끔 빌드와 비교, 같은 분석 코드)

  | 스냅샷 | 카드 그림 (상주 장수) | Texture2D 합계 |
  |---|---|---|
  | ① 앱 시작 직후 로비 | 0장 (아직 안 불림) | 68.9 → 68.9MB |
  | ② 화면 순회 후 로비 | 7장 109.9 → **37.3MB** | 208.1 → **135.6MB** (−72.5) |
  | ③ 리그 경기 중 | 7장 109.9 → **37.3MB** | 249.0 → **173.4MB** (−75.6) |

  - 장당 15.7 → 5.33MB (−66%). 스냅샷은 텍스처를 CPU 칸과 GPU 칸에 같은 크기로 함께 적는데, 실제로 두 벌인지는 확인하지 못해 한쪽만 셌다
  - APK 안 내용 합계 480.51 → 451.88MB (−28.6MB)
  - 측정물: `ProfilerCaptures/astc_mem1~3*.snap`, 전후 화면 `ProfilerCaptures/cmp_{before,after}_*.png`
- ⚠️ 폰 세이브가 측정 사이에 작성자 플레이로 바뀌어 있었다 → 현재 세이브를 새로 백업(`phone_save_backup2`)하고, 측정은 이전 측정과 같은 세이브로 한 뒤 현재 세이브로 되돌림 (md5 일치)

**3단계 진행 기록 (세션 70) — URP 렌더 설정**
- 진단: UI 는 전부 Screen Space Overlay 캔버스. 뽑기 빛 알갱이는 UIParticle(UI 메시), 팝업 블러는 화면 캡처(`ScreenBlur`), 입체 엠블럼은 자체 렌더 텍스처(`TeamEmblemTokenView`) → **카메라가 그리는 것은 배경색 지우기뿐**. 그런데 매 프레임 `Light2D Pass` → `Renderer2D Pass`(HDR 중간 버퍼) → `BlitFinalToBackBuffer`(화면 복사) → `DrawScreenSpaceUI` 순으로 돌았다. UI 는 화면 복사 **뒤에** 화면 버퍼에 그리므로 HDR 은 UI 색에 관여하지 않는다
- 에디터 시험 (플레이 중 URP 가 만든 렌더 텍스처): 원래 4장(HDR 중간 A · B, 깊이, 2D 라이트) → HDR · 깊이/스텐실 끔 → 라이트 1장 → Global Light 2D 까지 없앰 → **0장**. 같은 로비를 두 설정으로 찍어 비교: 다른 곳은 움직이는 입체 엠블럼 칸뿐(같은 설정끼리 시각만 달라도 같은 만큼 다름), 나머지 화면은 완전히 같다
- 적용 (설정 3개, 코드 변경 없음): `UniversalRP.asset` HDR 끔 · `Renderer2D.asset` Depth/Stencil Buffer 끔 · `GameScene`(당시 `SampleScene`) 의 Global Light 2D 오브젝트 삭제
  - UI 마스크(로비 타일 · 뽑기 배너 · 타이틀 엠블럼 등 `Mask`)는 화면 버퍼의 스텐실을 쓴다. Android `disableDepthAndStencilBuffers` 꺼짐 확인, 폰에서 타이틀 · 로비 · 뽑기 배너 정상
  - 씬 · 렌더러 파일은 Unity 가 저장할 때 섞인 무관한 변경(스크립트 기본값 필드 4개 · 프리팹 위치 덮어쓰기 1개 · 이 URP 버전이 안 쓰는 셰이더 참조 제거)을 빼고, 원본에서 조명 오브젝트 85줄 삭제 · 플래그 한 줄만 바꿔 다시 만들었다
  - ⚠️ 나중에 월드에 Sprite-Lit 재질 스프라이트를 쓰면 조명이 없어 까맣게 나온다 → 그때 Global Light 2D 를 다시 둔다
- 폰 실측 (같은 세이브 · 같은 순서, 2단계 빌드 → 3단계 빌드)

  | 화면 | GPU 평균 (p95) 전 → 후 | 16.7ms 넘은 프레임 | 배치 / SetPass |
  |---|---|---|---|
  | 로비 | 8.46 (8.95) → **7.15 (8.04)** | 0 → 0 | 58 / 51 → 57 / 50 |
  | 인벤토리 | 11.48 (17.47) → 11.79 (16.13) | 116/381 → 10/400 | 215 / 123 → 214 / 122 |
  | 뽑기 공개(10장) | 12.22 (21.2) → 12.50 (19.8) | 84/377 → 88/353 | 116 / 50 → 113 / 49 |
  | 리그 경기 | (0단계 기준선 8.0) → 6.60 | 0 | 44 / 31 → 43 / 30 |

  | 스냅샷 | RenderTexture 전 → 후 | 네이티브 합계 |
  |---|---|---|
  | ① 로비 | 42.1 → **6.2MB** (남은 것은 입체 엠블럼) | 166.0 → 164.2MB |
  | ② 화면 순회 후 | 42.1 → **6.2MB** | 179.0 → 174.0MB |
  | ③ 리그 경기 | 35.9 → **0.0MB** | 181.6 → 176.6MB |

  - 해석: 빠진 일은 매 프레임 고정 비용(라이트 패스 · HDR 지우기 · 화면 전체 복사)이다. 가벼운 화면(로비)에선 −1.3ms 로 드러나고, 무거운 화면(인벤토리 · 뽑기 공개)은 평균이 측정 오차 안이다 — 모바일 GPU 는 부하에 따라 클럭을 바꿔서(DVFS) 한 번 측정으로 1ms 미만 차이는 단정할 수 없다. 인벤토리의 16.7ms 초과가 116 → 10 으로 줄었지만 한 번 측정이라 효과로 단정하지 않는다. 무거운 두 화면의 병목은 UI 겹침 · 배치 → 5단계
  - 측정 중 한 번 뒤로 가기가 안 먹어 인벤토리 안을 잰 회차가 있었다 → 버리고 화면을 캡처로 확인하며 다시 잼 (표는 다시 잰 값)
  - 측정물: `ProfilerCaptures/urp_mem1~3*.snap`

**4단계 진행 기록 (세션 70) — 화면 첫 진입 멈춤 (1차)**
- 방법: 폰 개발 빌드 · 같은 세이브 · 앱 새로 시작 후 화면마다 첫 진입 직후 버퍼를 훑어 가장 긴 프레임 하나를 골라, 그 프레임의 자기 시간을 "가장 가까운 내 계측 구간 또는 스크립트 콜백" 별로 묶어 봤다. 내 코드에 `ProfilerMarker` 를 달아(아래) C# 시간을 쪼갰다
- 수정 전 원인 (3단계 빌드, 인벤토리 첫 진입 620ms): 파일 읽기 215(카드 그림 ~95 + 썸네일 ~120) · **카드 폰트 커닝 조회 78**(`FontEngine.GetPairAdjustmentRecords`) · 카드 칸 코드 조립 ~100(`AddComponent` · `TransformChangeSystem`) · C# 48 · 새 글자 그리기 28. 로비로 갈 때 썸네일을 모두 내리므로 두 번째 진입도 썸네일 76ms
- 적용
  - 4-1 `CardFont` Get Font Features 끔 — 이사만루 커닝 표 505쌍은 영문 쌍 · 공백뿐이고 숫자 · 한글 · 포지션(SP · 2B …) 쌍이 없다(fontTools 로 확인, 'OVR' 의 OV 만 1.5% 차이) → 보이는 변화 없음. `UiFontAssetBuilder` 도 끔으로 만든다
  - 4-2 `CardScreenPreloader`(신규): 로비를 띄운 **뒤** 보유 카드 등급의 카드 그림 · 팀 로고 · 첫 페이지(28장) 썸네일을 백그라운드로 읽는다(`UiSprites.PreloadAsync` · `PlayerPhotoProvider.PreloadThumb`). 처음엔 로비를 띄우기 전에 걸었더니 로비가 그 자리에서 읽는 그림이 읽기 잠금을 기다려 이어하기가 115 → 145ms 로 나빠졌다(`Loading.LockPersistentManager`) → 순서를 바꿔 해결
  - 4-3 썸네일 백그라운드 읽기: `PlayerPhotoProvider.RequestThumb` — 있으면 바로, 없으면 null 을 주고 다 읽히면 콜백. `CardView` · `PlayerFaceView` 가 받아 끼운다(그 사이 다른 카드로 바뀌었으면 버림). 같은 사진을 여러 칸이 기다려도 읽기는 한 번. 첫 페이지는 미리 읽혀 있어 열자마자 28칸 모두 사진이 붙는다(에디터 확인). 스크롤해 처음 보는 줄은 사진이 잠깐 늦게 뜰 수 있다(대신 스크롤 끊김 없음)
  - 4-4 카드 칸 복제: `CardCellView` 는 첫 칸만 코드로 조립해 캔버스 밖 꺼진 노드에 원본으로 두고 나머지는 `Instantiate`. 버튼 핸들러는 복제본이 켜질 때 `BindEvents` 로 다시 건다(28칸 모두 리스너 1개 확인)
  - 4-5 계측 이름: `BBM.Show.<화면>` · `BBM.Screen.Activate` · `BBM.Screen.OnShown` · `BBM.Grid.SetCards/MakeInfos/CreateCells/BindCell` · `BBM.Card.SetCard` · `BBM.Sprite.Load` · `BBM.Photo.LoadThumb/LoadFull` (출시 빌드에선 비활성)
- 폰 실측 (가장 긴 프레임)

  | 순간 | 3단계 빌드 | 4단계 |
  |---|---|---|
  | 이어하기 → 로비 | 115ms | 114ms |
  | 인벤토리 첫 진입 | 620ms | **195ms** |
  | 인벤토리 두 번째 진입 | 143ms | **43ms** |
  | 강화 첫 진입 | 315ms | **98ms** |
  | 훈련 첫 진입 | 295ms | **93ms** |
  | 10회 뽑기 누름 | 324ms | **240ms** |
  | 경기 준비 진입 | 170ms | **99ms** |
  | 로비 복귀 | 21ms | 32ms (자동 저장 포함, 문제 아님) |

  - 로비에서 백그라운드 미리 읽기가 도는 약 27초 동안 33ms 넘는 프레임은 이어하기 순간 1개뿐 — 미리 읽기 자체는 멈춤을 만들지 않았다
  - 메모리: 카드 그림 · 첫 페이지 썸네일 · 로고가 카드 화면에 들어가기 전(로비)부터 올라온다. 카드 화면 안의 최대치는 그대로
- 남은 원인 (다음 차례 후보)
  - 인벤토리 첫 진입 195ms = 칸 복제 41 · 카드 채우기 49 · **새 글자 그리기 · 글자 메시 ~60**(`GlyphRasterizer` · `TryAddCharacter` · `SetArraySizes`) — 자주 쓰는 글자를 로비에서 미리 아틀라스에 넣는 방법 검토
  - 10회 뽑기 240ms = 공개 카드 10장 코드 조립(`AddComponent` 31 · `TransformChangeSystem` 19) · 연출 그림 읽기 43 · 카드 그림 31 — 공개 카드도 복제 · 연출 그림 미리 읽기
  - 진입 프레임마다 GC 할당 2~3MB (GC.Collect 는 3ms 수준으로 줄었다) → 6단계 리팩토링 때 핫패스 할당과 함께
- ⚠️ 관찰: 인벤토리에서 **첫 뒤로 가기가 무시**되는 회차가 4번 중 3번 있었다. 화면 쪽 `HandleBack` 은 열린 창이 없으면 false 라 원인이 아니고, 첫 키 입력 때 입력 장치가 등록되는 프레임(`NotifyDeviceDiscovered`)과 겹치는 것으로 추정. adb 로 넣은 키(누름 · 뗌이 거의 동시)에서만 봤다 → 실제 손가락으로 재현되는지 확인 필요

**4단계 진행 기록 (세션 70) — 화면 첫 진입 멈춤 (2차)**
- 원리: 한 프레임에 몰리던 일을 사용자가 보고만 있는 시간(로비 · 뽑기 배너)에 **프레임마다 조금씩** 나눈다. 그 일에 필요한 그림은 먼저 백그라운드로 다 읽어 두어 나눈 프레임에도 파일 읽기가 없게 한다
- 2-1 뽑기 공개 미리 만들기: `GachaScreen` 이 배너를 띄우면 코루틴(`PrewarmStage`)으로 ① 무대 텍스처 3장 · 머티리얼(`GachaRevealStage.PreloadAssets`) ② 공개 카드 그림 · 플립북(`GachaRevealCard.PreloadAssets`)을 백그라운드로 읽고 ③ 무대(`EnsureStage`)와 공개 카드 11장(`GachaRevealView.PrewarmNext`, 한 프레임에 한 장, 만든 즉시 숨김)을 만든다. 배너를 떠나면 멈춘다. 중간에 뽑으면 기존처럼 남은 카드를 그 자리에서 만든다
  - 처음엔 무대 그림을 빠뜨려 배너에서 무대 만드는 프레임이 75ms 였다 → ①을 더해 34ms 이하로
- 2-2 글자 미리 그리기: `CardTextWarmer`(신규) — 로비를 띄운 다음 프레임부터 보유 카드 이름 글자 + 숫자 · 포지션 · 연도 글자를 카드 폰트 → 본문 폰트 순으로 한 프레임 16자씩 `TryAddCharacters`. 세션당 한 번. 로비에서 한 프레임 CPU 약 2ms (에디터: 카드 폰트 0 → 171자 · 아틀라스 2장, 본문 19 → 200자)
- `UiSprites.PreloadAsync` 는 새로 읽기 시작한 요청을 돌려준다(코루틴이 기다릴 수 있게)
- 폰 실측 (가장 긴 프레임)

  | 순간 | 4단계 전 | 1차 | 2차 |
  |---|---|---|---|
  | 인벤토리 첫 진입 | 620ms | 195 | **145ms** (글자 그리기 사라짐) |
  | 10회 뽑기 누름 | 324ms | 240 | **41ms** |
  | 경기 준비 진입 | 170ms | 99 | **54ms** (남은 글자 8ms 는 상대 팀 이름) |
  | 뽑기 배너 진입 | 77ms | — | 67ms (배너 큰 카드 원본 사진 17) · 이후 미리 만들기 프레임 34ms 이하 |
  | 카드 10장 뒤집기 | 41ms | — | 32ms (33ms 넘는 프레임 없음) |
  | 이어하기 → 로비 | 115ms | 114 | 144 · 157ms (두 번 잼) — 로비 자체 · 첫 터치 입력 장치 등록이 회차마다 달라 흔들림. 글자 미리 그리기 첫 묶음 3ms 가 같은 프레임에 들어가 있어 한 프레임 뒤로 미룸(측정 후 수정 · 재측정 안 함) |

- 남은 것: 인벤토리 첫 진입 145ms = 칸 복제 43 · 카드 채우기 48 · 글자 메시 ~18. 진입 프레임마다 GC 할당 1~3MB → 6단계 리팩토링 때 함께

**5단계 진행 기록 (세션 70) — UI 겹침 · 배치**
- 측정 방법: 이 폰 GPU 는 일이 줄면 클럭을 내려(DVFS, 대부분 최저 130MHz) **GPU ms 는 일의 양을 못 보여 준다** → GPU 일량 = `/sys/kernel/gpu/gpu_busy`(%) × `gpu_clock`(MHz) 를 0.2초 × 24회 평균. 레이어 묶음을 하나씩 끄는 임시 코드(F1, 측정 후 삭제)로 묶음별 몫을 나눴다. 세 번 이상 재서 중앙값
- 진단 (인벤토리 28장, 5단계 전 빌드): 배치 213 (끊긴 이유: 머티리얼 다름 120 · 텍스처 다름 90), 칠한 면적 화면 약 5.7장분, GPU 일량 131. 끄면 내려가는 값: 사진 뒤 그림자(PhotoBack) 131 → 82 · 사진 → 92 · 광택 → 99 · 카드 바탕/테두리/공용 배경 → 108~111 · 붓질 → 121 · 글자 → 126
- 적용
  - 5-1 사진 + 사진 뒤 그림자 · 빛 번짐 한 장으로: `CardPhoto.shader` 가 카드 전체 칸에 깔려 `_PhotoRect` 로 사진을 찾아 그리고, 사진이 불투명하지 않은 곳에서만 그림자 · 빛 번짐(흐린 알파 4탭 × 2)을 계산한다(`UNITY_BRANCH`). 두 장을 차례로 섞는 것과 같은 식(프리멀티플라이 합성) — 두 장 방식과 PSNR 59.8~63.3dB, 최대 차 2~3단계. `CardPhotoBack` 셰이더 · 머티리얼 · `CardMaterials.GetPhotoBack` · `CardView._photoBack` 삭제, 카드 든 프리팹 7장 다시 구움
  - 5-1 덤 — **배치 214 → 68**: 예전 사진 칸은 카드보다 좌우 57 · 아래 119(원본 픽셀) 커서 옆 카드 칸과 겹쳤다. UGUI 는 겹친 요소 뒤 층을 다른 카드와 한 번에 묶지 못해 카드마다 따로 그렸다. 사진 층이 카드 칸 안으로 들어오자 28장의 같은 층(바탕 · 테두리 · 글자 · 광택 …)이 한 번에 묶였다. 에디터에서 사진 칸만 예전 크기로 되돌리면 68 → 160 · SetPass 21 → 80 으로 돌아가 원인 확인
  - 5-2 광택: 띠에서 폭의 8배 넘게 떨어진 픽셀은 계산을 끝낸다 (검은 바탕에서도 0.2/255 미만이라 보이는 차이 없음)
  - 5-3 카드 테두리(`card_fg_*`): 카드 칸의 29% 만 칠하는 그림인데 사각형 전체를 칠했다 → `CardArtImporter` 가 테두리만 Tight 메시 + 여유 32px, `CardView` 테두리 `useSpriteMesh`. 메시 정점 13 · 카드 칸의 31.4% · 알파 있는 픽셀 누락 0 (5장 모두 삼각형 포함 판정으로 확인). 여유 16 이면 밉맵 4단계(1/16 크기)에서 번진 알파가 최대 25/255 잘려 에디터 작은 화면에서 안쪽 가장자리 1~2단계 차이가 보였다 → 32 로 올려 1/255
  - 5-4 뽑기 공개 무대 밑 그리지 않기: 무대 바탕(RGB, 완전 불투명)이 화면 전체를 덮는데 그 밑의 공용 배경 2장 · 뽑기 배너(큰 카드 3장) · 버튼이 매 프레임 칠해지고 있었다(칠한 면적 10.2장분 중 6.2장분이 가려진 곳). 무대가 열리는 동안 `GachaRevealStage` 가 켜져 있던 로비 요소를 끄고(닫을 때 그것만 되돌림), `AppFlowController` 가 알림을 받아 `AppBackdrop.SetVisible(false)`. 무대 맨 아래 색판(InputBlocker, 바탕에 완전히 덮임)은 지우고 바탕 그림이 입력을 막는다 → 칠한 면적 **10.2 → 3.0장분**. 카드 상세는 뽑기 화면 위 overlay 라 무대가 그대로 열려 있어 영향 없음
- 폰 실측 (같은 세이브 · 같은 순서)

  | 화면 | GPU 일량 (중앙값) | GPU 16.7ms 초과 | 배치 / SetPass |
  |---|---|---|---|
  | 인벤토리 | 131 → 104 (5-1 · 5-2) → **95** (5-3) | 3단계 10/400 → **0/400** · 평균 12.6 / p95 13.1 / 최대 14.3ms | 214 / 122 → **68 / 21** |
  | 뽑기 공개 (10장 뒤집기 전후 약 33초, 전 = 5-3 빌드) | 다 뒤집은 화면 138~150 → **40~43** | 26% (3단계 25%) → **0%** · 평균 11.8 → 5.0 / p95 18.2 → 5.6ms | 평균 102 / 51 → **37 / 19** (최대 138 → 71) |

  - 인벤토리 묶음별 몫 (끄면 내려가는 양): 사진 층 약 42 (전: 그림자 49 + 사진 39) · 광택 약 20 (전 32) · 테두리 약 6 (전 15~20) · 카드 바탕 10 · 붓질 8 · 공용 배경 7 · 글자 0 근처. 몫은 클럭 변화 때문에 정확히 더해지지 않는다 — 크기 비교용
  - 인벤토리 GPU ms 평균이 3단계(11.8)보다 높게 나온 것은 일이 줄어 클럭이 더 내려갔기 때문이다(그래서 일량으로 비교). 이 폰은 5단계 전에도 인벤토리 60fps 를 대체로 지켰으므로 효과는 주로 **배터리 · 발열 · 더 느린 폰의 여유**로 나타난다. 뽑기 공개는 실제로 16.7ms 를 넘던 프레임이 사라졌다
  - 무대를 여닫는 프레임: 10회 뽑기 누른 프레임은 메인 스레드 일 18.5ms (로비 끄기 Image · TMP `OnDisable` 약 1.6ms 포함), 그 뒤 13초 동안 가장 긴 프레임 28ms (4단계 측정 41ms). 확인 누른 프레임 32.5ms 중 로비 다시 켜기 약 6~7ms(`ActivateAwakeRecursively` 4.7 등) — 한 번뿐인 전환 프레임이라 둠
- 남은 후보 (안 함): 공용 배경 두 장을 렌더 텍스처 한 장으로 합치기(배경 몫 7~8 정도에 화면 크기 RT 약 10MB · 기기 컨텍스트 손실 처리 필요 — 3단계에서 RT 를 없앤 방향과 반대) · 광택을 CPU 에서 지나가는 카드만 켜기(화면 y 규약 위험 · 켜고 끌 때 캔버스 재배치)

**6단계 진행 기록 (세션 70) — 2차 리팩토링 · 카드 칸 공용 풀**
- 1-1 목록 147개 전부 검수 (파일별 결과는 1-1 표). #1~#42 는 작성자가 diff 를 입력, #43 부터 Claude 가 수정 · 컴파일 · 프리팹 다시 굽기 · 플레이 확인까지 직접
- 새 공용 파일: `UI/Core/NumberTexts`(정수 0~999 문자열 캐시) · `UI/Core/CurrencyIcons`(재화 아이콘 경로) · `UI/Core/WipeReveal`(닦아 내기 셰이더 속성 ID · 트윈) · `League/LeagueTeams`(구단 이름 10개) · `UI/Widgets/CardCellPool`(카드 칸 공용 풀)
- 플레이로 확인한 버그 수정: 같은 프레임 토스트 2개가 40px 어긋남 · 새 토스트가 앞 토스트 페이드에 숨음 · 시즌 보상 토스트를 "다음 리그" 토스트가 덮음 · 경기 후 탭/스크롤이 다음 경기에 남음 · 카드 상세를 다시 열면 뒷면 안내 문구가 남음 · 우승 연출이 앱 실행당 한 번만 나옴 · 파티클 풀 재사용 때 옛 트윈이 새 파티클을 숨김 · 보상 팝업이 닫히는 중 다시 열면 새 팝업이 닫힘 · 타율/승률/게임차/뽑기 기록 시각이 기기 언어에 따라 소수점이 쉼표로 바뀜
- 할당 줄이기 (에디터는 `GCMode` 미지원 · `GetAllocatedBytesForCurrentThread` 0 · 프레임당 ~220KB 잡음이라 코드 분석으로만): 메서드 그룹 대리자 캐시 · `IReadOnlyList` foreach → 인덱스 루프 · 정수 문자열 캐시 · `Shader.PropertyToID` · 뽑기 대표 카드 후보 캐시. 재 본 것만: AI 카드 정보 호출당 48B → 0B
- GameObject: 라인업 카드 뒷면 안 만들기 → 라인업 Transform 1,539 → 839 · 중계 줄 칸 재사용 → 700 → 224
- **카드 칸 공용 풀**: 카드 목록 6곳은 한 번에 하나만 보인다. `CardGridView` 가 칸을 `CardCellPool` 에서 빌리고 `OnDisable` 에 돌려준다. 빌릴 때 누름 · 길게 누름 · 체크 방식을 그 목록 것으로 다시 맞춘다
  - 확인: 조합에서 쓰던 칸(체크 흐림)이 인벤토리로 옮겨 가면 체크가 안 보임 · 인벤토리 칸 누르면 맞는 카드 상세가 열림 · 목록 사이를 오가도 칸 수가 늘지 않음
  - 에디터 실측 (같은 세이브, 로비 → 인벤토리 · 강화 · 훈련 · 조합 · 분해 → 라인업 카드 선택 → 로비)

    | 지표 | 전 | 후 |
    |---|---|---|
    | 캔버스 아래 카드 칸 | 136 | **28** |
    | 캔버스 Transform | 7,051 | **3,703** |
    | 첫 진입 ms (인벤토리 · 강화 · 훈련 · 조합 · 분해 · 카드 선택) | 72 · 37 · 26 · 30 · 27 · 34 | **64 · 22 · 8 · 12 · 10 · 12** |

- 7단계로 넘기는 것: ⚠️ 출시 빌드 전 `GameFlowManager` 씬 값(테스트 재화 999,999 · 튜토리얼 뽑기권 500 / 시그 200) · 로비 `TeamEmblemTokenView` 가 1024² 렌더 텍스처를 매 프레임 다시 그림(측정 후 판단) · 리그 진행 핫패스 할당 · 진입 프레임 GC 할당은 폰에서 다시 잰다

**7단계 진행 기록 (11-29) — 최종 측정 · 전후 비교**
- 조건: 개발 빌드 `BaseBallManager_dev_s6.apk`(6단계까지 전부 반영) · 기준선과 같은 세이브(`phone_save_backup`) · 앱 새로 시작 → 로비 → 인벤토리 · 강화 · 훈련 → 뽑기 10회 → 로비 → 리그 경기 20초. 프레임 데이터는 1-2-1 과 같은 방법(`GetRawFrameDataView`), 튄 프레임은 `frameTimeMs` 최대 프레임의 자기 시간
- ⚠️ 메모리 스냅샷은 이번 세션 권한 검사에서 막혀 찍지 못했다 → 메모리는 프로파일러 카운터(Total Used · Texture · Game Object Count · GC Used)로 비교. 기준선 GameObject 는 스냅샷 값이라 재는 방법이 다르다
- 화면별 (가만히 있을 때, 16.7ms 넘는 프레임은 60fps 상한 근처 흔들림이라 33.3ms 초과로 본다 — 모든 화면 0)

  | 화면 | CPU 메인 평균 | GPU ms 평균 | 배치 / SetPass |
  |---|---|---|---|
  | 로비 | 6.6 → **4.8** | 8.0~8.4 → **7.0** (p95 7.5) | 47~58 / 30 → 57 / 50 |
  | 인벤토리 | 7.5 → **6.3** | 11.5 → 12.6 (클럭이 내려가 ms 로는 비교 불가 — 일량은 5단계 131 → 95) | **215 / 123 → 68 / 21** |
  | 강화 | — | — | 177 / — → **66 / 22** |
  | 뽑기 공개 (10장 뒤집기) | 7.8 → **5.6** | 12.3 (16.7ms 초과 23%) → **5.3** (p95 6.2) | 최대 181 / 97 → 최대 91 / 53 |
  | 리그 경기 관전 | 7.3 → **5.4** | 8.0 → **6.3** | 44 / 31 → 45 / 29 |

- 순간 멈춤 (그 순간 가장 긴 프레임)

  | 순간 | 기준선 (1-2-1 · 4단계 전) | 4단계 후 | **최종** | 최종 그 프레임 GC |
  |---|---|---|---|---|
  | 인벤토리 첫 진입 | 620ms | 145ms | **79.8ms** | 2.75MB (칸 28개 처음 만들기 1.24MB · TMP Awake 0.44MB — 앱 실행당 한 번) |
  | 강화 첫 진입 | 315ms | 98ms | **44.0ms** | 135KB (칸을 풀에서 빌림 — 만들기 없음) |
  | 훈련 첫 진입 | 372ms | 93ms | **38.7ms** | 110KB (기준선 2.3MB) |
  | 뽑기 배너 진입 | 58~77ms | 67ms | **46.6ms** | 361KB (미리 만들기 코루틴 첫 프레임 17.6ms) |
  | 10회 뽑기 누름 | 324ms | 41ms | **46.4ms** | 252KB (같은 수준) |
  | 로비 복귀 | 29~71ms | 32ms | CPU 최대 **19~24ms** | 약 200KB / 6프레임 (자동 저장) |
  | 리그 화면 진입 | — | — | 44.3ms | 823KB (새 한글 글자 그리기 13ms) |
  | 경기 준비 진입 | — | — | 42.6ms | 1.2MB |

- 메모리 · GameObject (카운터)

  | 시점 | Total Used | Texture | GameObject | GC Used |
  |---|---|---|---|---|
  | 앱 시작 직후 로비 | — → **383MB** | **159MB** | 2,354 (기준선 스냅샷 4,722) | 13MB |
  | 화면 순회 후 로비 | 1.05~1.06GB → **412MB** | 177MB | 3,875 (기준선 7,733) | 18MB |
  | 리그 경기 중 | 1.37GB → **440MB** | 201MB | 3,878 (기준선 8,078) | 20MB |

  - 칸 공용 풀 효과: 인벤토리 → 강화 → 훈련을 돌아도 GameObject 3,259 → 3,264 → 3,269 (목록마다 칸을 새로 만들지 않는다). 경기 20초 동안 3,875 → 3,878
- 경기 중 할당: 기준선 15초 615KB → 이번 21.6초 556KB(15초 환산 약 386KB). 1.2초마다 20~46KB 가 나오다가 0~12KB 로 줄어든다 — 중계 줄 칸을 처음 켤 때의 TMP `Awake`(141KB) · 글자 배열 늘리기(`TMP.SetArraySizes` 138KB)라 칸이 다 돌고 나면 사라지는 준비 비용. 경기 진행 C# 자체 할당은 사건당 약 1.2KB (중계 문장)
- 로비 엠블럼 토큰(`TeamEmblemTokenView`, 1024² 렌더 텍스처를 매 프레임 다시 그림): 로비 GPU 일량 51~54 (인벤토리 95) · GPU 평균 7.0 / p95 7.5ms · 33.3ms 넘는 프레임 0 → **여유가 충분해 손대지 않는다**. 로비 SetPass 가 기준선 30 → 50 으로 늘었지만 CPU 4.8ms · GPU 7.0ms 라 원인 추적은 하지 않았다
- 출시 빌드 크기 (클린 빌드 `BaseBallManager_release_s7.apk`, 11-15 출시 빌드와 비교)

  | 항목 | 11-15 | 11-29 |
  |---|---|---|
  | APK 파일 | 421.4MB | **404.6MB** (−16.8) |
  | Resources 분할 파일 (사진 · 썸네일 · 카드 그림) | 1,079개 381.0MB (압축 전 821MB) | 1,091개 361.5MB (압축 전 746MB) |
  | 네이티브 라이브러리 (`libil2cpp` · `libunity` 등) | 27.1MB | 27.1MB |
  | 씬 · 공유 에셋 | 3.8MB (압축 전 42.4MB) | 3.2MB (압축 전 31.0MB) |

  - APK 의 89% 가 선수 사진 · 썸네일이다. 실제 사진은 배포할 수 없으므로 공개 빌드 크기는 사진을 바꿀 때 다시 정해진다
  - 개발 빌드가 502MB 로 컸던 것(5단계)은 증분 빌드가 남긴 빈 공간 — 클린 출시 빌드는 파일 크기와 압축 내용 합계 차이가 정상 범위
- ⚠️ 출시 전 확인할 값 (작성자 결정, 손대지 않음): `게임 설정 > 새 게임 지급` — 일반 뽑기권 100 · 시그 뽑기권 50 · 포인트 20,000 · 골드 · 골글 포인트 · 육성 재료 0 (0 이면 안 줌). 작성자가 11-30 에 테스트용 999,999 에서 이 값으로 바꿨다 (훈련 · 돌파 · 분해 · 인벤토리 · 리그 보상 수치도 함께, 씬에 저장됨 — 12-23 확인)

### 2-0-A. 🔜 다음 세션 시작점 (세션 54 종료 시점)

**브랜치 `feature/game-ui` · 워킹 트리 깨끗 · 커밋 5개 (develop 기준)**
`dc10ad6` 세로 고정 → `e2a3adc` 디자인 v1 → `d27070b` 경기 UI → `5f5d7ec` 실제 로고 방침 →
`04fa7f0` UI 전체 19화면 → `ce5f874` 연출

#### ① 가장 먼저 — Unity ▶ 로 눈으로 확인 (작성자)

Claude 세션에는 Unity MCP가 없어 **화면을 본 검증만 빠져 있다.** 로직·컴파일·데이터 경로는 PASS 101/0.

1. Unity를 연다 → `Assets/Resources/UI` · `Assets/TextMesh Pro` · `Assets/Resources/UI/Fx` 임포트가 돌아간다
2. `Assets/Scenes/GameScene` 에서 ▶ — 루트 `UI` 오브젝트(`GameUiBootstrap`)가 캔버스를 만든다
3. 정상 콘솔 로그: `'맑은 고딕' 폰트로 UI 글자를 그립니다` / `'UI/Team/logo_기아' 스프라이트를 찾지 못했습니다`(로고 미납품)
4. 순회: 타이틀 → 새 게임 → 팀 선택 → 로비 → **빠른 시작** → 리그 입장 → 경기 전 → 경기 중(관전) → 경기 후 → 로비
5. 어긋난 좌표·과한 연출을 적어서 알려주면 수치만 고친다 (연출 세기는 `UiParticleSettings.Get` 프리셋)

#### ② 🔒 작성자 작업 3가지 + 보유분 1가지

| 넣을 곳 | 없을 때 |
|---|---|
| `Assets/Resources/UI/Team/logo_<팀명>.png` 10종 | 팀 컬러 + 이니셜로 대체 |
| `Assets/Resources/Data/*.csv` 시그·골글 추가 | 시그 뽑기 빈 결과 · 골글 제작 실패 유지 |
| `PhotoPipeline/input/{이름_팀}.jpg` 원본 590장 → `build_photos.py --install` (2-0-G) | 카드의 사진 자리만 빔 |
| `Assets/Resources/UI/Card/card_base_normal` · `_signature` · `_goldenglove` (보유분) | 팀색 반투명 패널 |

#### ③ 그다음 코드 작업 후보 (우선순위 순)

1. **화면 좌표 보정** — ①의 피드백 반영. 가장 먼저 올 작업
2. **A3 `StatBaseline` 재측정** — CSV 시그·골글이 들어오면 `Tools/BaseBallManager/StatBaseline 드리프트 측정` 실행 후 상수 조정 (2-1)
3. **로드맵 11 튜토리얼** — 새 게임 직후 안내 흐름. 현재는 토스트 1줄뿐
4. 가을야구 사다리 대진표 그래픽 · 인벤토리 정렬/일괄 분해 (요청서 2장의 디자인 요청 목록)

#### ④ 검증 하니스 복구

스크래치패드는 세션마다 새로 만들어지므로 하니스를 복사해 와야 한다. 3-3 참고.
`UnityShim.cs` + `UnityUiShim.cs` + `harness.csproj` + `apicheck/` + `Program.cs~Program3.cs` 구성이고,
`dotnet build` → `dotnet run -c Release` 로 PASS 101 / FAIL 0 이 나와야 한다.

---

### 2-0-B. 🔬 Unity MCP 실행 QA (세션 55)

**Unity MCP가 붙었다.** 이제 Claude가 ▶ 실행 · 콘솔 · 스크린샷 · 메뉴 실행까지 직접 한다.
연결 조건은 **Unity Editor 가 떠 있는 상태**에서 Claude Code 를 시작하는 것뿐이다
(`~/.claude.json` 의 `UnityMCP: http://127.0.0.1:8080/mcp`). Editor 가 꺼져 있으면 8080 이 안 열려 툴이 안 붙는다.

#### 확인한 것 (실제 재생 화면)

| 항목 | 결과 |
|---|---|
| 전체 흐름 | 타이틀 → 팀 선택 → 로비 → 빠른 시작 → 리그 → 경기 전 → 경기 중 → 경기 후 → 리그 **완주** |
| 이어하기 | 팀 · 카드 100장 · 라인업 · 리그 진행도(1/9) **전부 복원** |
| 경기 중 | 스코어보드 · 타자/투수 칩 · 체력바 · 중계 로그 색 4단계 · `+N점` 배지 · 도루 로그 · **파티클 연출** 동작 |
| 경기 후 | FINAL/LOSE · 라인스코어(R 금색) · 타자/투수 · AWAY/HOME 탭 · 이름 열 고정 |
| 순위표 | 1경기 반영 정확 (키움 1승 · 기아 0승1패 9위 · 게임차 1.0) |
| 카드 | **베이스 3종 임포트 후 첫 렌더 성공** — OVR · 포지션 · 별 · 이름 띠가 6-6 좌표대로 |
| 한글 | `Malgun Gothic` 런타임 TMP 폰트로 정상 출력 |

#### 고친 것 — 7건

1회차(재생): 로비 '빠른 시작' 라벨 폭 초과 · 순위표 헤더 '선수'→'팀' · 엠블럼 이니셜이 팀명 전체라 중복 ·
`MY TEAM` 태그가 팀명과 겹침 · 체력바 수치가 투수 칩과 겹침
2회차(미리보기): 빈 그리드 안내 문구가 처음에 안 뜸 · 골글 제작 비용 한 줄이라 화면 밖으로 잘림

#### 🔴 QA 파이프라인 규칙 (재발견 방지)

- **`refresh_unity(compile)` 직후 바로 ▶ 금지.** 도메인 리로드가 Awake 뒤에 겹쳐 싱글톤 static 을 날린다.
  매니저 `Instance` 가 전부 null 로 보이면 게임 버그가 아니라 이것이다. 정지 후 다시 재생하면 복구된다
- **`execute_code` 로 `onClick.Invoke()` 하면 `PlayerLoop called recursively` 가 쌓인다.**
  누적되면 재생이 멈추고 캡처가 흰 화면으로 나온다. 클릭 뒤에는 1~2초 쉬고 캡처하며, 흰 화면이면 상태부터 확인한다
- **버튼 이름은 화면끼리 겹친다** (`ConfirmButton` · `StartButton` 등). 반드시 `activeInHierarchy` 로 거른다
- **`GameObject.Find` 는 비활성 오브젝트를 못 찾는다.** 꺼둔 캔버스를 다시 켜려면 `GetRootGameObjects()` 를 쓴다
- **Editor 비포커스면 Update 가 안 돈다** → 트윈이 시작값에서 멈춘다 (alpha 0 · scale 0.82).
  캡처 전에 `Application.runInBackground = true` 를 켠다. 게임 버그가 아니다
- **에디트 모드 Game 뷰는 렌더되지 않고, Scene 뷰는 Overlay 캔버스 내용을 캡처에 담지 않는다.** 화면 확인은 재생 중에 한다
- TMP 컴포넌트는 `get_components` 로 덤프하지 않는다 (textInfo 가 거대하다). 스크린샷으로 본다

#### Game 뷰 해상도

현재 376×794 라 1080 설계 대비 1/3 로 축소된다. 얇은 한글 획이 뭉개져 **가독성 문제처럼 보이지만 뷰 크기 탓**이다.
레이아웃 판정은 비율로 하고, 글자 굵기는 실기기/큰 Game 뷰에서 다시 본다.

---

### 2-0-C. 🧱 UI 프리팹 전환 (세션 56)

작성자 요구 ① **"유니티답게 스프라이트로 UI 배치"** 를 반영했다.
코드로 매번 조립하던 UI를 **Resources 프리팹**으로 굽고, 런타임은 `Instantiate` 만 한다.
이제 인스펙터에서 좌표·색·스프라이트를 직접 만질 수 있다.

#### 구조

| 요소 | 역할 |
|---|---|
| `UiScreenBehaviour` | 화면 베이스(MonoBehaviour). `CreateRuntime<T>` 가 프리팹이 있으면 Instantiate, 없으면 코드 조립으로 **자동 폴백** |
| `UiWidgetBehaviour` | 위젯 베이스. 생성자 → `static Bake(...)` + `BuildWidget(...)` 으로 전환 |
| `UiEventBinder` | `Awake` 에서 버튼 클릭을 다시 묶는다 |
| `UiRouter.Create<T>` | 화면 생성·등록을 한 번에. `UiScreen`(구 베이스)은 삭제 |
| `UiPrefabBaker` | `Tools/BaseBallManager/UI 프리팹 모두 굽기` → `Assets/Resources/UI/Screens/*.prefab` 19장 |
| `UiFontAssetBuilder` | `Tools/BaseBallManager/UI 폰트 자산 만들기` → `Resources/UI/Fonts/UiKoreanFont.asset` |
| `UiTabStyle` | 4개 화면에 복사돼 있던 탭 칠하기를 한곳으로 |

#### 🔴 프리팹 전환에서 배운 것 (재발 방지)

- **런타임 `AddListener` 는 프리팹에 직렬화되지 않는다.** 구운 프리팹을 Instantiate 하면 버튼이 전부 죽는다.
  `Awake → BindEvents()` 로 다시 묶는다. 코드 조립 경로는 `AddComponent` 직후라 자식이 0개이므로
  `transform.childCount == 0` 이면 건너뛴다 — 이 가드가 없으면 **리스너가 두 번 붙는다**
- **런타임 생성 TMP 폰트는 프리팹에 담을 수 없다.** `CreateFontAsset` 결과는 메모리 객체라
  프리팹이 깨진 참조를 저장한다. 에디터에서 자산으로 구워 `Resources` 에 두고 `UiFontProvider` 가 먼저 찾는다.
  이때 **아틀라스 텍스처와 머티리얼을 `AddObjectToAsset` 으로 같이 저장**해야 한다.
  빠뜨리면 `The Font Atlas Texture ... is missing` 이 뜨고 글자가 사라진다
- **직렬화되지 않는 타입에 `[SerializeField]` 를 붙이지 않는다.** `HashSet<int>` · `List<평범한 클래스>` ·
  `List<T[]>` 는 저장되지 않는다. 런타임에 자라는 행 목록(`CardGridView._cells` · `PlayLogView._rows` ·
  `StatTableView` · `LineScoreView`)은 전부 비직렬화로 두고 그때그때 만든다
- **평범한 중첩 클래스는 프리팹에 담기지 않는다.** `LineUpScreen.SlotRow` 는 `Build()` 에서 만들면
  프리팹에 노드만 남고 래퍼 목록은 빈 채로 돌아온다 → `EnsureRows()` 로 런타임 지연 생성
- **일괄 변환 스크립트는 지운 줄을 반드시 눈으로 본다.** 위젯 변환기가 `_root = CreateRect(...)` 를 지우면서
  중첩 클래스 `PlayLogView.LogRow` 의 `Root = CreateRect(...)` 까지 지웠다.
  컴파일은 통과하고 **중계 첫 줄에서 NRE** 가 나 관전 코루틴이 조용히 죽었다
- **코드를 고쳐 `Build()` 결과가 바뀌면 프리팹을 다시 구워야 한다.** 런타임 로직만 고쳤다면 굽기는 불필요

#### 검증 (플레이 모드 실측)

- 화면 19장 전부 프리팹에서 생성 · **미연결 버튼 0건 · 중복 연결 0건** (리플렉션으로 리스너 수 전수 확인)
- 타이틀 → 팀선택 → 로비 → 리그 → 경기 전 → 경기 중 → 경기 후 → 리그 완주, 로비 8개 메뉴 전부 왕복
- 하니스 PASS 101 / FAIL 0 · apicheck · editorcheck 오류 0

#### 함께 고친 UI 결함 3건

선택된 탭이 어두운 바탕에 어두운 글자라 안 읽힘(`tab_on` 스프라이트에 이미 들어 있는 색을 덧칠) ·
라인스코어 행 폭을 1080 고정으로 잡아 E 칸이 패널 밖으로 잘림 ·
카드 미선택 상태(-1)로 조회해 `InventoryManager` 가 매번 LogError.

---

### 2-0-D. 🖼️ 씬 배치 · 팀 로고 (세션 56 이어서)

프리팹만 구워 둔 상태에서는 **재생해야만 UI가 생겨** 하이어라키·씬 뷰가 비어 있었다.
구운 프리팹을 씬에 인스턴스로 깔아 에디터에서 보고 고칠 수 있게 했다.

| 메뉴 | 하는 일 |
|---|---|
| `Tools/BaseBallManager/씬에 UI 배치` | GameCanvas + EventSystem + 화면 19장을 프리팹 인스턴스로 깐다 (첫 화면만 켜 둠) |
| `… /씬에서 UI 걷어내기` | 캔버스째 지운다 (런타임 조립으로 되돌아감) |
| `… /UI 폰트 글리프 캐시 비우기` | 동적 아틀라스를 비운다. **커밋 전에 돌린다** |

화면 확보 순서는 **씬 배치 → Resources 프리팹 → 코드 조립** 3단 폴백이다.

#### 🔴 바인딩 시점 (프리팹 전환의 후속 함정)

**씬에 꺼진 채로 깔린 화면은 `Awake` 가 돌지 않는다.** 그래서 버튼 141개 중 **139개가 죽어 있었다**.
`Awake` → `OnEnable` + `_eventsBound` 가드로 바꿔 "처음 켜질 때 한 번" 묶는다.
코드 조립 경로(`CreateFromCode` · `CreateNode`)는 생성 시점에 가드를 세워 이중 바인딩을 막는다.
`_eventsBound` 는 **직렬화하면 안 된다** — 프리팹에 true 로 구워지면 인스턴스가 영영 안 묶인다.

#### 🔴 동적 TMP 아틀라스가 자산을 불린다

재생할 때마다 글리프가 구워져 `UiKoreanFont.asset` 이 6KB → **2.4MB** 로 커진 채 커밋돼 있었다.
커밋 전에 글리프 캐시를 비운다.

#### 팀 로고 (작성자 납품 10종 반영)

`Assets/Resources/UI/Team/logo_<팀명>.png` · gitignore 대상. Unity 가 알파 여백을 자동으로 트림하고
`preserveAspect` 로 맞추므로 **원본 크기를 맞출 필요가 없다** (146px~1264px 혼재해도 동일하게 보인다).

- `UiPalette.LogoPlate` `#5A6B86` 신설. 구단 로고는 흰 바탕을 전제로 만들어져 어두운 판에서 묻힌다
- ⚠️ `panel_small` 은 어두운 채움이 **그림에 박혀 있어** 틴트로 밝힐 수 없다.
  로고 판은 흰 채움 스프라이트(`button_primary`)로 바꿔 깔고 틴트한다
- KT 로고는 단색 `#303030` 이라 완전히 묻혔다 → 순수 검정으로 변환 + 밝은 판으로 해결

---

### 2-0-E. 🎮 작성자 플레이테스트 (세션 57~)

**작성자가 게임 전체를 직접 플레이하며 지시하고, Claude 가 그대로 반영하는 모드로 전환했다.**
(폰트 크기 · 색 · 진행 · 뽑기 · 카드 디자인 · UI 배치 · 연출 · 성능 · 재미 전반)
타이틀 배경 이미지와 **서체 자체는 보류** — 나중에 따로 기획한다. 글자 크기·가독성은 계속 본다.

#### 🔴 가장 크게 물린 것 — 프리팹에 저장되지 않는 것들

프리팹 전환의 후속 피해가 두 번에 걸쳐 드러났다. 둘 다 "굽는 시점에 건 것은 사라진다" 가 원인이다.

| 무엇 | 증상 | 고친 방법 |
|---|---|---|
| 버튼 `onClick` | 씬에 꺼진 채 깔린 화면의 버튼 **141개 중 139개**가 죽어 있었다 | `Awake` → `OnEnable` + `_eventsBound` 가드 |
| 위젯 콜백 (`SetClickHandler` · `SetChangedHandler`) | 인벤토리·선택창 **카드 클릭과 필터**, 뽑기 결과 클릭, 카드 상세 뒤집기, 일시정지 교체 선택이 전부 먹통 | `Build()` → `BindEvents()` 로 이동 |

➡️ **규칙: `Build()` 안에서는 좌표·색·스프라이트만 정한다. 이벤트·델리게이트는 전부 `BindEvents()` 에서 건다.**

#### 반영한 지시

- 타이틀 버튼을 중앙보다 아래로 · 팀 선택에 엠블럼 · 로비 3열
- 로고 뒤 판 제거 (로고 PNG 가 투명 배경) → ⚠️ KT 는 단색 검정이라 어두운 배경에서 안 보인다. 밝은 버전 필요
- **라인업 야수 탭을 야구장 배치로** — C 홈플레이트 · 3B 왼쪽 · SS 왼쪽중간 · 2B 오른쪽중간 · 1B 오른쪽 · LF/CF/RF 외야.
  아래 줄에 DH + 벤치 5 (벤치 탭 흡수). 투수 탭은 SP 5 / RP 5 / CP 1(가운데)
- **그리드 카드를 실제 카드 그림으로 교체** (`CardCellView` 가 `CardView` 를 품는다). 목업 직사각형 폐기.
  그리드용은 뒷면을 만들지 않아 노드 수를 절반으로 줄였다 (`Bake(parent, width, withBack: false)`)
- 그리드 기본 4열 242 · 뽑기 10연 2행 5열 · 단일 1장 크게 · 결과를 세로 가운데에서 살짝 위로
- **육성 화면(강화·훈련·조합·분해)에서 선택 모달 제거** — 화면 아래 1060~ 에 스크롤 카드 목록, 위 848 은 기능 UI.
  `UsesCardList` · `RequiredSelectionCount` · `CanSelectCard` · `OnSelectionChanged` 로 화면마다 다르게 받는다

#### 눈으로 보고 되돌린 것

- 노말 카드를 **흰색**으로 밝히니 청사진 무늬가 날아가 회색으로 뿌얘졌다 → 카드 종류색(하늘색) 0.10
- 5성 광택이 흰 띠로 카드를 덮었다 → 알파 0.10 (그림 알파가 255 까지 올라간다)
- 비우기 버튼 `✕`(U+2715) 가 한글 폰트에 글리프가 없어 **네모(두부)** 로 깨졌다 → 기본 라틴 `X`
  ➡️ **규칙: UI 문자열에 특수 기호를 쓰기 전에 OS 폰트에 글리프가 있는지 확인한다** (◀ ▶ · 는 정상)


---

### 2-0-F. 🎮 플레이테스트 4~6차 (세션 58)

#### 🔴 프리팹에 저장되지 않는 것 — 두 번째 유형

[[2-0-E]] 에서 버튼 `onClick` 을 잡았는데, **위젯 콜백도 같은 병이었다.**
`SetClickHandler` · `SetChangedHandler` 를 `Build()`(굽는 시점)에서 걸고 있어
델리게이트가 프리팹에 저장되지 않았다. 인벤토리·카드 선택창의 **카드 클릭과 필터 전체**,
뽑기 결과 클릭, 카드 상세 뒤집기, 일시정지 교체 선택이 전부 죽어 있었다.

➡️ **`Build()` 안에서는 좌표·색·스프라이트만. 이벤트와 델리게이트는 전부 `BindEvents()` 에서.**

#### 화면 구조 변경

| 화면 | 바꾼 것 |
|---|---|
| 라인업 | 야수 탭을 **야구장 배치**로 (C 왼쪽 · DH 그 오른쪽 · 3B/SS/2B/1B · 외야 3). 벤치 5는 아래 가로 한 줄. 투수는 SP5 / RP5 / CP1 각 행 가운데 정렬 |
| 인벤토리 · 선택창 · 육성 | 목업 직사각형을 버리고 **실제 카드 그림**(`CardCellView` 가 `CardView` 를 품는다). 그리드용은 뒷면을 만들지 않아 노드 수 절반 |
| 뽑기 | 10연 2행 5열 · 단일 1장 크게 · 결과를 세로 가운데에서 살짝 위로 |
| 강화·훈련·조합·분해 | **선택 모달 제거.** 화면 아래 1060~ 에 스크롤 카드 목록, 위쪽은 기능 UI |
| 조합 | 재료 3칸 + 결과 카드(물음표)를 **직각 실선**으로 잇고 광이 주기적으로 흐른다. 결과는 카드 UI 로 |
| 훈련 | 훈련 / 돌파 두 탭 |
| 분해 | 최대 30장 **일괄 분해**. 담은 카드는 위쪽 가로 스크롤 줄. 반환 재화는 아이콘 + 수량만 |

#### 규칙 변경

- **타순 중복을 허용한다.** 편집 도중에는 겹칠 수밖에 없는데 `SetBattingOrder` · `AssignHitter` 가
  막고 있어 자동 편성 뒤 타순을 아예 못 바꿨다. 대신 `HasDuplicateBattingOrder` 로 검사해
  `IsLineupComplete` 가 false → 리그 입장이 막히고, 화면이 겹친 번호를 알린다
- 카드를 **2초 길게 누르면 상세**로. 기기 뒤로가기(안드로이드 = `escapeKey`)를
  `AppFlowController` 가 받아 덮은 화면 → 로비 순으로 닫는다
- 테스트 재화: 뽑기권 외 전 재화 999,999 · 일반권 500 · 시그권 200
  (`GameFlowManager` 인스펙터에서 0 으로 끄면 된다)
- 배경 팔레트를 짙은 남색 → **짙은 회색** (`BgApp #121314`)

#### 눈으로 보고 되돌린 것

- 노말 카드를 흰색으로 밝히니 청사진 무늬가 날아가 회색으로 뿌얘졌다 → 종류색(하늘색) 0.10
- 5성 광택이 흰 띠로 카드를 덮었다 → 알파 0.10
- 비우기 `✕`(U+2715) 가 한글 폰트에 글리프가 없어 네모로 깨졌다 → 라틴 `X`
- 조합 결과 자리의 `+` 는 빈 슬롯 **그림에 박혀 있던 것** → `CardView.SetUnknown` 으로 물음표만
- 로고 뒤 밝은 판은 작성자가 거부 → 제거 (KT 는 단색 검정이라 어두운 배경에서 안 보인다)

#### 🔴 이번에 또 겪은 것

- **MCP 스크린샷이 흰 화면으로만 나오는 구간이 길었다.** 게임은 정상인데 캡처 경로만 깨진다.
  이럴 때는 `execute_code` 로 런타임 값(좌표 · 색 · 활성 여부 · 리스너 수)을 읽어 검증한다
- **세이브를 두 번 날렸다.** 이어하기를 하지 않은 빈 상태에서 `SaveGame()` 을 불렀다.
  ⚠️ 검증 목적으로 세이브를 쓰는 호출(`SaveGame` · `SaveAll`)은 하지 않는다

---

### 2-0-G. 📷 선수 사진 (세션 59~61)

**현재 방식** — 원본은 **작성자가 손으로** 모은다 (10-14 결정. `fetch_photos.py` 자동 수집은 만들어 뒀으나 보류).
파일명은 **`이름_팀`** 한글 그대로, 노말·시그 공용 1장 + 골든글러브는 `_골글` 별도 사진. 목록은 `PhotoPipeline/사진_수집_목록.md` (590장).

```
input/{이름_팀}.jpg → python PhotoPipeline/build_photos.py --install → Assets/Resources/Photos/ (+ Thumb/)
```

#### 🔴 인게임에서 사진이 제각각이던 원인 3가지 (세션 61, 11-03)

| 원인 | 증상 | 해결 |
|---|---|---|
| Unity가 사진을 **Sprite Mode = Multiple (자동 슬라이스)** 로 임포트 | 768×960 틀 대신 선수 윤곽만 잘린 조각이 카드에 들어가 사진마다 크기·위치가 다름 (이의리 잘림 · 시라카와 확대) | `Assets/Editor/PlayerPhotoImporter.cs` — `Resources/Photos/` 를 Single · Full Rect · 밉맵 · ASTC 6×6 로 강제 |
| 크기를 **보이는 몸 길이**로 맞춤 (10-18 `fit_to_frame`, 미커밋) | 허리에서 잘린 원본은 몸통만 크게, 전신 원본은 작게 | 폐기. **얼굴 크기로만** 맞춘다 — 프레이밍 B안(머리~허벅지): 얼굴 15.5% · 눈높이 21% · 하단 13% 페이드 |
| 원본 해상도 부족 | 47장 중간값 0.6MP(600×400) · 얼굴 40~130px → 상세에서 흐림 | 수집 규칙: 긴 변 1200px 이상 원본 · 허벅지까지 · 워터마크 없음 (`사진_수집_목록.md`) |

- 프레이밍 3안(A 머리~허리 / **B 머리~허벅지** / C 머리~무릎)을 실제 원본 47장으로 카드에 합성해 비교 → 작성자가 **B 확정**
- 검수 시트(`output/review.html`)가 **카드에 얹은 모습**으로 보여 준다. 가이드선도 현재 규격(여백 3% · 눈 21%)을 따른다

#### 성능 — 썸네일 분리 (세션 61)

- 그리드는 카드마다 칸을 만들어(가상화 없음) 인벤토리 200장이면 사진 200장이 동시에 깔린다.
  그런데 `PlayerPhotoProvider` 가 원본 12장만 들고 오래된 것을 `UnloadAsset` 해 **화면에 떠 있는 사진이 사라질 수 있었다**
- 파이프라인이 **320×400 썸네일**(`Photos/Thumb/`)을 함께 만든다. `CardView.SetDisplayWidth` 로 화면 폭 360 이하 카드는 썸네일,
  큰 카드(상세 700 · 뽑기 1장 540)는 원본. 썸네일은 화면을 떠날 때 한꺼번에, 원본은 12장 LRU로 **텍스처까지** 내린다
- `CardCellView.SetGridPosition` 이 실제 칸 폭을 카드에 알린다 (카드는 328로 조립한 뒤 스케일로 줄이므로)

### 2-0-H. 🃏 카드 디자인 개편 (세션 61, 브랜치 `feature/ui-card`)

**브랜치 운영** — 공통 UI는 `feature/game-ui`, 카드 공통 디자인은 `feature/ui-card` 에서 끝내고 `feature/game-ui` 로 합친다.
그다음 메뉴별 브랜치 8개(`feature/ui-lineup` · `-gacha` · `-inventory` · `-enhance` · `-train` · `-combine` · `-dismantle` · `-goldenglove`)를 `feature/game-ui` 에서 딴다.
공통 수정은 `feature/game-ui` 에 커밋하고 진행 중인 메뉴 브랜치에 병합해 받는다. 끝난 메뉴 브랜치는 `feature/game-ui` 로 병합한다.
✅ 11-04: `feature/ui-card` → `feature/game-ui` 병합 · 메뉴 브랜치 8개 생성.

🔴 **굽기 규칙 (브랜치 충돌 방지)**
- 메뉴 브랜치에서는 **`선택한 UI 프리팹만 굽기`** — Project 창에서 자기 화면 프리팹(`Resources/UI/Screens/○○Screen`)을 골라 Tools 메뉴 또는 우클릭 `BaseBallManager/이 화면 프리팹만 다시 굽기`
- `UI 프리팹 모두 굽기` 는 **`feature/game-ui` 에서만** (CardView 처럼 여러 화면이 쓰는 위젯을 바꿨을 때)
- 씬 파일(`GameScene.unity`)은 `feature/game-ui` 에서만 고친다 · 커밋 전 `UI 폰트 글리프 캐시 비우기`

**작성자 지시 (레퍼런스 = 컴프야 v26 카드)** — 배경 분위기 · 허벅지 중간부터 보이는 큰 선수 · 로고 오른쪽 위 · 별 가운데 위(3성 파랑 · 4성 초록 · 5성 보라) · 이름 가운데 아래 `곽빈'26` · LIVE 배지 없음 · 전체 광택 · "카드와 선수가 따로 노는 느낌" 해소 · 강화는 육각형 · 글꼴 이사만루

| 한 것 | 내용 |
|---|---|
| 시안 | `PhotoPipeline/output/card_mockup.html` (로컬 · 사진 포함이라 git 제외) 로 3·4·5성 · 시그 · 골글을 상세 · 그리드 · 라인업 크기에서 비교 → 작성자 승인 |
| 아트 | `Design/ui_assets/render_card_art.py` (신규) — 노멀 배경 등급별 3종(붓 터치 · 핀스트라이프 · 내야 격자 · 망점 · 실밥) · 사진 앞 하단 물감 띠 5종 · 골글 월계수 · 강화 육각 메달 4종(동·은·금·홀로) · 카드 별 2장. 고정 시드 |
| 셰이더 | `Assets/Shaders/UI/` — `CardPhoto`(왼쪽 위 가장자리 빛 · 배경색 물들임) · `CardPhotoBack`(사진 알파를 밉맵으로 흐린 그림자 · 빛 번짐) · `CardShine`(카드마다 사선 빛 띠, 화면 위치만큼 늦게 시작) · `CardHolo`(배경 무지개 반사). 모두 시간 값으로 움직여 CPU 갱신이 없다 |
| 코드 | `CardView` 레이어 재구성 (명세 1-2 · 6-6) · `CardStyle`(종류·등급별 그림·색) · `CardMaterials`(스타일당 머티리얼 1벌) · `CardTextMaterials`(TMP 밑그림자 3벌) · `EnhanceBadgeStyle`(구 `EnhanceBadgeColors`) · `CardArtImporter` · `UiFontProvider.Card` |
| 사진 | 사진 칸을 카드 폭에 꽉 채움 (0, 202) 1398×1748. 파이프라인 가로 정렬을 몸통 무게중심 쪽으로 최대 18% 당김 + 사진별 보정 `PHOTO_NUDGE_X` (김도영 +4%) |
| 글꼴 | 이사만루 Bold (공게임즈) → `Resources/UI/Fonts/Card/CardFont` (메뉴 `카드 폰트 자산 만들기`). 상업 이용 가능 · 출처 표기 조건 (작성자 확인 11-04) → 저장소에 커밋. 프리팹은 본문 폰트로 굽고 첫 `SetCard` 에서 카드 폰트 + 밑그림자 머티리얼을 입힌다 |
| 정리 | 안 쓰게 된 `card_base_normal` · `card_team_aura` · `card_name_shadow` · `card_fx_shine_5` · `card_mask_photo` · `badge_enhance_fill/rim/line` 삭제 |

⏭️ **README 를 쓸 때 크레딧에 "이사만루체 — 공게임즈(GONGGAMES)" 출처를 적는다** (폰트 이용 조건)

#### 🔴 이번에 겪은 것

- **리니어 색공간에서 더하기 합성은 시안보다 훨씬 밝다** — 광택 세기 0.42를 그대로 넣었더니 카드가 뿌옇게 덮였다. 시안 값의 0.4배로 둔다
- **광택 띠 폭을 화면 기준으로 잡으면 작은 카드에서 막이 된다** — 폭은 카드 기준, 시작 시각만 화면 위치로 늦춘다 (uv 미분으로 카드 크기·위치를 구해 카드마다 값을 넘기지 않는다)
- **시그·골글 테두리 광이 카드 안쪽에 사각형 선으로 보였다** — 9-슬라이스 그림을 Simple 로 늘려 그렸고, 카드 위에 깔렸다. Sliced + `pixelsPerUnitMultiplier = 1/축소비` + 카드 뒤로 옮김
- **골글이 밋밋했던 이유** — 골글 베이스의 장식은 가운데 글러브 문양 하나인데, 선수를 키우며 그 문양이 선수 뒤로 숨었다. 양옆이 평평한 금색만 남아 월계수 장식으로 채웠다

### 2-0-I. ⚾ 라인업 화면 완성 (세션 62 · 11-04, `feature/ui-lineup` → `feature/game-ui` 병합)

| 탭 | 한 것 |
|---|---|
| 야수 | CF(가운데)를 축으로 **좌우대칭 5열** (바깥 ±403 · 안쪽 ±183. C·DH 가 -123/+217 로 어긋나 있었다) · 줄 사이 41 이상 · 벤치는 수비 배치 아래 110 · 벤치 카드 사이 30 · 카드 빼기 X 는 카드 오른쪽 아래 30×30 (오른쪽 위 팀 로고를 덮고 있었다) |
| 야수 배경 | 흰 선 야구장 — 파울 라인 · 외야 펜스 · 내야 잔디 경계 · 다이아몬드(루 사이 두 줄) · 베이스 · 마운드 · 타석 · 홈플레이트. 1·3루 베이스는 카드 틈, 홈은 C·DH 사이 (`Lineup/lineup_field`) |
| 투수 | 카드 170 → 160 · 열 사이 24 → 44 · 행 사이 29 → 50 |
| 투수 배경 | 야구공 실밥 — 큰 공 테두리 + 실밥 두 줄 (작성자가 시안 4종 중 C 선택. `Lineup/pitcher_field`) |
| 공통 | 수비·투수 묶음을 **영역 세로 가운데**에 둔다 (위에서부터 깔아 1080×2278 에서 아래가 400px 넘게 비었다). 16:9 처럼 짧은 기기는 `FitFormation` 이 묶음을 영역 높이에 맞춰 줄인다 |

- 카드 쪽 (같은 세션, `feature/game-ui`): OVR 세 자리는 00~99 중 가장 넓은 두 자리 폭에 맞춰 **가로로만** 누른다 · 팀 로고 260 → 300, 위 테두리에서 내림 (1046, 60) · 강화 메달 (1076, 372)
- 아트 생성기 `Design/ui_assets/render_lineup_art.py` — 배치 좌표(`HitterSlotPoints`)를 바꾸면 여기 `HOME` · `DIAMOND_SIDE` 도 같이 맞춘다
- 🔴 Unity 재생 중에는 브랜치를 바꾸지 않는다 (파일이 사라져 실행 중인 화면이 흔들린다). 공통 수정이 급하면 `git worktree` 로 `feature/game-ui` 를 따로 열어 커밋하고 병합해 받는다

### 2-0-J. 🎴 뽑기 화면 완성 (세션 63 · 11-05~06, `feature/ui-gacha` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 배경 | 구장 조명 (`Gacha/gacha_bg` — 위 양쪽 모서리 빛줄기가 카드 자리로 엇갈린다. 조명은 제목을 피해 재화 줄 뒤) |
| 버튼 | 탭 = 어두운 알약 안 흰 알약 · 1회/10회 = 뽑기권 티켓(양옆 홈 · 절취선 · 카드 뒷면 아이콘, 10회 금빛) · 뽑기권이 모자라면 흐리게. 천장/보유 줄 · '결과 N장' 삭제. 10회 아래 줄 오른쪽 끝 네모 `기록 보기` (작성자가 시안 4종 중 1 선택) |
| 결과 | 1장 가운데 540 · 10장 4·4·2 줄(폭 196, 열 64 · 행 44). 묶음 가운데에서 한 장씩 나눠 준다(1장은 아래에서 떠오름). 뒷면 다이아몬드(`Card/card_back`) · 밀기 화살표(몸통 76 + 끊어진 꼬리 막대 셋) · 누르거나 오른쪽으로 밀어 뒤집기(35% 넘게 밀고 놓으면 끝까지) · 아래 `건너뛰기` = 남은 뒷면 한꺼번에 |
| 빛 | 앞면이 빛난다고 보고 **들린 왼쪽 틈에서 새는 빛** — 바닥 웅덩이(`Fx/card_spill`) · 카드 윤곽 빛(`Fx/card_rimlight`, 경첩 쪽은 꺼짐) · 빛 알갱이(`GachaLightMotes`: 속도 · 공기 저항 · 떠오름 · 흔들림 적분). 모두 `AdditiveLight` 가산 합성. 등급 세기 3성 0.32 · 4성 0.5 · 5성 0.8 · 시그/골글 1(+ 카드 떨림). 공개 순간 앞면 번쩍임 · 번짐(`Fx/card_bloom`, 5성 이상은 남음) · 알갱이 터짐 |
| 기록 | `GachaHistory` · `GachaHistoryEntry`(카드 · 뽑기 종류 · UTC 시각)를 세이브에 저장, **최근 100개**만 남긴다. `GachaHistoryPanel` = 한 쪽 10줄 · 세로줄 없는 표 · 희귀도 색 `이름 '연도` · `< >` (끝 쪽 화살표 회색) |
| 카드 공통 | 꾹 누르면 원형 게이지(0.8초) 뒤 상세 보기 — 라인업 편성 카드에도 · 왼쪽 아래 자물쇠(상세 보기에서 토글, 목록에선 잠긴 카드만 표시. 메달 원판 + 황동/강철) · 골든글러브는 만들자마자 잠금 · 이름 16 내림 · KT 로고 슬라이스 영역 정정(로고는 로컬 전용) |

#### 🔴 이번에 겪은 것

- **빛은 덧칠이 아니라 더하기다** — 알파 합성으로 등급색을 덮으니 물감처럼 보였다. 빛 레이어는 전부 가산 합성 셰이더로 그린다
- **리니어 색공간에서 옅은 알파는 화면에서 훨씬 밝다** — 그라데이션이 평평해져 네모 판처럼 보였다. 빛 그림 알파를 미리 2.2 제곱해 굽는다
- **가로 · 세로를 따로 늘리면 타원 빛이 막대가 된다** — 빛 그림은 비율을 고정해 키운다 (`SpillAspect`)
- **외부 패키지 추가(UIParticle, MIT)는 권한 검사에서 막혔다** — 같은 원리를 직접 구현했다. 작성자가 원하면 `Packages/manifest.json` 에 넣고 ParticleSystem 으로 바꿀 수 있다
- **사진 주인공 얼굴** — 광고판 글자를 얼굴로 잡았다(한준수). 가장 확실한 얼굴과 신뢰도 차 0.08 안의 얼굴 중 가장 큰 것을 고른다. 김호령은 원본이 허리에서 잘려 다시 수집해야 한다
- **렌더 확인** — 임시 에디터 스크립트로 오프스크린 캔버스를 RenderTexture 에 찍어 확인한다 (MCP `execute_code` 로 실행 · 확인 뒤 삭제). 에디터에서는 `Update` 가 돌지 않으므로 트윈 · 알갱이는 직접 굴린다

✅ **11-06 마무리** (작성자 2차 피드백)
- 뒤집기: **처음 방식(가운데 축으로 좁아졌다 넓어짐)에서 쏠림 · 기울기만 왼쪽으로** — 앞면이 빛이 새는 왼쪽에서 나온다. 경첩을 앞뒤 절반에서 바꾸는 방식은 어색하다는 피드백으로 되돌렸다. 원근 6% · 기울수록 표면 반사광(`Fx/card_sheen`) · 뒤 절반은 앞면이 스스로 빛남
- 새는 빛: 카드 중간 타원 → **카드 높이 전체 띠**, 들린 변에서 멀어질수록 옅어짐 · 빛 알갱이는 **UIParticle**(`GachaLightParticles`, ParticleSystem 의 저항 · 힘 · 노이즈)
- 티켓 색 일반 = 파랑 · 시그니쳐 = 분홍 · 모든 버튼 눌림 반응(`UiPressFeedback`, CreateButton 이 붙임 → 모두 굽기) · 길게 누르기 게이지 흰색
- 🔴 UIParticle: `AutoScalingMode.None` 은 **월드 단위**라 캔버스 배율만큼 커진다(테스트 캔버스에서 150배). 캔버스 단위로 쓰려면 `UIParticle` 모드
- 🔴 UIParticle 은 에디터 정지 상태에서 그리지 않는다. 에디터가 뒤에 있으면 플레이 모드 프레임이 거의 안 돈다 — 확인할 땐 `Application.runInBackground = true` 후 `UIParticle.Pause()` 하고 직접 `Simulate`

⏭️ 다음: `feature/ui-inventory`
- 상세 보기에서 잠금을 바꾸고 닫으면 아래 화면 카드의 자물쇠는 다음 `OnShown` 까지 예전 모양이다 — 인벤토리에서 함께 처리

### 2-0-K. 🗂️ 인벤토리 화면 완성 (세션 64 · 11-07, `feature/ui-inventory` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 필터 | 6버튼 순환 줄 → 오른쪽 위 **깔때기 버튼**(`CardFilterButtonView`, 고른 수 배지) → `CardFilterPanel` 창: 선수 · 등급 · 종류 체크박스 3열 + 팀 타일 5×2(흰 원판 위 로고 + 이름). **같은 묶음 안은 합집합, 묶음끼리는 교집합** (3성 + KT · 삼성 → 3성이면서 KT 또는 삼성). 고르는 동안은 사본을 바꾸고 `적용`으로 반영, 바깥 · 닫기는 버린다. `CardFilter` 는 단일 값 → `HashSet` 4개. 카드 선택 모달도 같이 쓴다 |
| 목록 | 오른쪽 바깥 스크롤바(`UiBuilder.AddVerticalScrollbar`, 처음 깔 때 만들어 재굽기 불필요) · 스크롤 칸 위아래 흰 선 · 칸 높이 줄임 · `N장 표시` 글 삭제(필터 여부는 배지로) |
| 버튼 공통 | 모든 버튼 **왼쪽 위 · 오른쪽 아래 직각, 오른쪽 위 · 왼쪽 아래 둥글게**(`render_button_art.py`, 48×48 2배 · 테두리 36) · 눌림 반응 · 늘어난 버튼이 눌리면 오른쪽으로 밀리던 버그 |
| 화면 상태 | **화면을 떠나면 일시 상태 초기화** — `UiScreenBehaviour.OnHidden()`(보이다 숨겨질 때) · `HandleBack()`(열린 창을 닫았으면 true). `AppFlowController.GoBack` = 카드 상세 → 카드 선택 → 일시정지 → 현재 화면 `HandleBack` → 로비. 인벤토리 · 카드 선택(필터 · 창 · 스크롤 맨 위) · 뽑기(일반 탭 · 결과 · 기록 창) · 라인업(야수 탭). 카드 상세는 덮어 띄우는 창이라 아래 화면은 그대로 |

#### 🔴 이번에 겪은 것

- **썸네일이 사라짐** — 상세 보기를 닫을 때 `PlayerPhotoProvider.UnloadAll()` 이 뒤 화면 썸네일까지 내렸고, 같은 Sprite 를 다시 넣으면 Image 가 다시 그려지지 않았다. 사진 정리는 로비로 갈 때만 한다
- **피벗을 바꿀 때 위치 보정은 `sizeDelta` 로** — 늘어난(stretch) 버튼은 `rect.size` 와 `sizeDelta` 가 달라 눌릴 때마다 밀렸다
- **9-슬라이스 테두리 합이 스프라이트보다 크면 모서리가 뭉개진다** — 버튼 그림을 48 로 키웠다
- KT 로고는 검은 그림이라 어두운 타일에서 사라진다 → 흰 원판 위에 얹는다. Multiple 슬라이스가 남아 잘리던 메타도 정정 (로고는 로컬 전용)
- 렌더 확인 하니스는 에디트 모드라 `Awake`(`BindEvents`)가 돌지 않는다 — 필터 적용 뒤 다시 그리기는 하니스에서 직접 부른다

- 뽑기에서 넘어온 "상세 보기에서 잠금을 바꾸고 닫으면 아래 카드 자물쇠가 예전 모양" → `CloseCardDetail` 이 인벤토리가 떠 있으면 다시 그린다

⏭️ 다음: `feature/ui-enhance` — 새 화면도 `OnHidden` · `HandleBack` 을 같이 구현한다

### 2-0-L. ⬆️ 강화 화면 완성 (세션 64 · 11-08, `feature/ui-enhance` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 배치 | **위 절반 강화 칸 · 아래 절반 카드 목록 고정** — 작성자가 모든 카드 조작 화면(훈련 · 조합 · 분해 · 골글)의 원칙으로 정함. 처음엔 빈 카드 자리 + "강화할 카드를 선택하세요", 목록 머리 줄 "보유 카드" + 필터. 카드를 고르면 위 왼쪽에 놓이고 목록이 "재료 카드"로 바뀐다. 두 단계 모두 목록 자리가 같다 |
| 재료 | 같은 카드(잠금 · 라인업 제외, 덜 키운 것부터) + 맨 앞 강화 전용 카드 칸(`EnhanceCardTileView` — 누를 때마다 5장 = +1 묶음, 왼쪽 위 − 로 빼기, 5장 미만이면 숨김). 없으면 "카드가 없습니다". +10 을 넘게는 못 고르고, 다 차면 남은 재료를 "최대 강화"로 덮는다 |
| 선택 표시 | 어둡게(0.75) + 가운데 굵은 흰 선 동그라미 체크. `CardCellView.CreateCheckOverlay` 하나로 카드 칸 · 전용 카드 칸이 같은 위치 · 모양. `CardGridView.SetCheckSelection` |
| 미리보기 | 재료가 없으면 지금 메달 하나만 가운데, 고르면 왼쪽으로 비켜서며 화살표 · 오를 메달(+3 → +5) · 단계 칸 10개(이번에 오를 칸 금색) · OVR 변화 · 세부 스탯 · 재료 요약. 버튼 "강화 +2" |
| 강화 | `EnhanceManager.Enhance(대상, 같은 카드 목록, 전용 카드 묶음 수)` — 재료를 모두 검사한 뒤 소모. 연출: 재료가 사라지고 메달이 한 단계씩(0.3초) 오르며 카드가 번쩍, 마지막에 크게 터짐 |
| 뒤로 | ESC · 안드로이드 뒤로 = 재료 단계 → 카드 고르기 → 로비. 아래 "뒤로" 버튼도 같다. 화면을 떠나면 카드 고르기부터 |
| 공통 | 모든 카드 목록 위아래 흰 실선 4px — `CardGridView` 가 직접 긋는다(인벤토리에 따로 그리던 선 삭제) · 카드 선택 모달 목록 16 내림 · `UiBuilder.CenterPivot` |

#### 🔴 이번에 겪은 것

- 처음엔 고르기 단계에서 목록이 화면을 꽉 채우게 만들었다 → 작성자가 위 · 아래 고정 분할을 원칙으로 정했다
- `UiBuilder.Place` 로 놓은 칸은 피벗이 왼쪽 위라 `Pop` 이 모서리를 축으로 커진다 → `CenterPivot` 한 뒤 연출
- 강화 전용 카드는 재화라 instanceId 만 받는 카드 목록에 끼울 수 없었다 → `CardGridView.SetLeadingTiles` 로 카드 앞 칸을 연다

⏭️ 다음: `feature/ui-train` — 강화와 겹치는 부분(위 작업 칸 · 아래 목록 · 단계 전환 · 뒤로)을 기반 클래스로 뽑아 훈련부터 얹는다. `CardActionScreen` 은 메뉴를 다 옮기면 지운다

### 2-0-M. 🏋️ 훈련 화면 완성 · 카드 조작 화면 공통 틀 (세션 64 · 11-08, `feature/ui-train` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 공통 틀 | `CardWorkScreen` — 강화 · 훈련이 함께 쓴다. 위 작업 칸(빈 자리: 버튼 모서리 실선 칸 + 가운데 + · "OO할 카드를 선택하세요" → 대상 카드) · 아래 목록(머리 줄 "보유 카드"/재료 이름 + 필터) · 아래 버튼(로비로 / 뒤로 + 실행, 돌파처럼 넘어서는 실행은 금색) · 뒤로가기(필터 창 → 대상 해제 → 로비) · 떠나면 초기화 · 연출 중 입력 막기(`PlaySequence`). 재료를 고르는 화면은 `MaterialListLabel` · `CollectMaterials` |
| 훈련 | 이름 · 훈련 Lv(/상한) · 단계 막대 600(다 차면 금색) · 스탯 2×2(값 · 오른쪽 아래 훈련 누적, 훈련하면 그 위에 금색 +N 이 떴다 사라짐) · 비용 칩(포인트 · 훈련 카드 + 보유량, 모자라면 빨강) |
| 돌파 | 훈련/돌파 탭 삭제. 상한에 닿으면 같은 버튼이 금색 "돌파"로, 돌파 카드 칩 + "돌파하면 훈련 상한 30 → 50". 더 할 게 없는 카드는 목록에서 "최대 훈련" |
| 목록 | 훈련은 재료가 없어 대상을 골라도 보유 카드 그대로, 다른 카드를 누르면 바로 바뀐다. 훈련할 때마다 그 카드 칸만 다시 그린다(`CardGridView.RefreshCard`) |
| 카드 | OVR · 포지션 글자를 위 테두리에서 36 내림(OvrTop 70 · PositionTop 322) — game-ui 에서 모두 굽기 |

⏭️ 다음: `feature/ui-combine` — 조합을 `CardWorkScreen` 위로. 조합 · 분해 · 골글을 다 옮기면 `CardActionScreen` 삭제

### 2-0-N. 🧪 조합 화면 완성 (세션 64 · 11-08, `feature/ui-combine` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 배치 | 위 칸: 가운데 위 결과 칸(?) · 아래 줄 재료 3칸(빈 칸 = 실선 버튼 모서리 + ) · 사이 직각 배선. 왼쪽 고른 수(0 / 3)만, 오른쪽은 처음 "조합할 카드를 선택하세요" |
| 재료 | 아래 보유 카드에서 누르는 순서대로 칸이 찬다(체크 표시). 다시 누르거나 위 재료 칸을 누르면 빠짐. 먼저 고른 재료와 다른 종류 → "다른 종류", 잠금 · 라인업 → 흐리게 |
| 확률 | 노말 재료면 오른쪽에 3 · 4 · 5성 결과 확률 막대(`CombineManager.GetNormalGradeOdds` — 재료마다 기준 등급 1/n × 승급 확률). 시그 · 골글은 "같은 종류 중 무작위 1장" |
| 배선 | 어두운 관 + 가산 합성 빛 물줄기(`Fx/flow_stream`, 가로 반복 텍스처를 RawImage uvRect 로 밀어 올림). 띠마다 경로 위 시작 거리만큼 무늬를 밀어 꺾인 곳에서도 이어진다. 재료가 든 줄만 흐른다 |
| 연출 | 조합하면 세 줄 물줄기가 4배로 빨라지고 재료 3장이 동시에 터지며 작아진 뒤 결과 카드가 튀어나온다. 오른쪽 "4성 → 5성 승급!"(금색) 또는 "4성 카드 · 이름" |
| 공통 틀 | `CardWorkScreen`(목록 · 아래 버튼 · 뒤로가기 · 초기화 · 연출 막기 · 빈 칸) / `TargetWorkScreen`(대상 1장 — 강화 · 훈련). 조합은 `CardWorkScreen` 을 바로 상속 |

#### 🔴 이번에 겪은 것

- 예전 조합 화면은 배선 경로를 베이크 때만 리스트에 들고 있어 구운 프리팹에서 흐르는 광이 안 보였다 → 경로를 배치 상수로 다시 계산
- 별이 선을 따라 움직이는 연출은 "없어 보인다" — 선 자체를 관으로 그리고 안에서 무늬가 흐르게

⏭️ 다음: `feature/ui-dismantle` — 분해를 `CardWorkScreen` 위로

### 2-0-O. ♻️ 분해 화면 완성 · 보상 팝업 (세션 64 · 11-08, `feature/ui-dismantle` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 위 칸 | 큰 실선 칸 = 담은 카드 줄(가로 스크롤, 처음엔 "분해할 카드를 선택하세요") · 재화 칩 3개(포인트 · 훈련 카드 0 ~ 최대 · 골글 포인트) · n / 30 · 훈련 카드 확률 안내 |
| 담기 | 아래 보유 카드에서 누르면 줄에 담김(최대 30, 체크 표시, 줄은 마지막 쪽으로). 줄의 카드를 누르면 빠짐. 잠금 · 라인업은 흐리게. 버튼 "분해 8장" |
| 연출 | 담은 카드가 한꺼번에 터지며 작아진 뒤 결과 창 |
| 보상 팝업 | `RewardPopupView` — 가운데 흰 창(900) [제목 · 받은 재화 가로 한 줄(아이콘 + "x 3,800", 0 은 뺌) · "화면을 누르면 닫힙니다"]. 아무 곳이나 누르면 · 뒤로가기 · 화면을 떠나면 닫힌다. 뒤는 `ScreenBlur` 로 흐리게 + 살짝 어둡게. 뽑기 · 리그 보상에도 쓸 수 있다 |
| 블러 | URP · 오버레이 캔버스라 그랩패스가 없다 → 프레임 끝에 `ScreenCapture.CaptureScreenshotIntoRenderTexture` 로 찍어 1/2 씩 4번 줄이고 한 번 키운다. 찍은 그림은 `graphicsUVStartsAtTop` 이면 위아래를 뒤집고, sRGB 로 읽는다 |

#### 🔴 이번에 겪은 것

- 작성자가 재생 중인 줄 모르고 컴파일을 여러 번 요청했다 → 컴파일 · 하니스 렌더 전에 `EditorApplication.isPlaying` 부터 확인한다 (하니스는 매니저 싱글톤을 바꿔 끼워 재생 중 게임을 깬다)

⏭️ 다음: `feature/ui-goldenglove` — 골든글러브 제작을 `CardWorkScreen` 위로. 옮기고 나면 `CardActionScreen` 삭제

### 2-0-P. 🧤 골든글러브 제작 화면 완성 · 메뉴 브랜치 8개 마무리 (세션 64 · 11-08, `feature/ui-goldenglove` → `feature/game-ui` 병합)

| 부분 | 한 것 |
|---|---|
| 배치 | 카드를 재료로 쓰지 않아 카드 목록 없음. 위 남는 칸 가운데 금색 테두리 카드 칸(?) + 뒤 금빛 번짐(가산 합성), 아래는 화면 아래에서 쌓은 알약 탭(랜덤 / 팀 지정) · 랜덤 안내 또는 팀 타일 5×2(흰 원판 로고, 고른 팀 금색 테두리) · 비용 칩 3개(골글 포인트 · 포인트 · 훈련 카드, 모자라면 빨강) · 로비로 + 금색 제작 |
| 연출 | 칸이 떨리며 금빛이 차오르고 번쩍인 뒤 새 카드가 튀어나옴 + 아래 "팀  이름 '연도"(금색). 만든 카드는 자동 잠금 |
| 정리 | 옛 공통 틀 `CardActionScreen` 삭제 — 강화 · 훈련(`TargetWorkScreen`) · 조합 · 분해(`CardWorkScreen`) · 제작(단독) 모두 옮김 |

- 탭 글자 "전체 랜덤" → "랜덤" 은 작성자가 재생 중이라 다시 굽지 않고 프리팹 글자만 고쳤다 (Build() 와 같다)

✅ **메뉴 브랜치 8개(라인업 · 뽑기 · 인벤토리 · 강화 · 훈련 · 조합 · 분해 · 골글) 모두 `feature/game-ui` 에 합침**

⏭️ 다음: game-ui 전체 플레이테스트 → `develop` 으로 PR (텍스트만 작성)

### 2-0-Q. 🃏 카드 모양 확정 · 시그니쳐 데이터 · 사진 2차 (세션 64 · 11-08, `feature/card-design`)

- ✅ **PR #20 (`feature/game-ui` → `develop`) 머지** — 메뉴 브랜치 8개 · game-ui 포함 로컬 브랜치 27개, 원격 8개 정리. 남은 브랜치는 `develop` · `main`

| 부분 | 한 것 |
|---|---|
| 카드 모양 | **왼쪽 위 · 오른쪽 아래 직각, 오른쪽 위 · 왼쪽 아래 사선(원본 1398 폭에서 72px, 둥글리지 않음)** — 작성자 확정. 정의는 `Design/ui_assets/card_shape.py` 한 곳 |
| 깎은 것 | 카드 전체 그림 11장(베이스 · 전경 · 골글 장식) · 뽑기 뒷면 · 번짐 · 윤곽 빛 · 반사광 · `Fx/card_mask` · 시그/골글 바깥 빛 테(9-슬라이스 280) · 목록 칸 덮개 `card_fill` · 선택 테두리 `card_frame` |
| 셰이더 | `CardUiCommon.CardShapeAlpha` — 카드 전체를 덮는 광택(`CardShine`) · 사진 그림자(`CardPhotoBack`)도 깎인 귀퉁이에서 지운다. 비율을 바꾸면 `CARD_CHAMFER` 도 같이 |
| 데이터 | 작성자가 시그니쳐 카드 입력 — 타자 63 · 투수 59장 (빈 예약 줄만 정리, 이름 있는 카드는 그대로) |
| 사진 | 새 원본 71장 처리(실패 1) → 게임에 118장. `PhotoPipeline/make_collection_list.py` 로 수집 목록을 CSV 기준 자동 생성 — 이미 넣은 사진은 빼고, 실패 · 흐림/잘림은 맨 위에 따로. 현재 필요 639 · 있음 118 · 남음 521 |

- 🔴 카드 모양을 바꿀 때 그림만 깎으면 카드 전체를 덮는 광택 · 그림자 셰이더와 바깥 빛 테가 깎인 귀퉁이 밖에 남는다 — 셋 다 같이 맞춘다

### 2-0-R. 📷 카드 사진 검수 완료 — 노말 · 시그 444장 (세션 64 · 11-11~13, `feature/card-design`)

✅ **카드 작업 끝 (작성자 확정 11-13). 골든글러브 사진 195장만 추후.** 노말 · 시그 444장 모두 정상 사진 — 실패 0 · 다시 구할 것 0

| 부분 | 한 것 |
|---|---|
| 사진별 조정표 | `PhotoPipeline/photo_adjust.json` — `zoom`(눈 축 배율) · `down` · `right`(출력 비율) · `face`(주인공 얼굴 순번) · `erase`(지울 칸) · `bat` · `recollect`(다시 구할 사유 → 수집 목록 0-0). `build_photos.py --adjusted --install` |
| 다리 잘림 자동 숨기기 | 원본이 끝나는 선이 출력 88% 위로 보이면(이름 띠가 79~85% 를 가림) 먼저 최대 6% 내리고, 모자라면 최대 1.6배까지 키운다. 리포트에 `auto_cut_fix` 로 남는다 |
| 배트 살리기 `bat` | 인물 모델(`birefnet-portrait`)은 손에 든 배트를 배경으로 지운다. `"bat": true` 사진만 사물 모델(`isnet-general-use`) 누끼를 겹친다 — 김영웅_삼성 |
| 검수 | 작성자 검수 4회(183 → 93 → 34 → 2장) + 새 사진 4장(송찬의 · 이원석 · 최지훈 · 한석현) |
| 말 → 숫자 | 확대 아주아주 1.03 · 아주 1.05 · 살짝 1.07 · 조금 더 1.10 · 더 1.12 / 축소 0.97 · 0.95 · 0.93 · 0.91 · 0.88 / 이동 아주아주 0.015 · 아주 0.025 · 살짝 0.04 · 더 0.06 |

- 🔴 조정 위에 자동 다리 숨기기가 또 얹히면 작성자가 말한 "크게 · 위로" 가 묻힌다 — 다음 조정 전에 리포트의 `auto_cut_fix` 를 조정값에 먼저 합치고 그 위에 더한다
- 🔴 사진을 새로 바꾸면 그 키의 예전 조정값(`face` · `zoom` 등)을 지우고 처음부터 만든다 — 예전 사진 기준 숫자다
- 🔴 실제 선수 사진(`PhotoPipeline/input` · `output` · `Assets/Resources/Photos`)은 커밋하지 않는다

⏭️ 다음: `feature/card-design` → `develop` PR (텍스트만 작성). 골든글러브 사진은 작성자가 모으면 같은 방식으로

✅ PR #21 머지 (11-13) · 브랜치 정리

### 2-0-S. 🏟️ 팀 선택 버튼 — 팀 색 그라데이션 · 엠블럼 (세션 64 · 11-13, `feature/ui-team-select`)

| 부분 | 한 것 |
|---|---|
| 위젯 | `TeamSelectButtonView` 신규 — 버튼 모양 Mask 안에 팀 색 그라데이션(왼쪽 → 오른쪽 끝 투명) + 엠블럼(높이 94%, 너비의 56% 만 버튼 안). 팀 이름은 오른쪽 가운데. 선택 = 흰 테두리 + 엠블럼 진하게 |
| 팀 색 | `UiPalette.GetTeamColorOnDark` — 남색 · 검정 팀 색은 색상은 두고 밝기(V)를 0.6 까지 올린다. 원래 `GetTeamColor` 는 그대로 |
| 그라데이션 | `BaseBallManager/UI/GradientDither` — 텍스처 없이 픽셀마다 계산 + 화면 픽셀 디더링(sRGB ±0.75 단계). 다른 바탕에 쓰면 머티리얼 `_Backdrop` 을 그 바탕색으로 |
| 엠블럼 | 작성자 원본(SVG 7 · PNG 3) → `Design/ui_assets/render_team_emblems.py` 가 Edge 로 구워 `Resources/UI/Emblems/emblem_<팀>.png`. LG 흰 바탕 · SSG 바둑판 바탕 제거. `TeamEmblemImporter` 가 Single 스프라이트로 고정. 원본 · 결과 모두 `.gitignore` |

- 🔴 **Linear 색 공간이라 반투명 UI 가 감마 시안보다 훨씬 진하게 섞인다** (알파 0.22 가 0.5 처럼 보임). 반투명 수치는 시안이 아니라 Unity 렌더를 보고 맞춘다
- 🔴 흰색 저알파로 얹은 그림은 진한 색 위에서 묻혀 아래에 깔린 것처럼 보인다 — 어둡게 누른 색 + 높은 알파로 얹으면 어디서나 위로 뜬다
- 🔴 8비트 화면에서 넓고 어두운 그라데이션은 세로 띠가 진다 — 텍스처 대신 `GradientDither`
- 🔴 새 PNG 를 Resources 에 넣으면 Multiple 로 들어가 떨어진 조각마다 스프라이트가 나뉜다 (LG 는 TWINS 글자만 잡혔다) — 폴더별 AssetPostprocessor 로 Single 고정
- LG 엠블럼 속 흰 채움은 시도 후 작성자 판단으로 되돌림

✅ PR 없이 `develop` 에 직접 머지 (11-13, `16daca9`)

### 2-0-T. 🔤 본문 폰트 Pretendard (세션 64 · 11-13, `feature/ui-font-pretendard`)

- 본문 폰트가 Windows 맑은 고딕을 실행 중에 읽어 오는 방식(DynamicOS)이라 모바일에서는 한글이 네모로 나올 위험이 있었다 → **Pretendard Regular(SIL OFL) 파일을 게임에 넣는다**
- `Resources/UI/Fonts/Pretendard/` 에 `Pretendard-Regular.ttf` + `LICENSE.txt` (공식 npm 패키지 v1.3.9). OFL 은 폰트를 배포할 때 라이선스를 함께 넣으라는 조건이라 원문을 같이 빌드에 넣는다
- `UiFontAssetBuilder.RebuildBodyFont` (메뉴 "본문 폰트 자산 다시 만들기 (Pretendard)"): 설정(샘플 48 · 여백 9 · 1024 · SDFAA · 다중 아틀라스)은 그대로, 소스만 파일로
- 🔴 프리팹 19개 · 543곳이 `UiKoreanFont` 자산과 머티리얼을 fileID 로 직접 가리킨다 — 자산을 지우고 새로 만들면 다 끊긴다. 같은 객체에 내용만 덮어쓴다 (`ReplaceKeepingReferences`)
- UI 특수문자(`· × — ← → ▲ ▶ ▼ ◀`)는 Pretendard 에 다 있다. `⇄`(교체 화면)만 없는데 맑은 고딕에도 없던 글자다
- ⏭️ README 크레딧에 "Pretendard — 길형진(orioncactus), SIL OFL 1.1" 도 적는다

### 2-0-U. 🎬 타이틀 키 아트 · 엠블럼 도장 연출 (세션 64 · 11-13~14, `feature/ui-title`)

| 부분 | 한 것 |
|---|---|
| DOTween | 1.3.045 공식 배포본 그대로 (`Assets/Plugins/Demigiant`, readme 포함 — 라이선스 조건). Setup 이 `DOTWEEN` 심볼 추가 |
| 키 아트 | `TitleKeyArtView` — 숯색 바탕 · 마른 붓질(붉은/검은, `WipeReveal` 셰이더로 사선으로 쓸며 등장) · 큰 윤곽 글자 · 10구단 대표 선수(뒤 4 · 가운데 3 · 앞 2 · 주인공 최지훈). 층 그림은 `Design/ui_assets/render_title_art.py` |
| 화면 비율 | 바탕만 화면을 꽉 채우고, 1080x1920 무대는 위에 붙인다 (19.5:9 에서 좌우가 잘리던 문제) |
| 엠블럼 | 작성자가 외부 이미지 생성으로 만든 원본(`Design/logo_src/`)을 `render_title_emblem.py` 가 7층으로 자른다 (판 · 공 궤적 · 베 · 이 · 스 · 볼 · 매니저 + `emblem_layers.json`). `TitleEmblemView` 가 판 → 궤적 → 글자 넷 → 매니저 순서로 도장 찍듯 박는다 |
| 충격 이펙트 | `render_impact_fx.py` 가 16칸 플립북 2장(가산 섬광 · 충격선 · 불똥 / 알파 흙먼지)을 굽고 `UiFlipbook` 이 uvRect 로 넘긴다 |
| 메뉴 | 연출이 끝나면 칸마다 차례로 튀어 오르고, 새 게임 버튼 둘레가 숨 쉬듯 빛난다 |

- 🔴 **실행 직후 첫 프레임은 길다** — 실시간 트윈(`SetUpdate(true)`)이 그 시간을 한 번에 먹어 연출이 끝 장면으로 건너뛰었다. 고른 프레임 3번이 이어진 뒤 시작한다
- 🔴 **이펙트를 기본 도형(원 · 타원 고리)으로 만들지 않는다** (작성자 지시). 섬광 · 충격파 · 먼지는 플립북 시퀀스로 굽는다
- 🔴 Linear 색 공간에서 가산 번쩍임은 생각보다 훨씬 하얗게 날아간다 — 알파 0.4 안팎에서 렌더를 보고 맞춘다
- 🔴 실제 선수 사진은 키 아트 텍스처에 굽지 않는다 (실행 중에 `PlayerPhotoProvider` 로 얹음). 사진이 없는 PC 에서는 그 자리가 빈다
- 스피드 엠블럼(`Design/logo_src/speed_emblem.png`)은 대안으로 보관
- ⏭️ README 크레딧: DOTween (Demigiant)

✅ PR #22 로 `develop` 머지 (11-14, `9f86a72`) — 2-0-T 폰트 변경도 함께 들어감

### 2-0-V. 🧱 공용 화면 배경 — 타이틀 잇기 (세션 64 · 11-14, `feature/ui-backdrop`)

| 부분 | 한 것 |
|---|---|
| 배경 | `render_app_backdrop.py` → `Resources/UI/Backdrop/app_backdrop.png`. 타이틀 바탕을 72% 로 누르고 오른쪽 위 · 왼쪽 아래만 붉은 · 검은 마른 붓질. 가운데는 비운다 |
| 깔기 | `AppBackdrop.Create(canvasRoot)` — 캔버스 맨 뒤 한 장(EnvelopeParent 로 넘치는 쪽 잘림). `AppFlowController.Initialize` 에서 화면 조립 전에 호출 |
| 화면 | `UiScreenBehaviour.BakeHierarchy` 가 화면마다 깔던 단색 `Background` 를 없앴다 → 프리팹 19장 다시 구움. 화면이 바뀌어도 배경은 그대로, 본문만 페이드 |
| 보조 버튼 | `button_normal`(테두리만)은 질감 위에서 글자가 묻혀 `button_normal_fill`(테두리 + 어두운 반투명 채움)을 새로 굽고 `CreateButton` · `UiTabStyle` 비선택이 쓴다. 팀 선택 · 카드 슬롯 테두리는 그대로 `button_normal` |

- 🔴 화면 자식 순서가 하나 당겨졌다 (`Background` 가 0번이던 것). 타이틀 키 아트는 `SetAsFirstSibling` 으로 바꿈
- 덮어 띄우는 화면(일시정지 · 카드 선택 · 카드 상세)은 자체 `Dim`(0.92~0.96)이 덮는다 — 전에는 그 아래 불투명 바탕이 또 있었다
- 경기장 사진 느낌이 필요하면 외부 이미지로 `app_backdrop.png` 만 갈아 끼우면 된다

### 2-0-W. 🏠 로비 개편 — 아래 정렬 타일 · 팀 색 붓질 · 입체 엠블럼 (세션 64 · 11-14, `feature/ui-backdrop`)

| 부분 | 한 것 |
|---|---|
| 배경 붓질 | `app_backdrop.png`(바탕) + `app_backdrop_brush.png`(흰 결 · 검은 붓) 두 층으로 나눔. `AppBackdrop.SetTeam` 이 붓 층에 팀 색을 곱한다 — 타이틀 · 팀 선택은 `UiPalette.BrushDefault`(붉은색), 팀 확정 · 이어하기 뒤엔 `GetTeamBrushColor`(밝기 V ≥ 0.8). 붓질 4줄 추가 (왼쪽 · 오른쪽 가장자리 가운데쯤) |
| 메뉴 칸 | `LobbyMenuTileView` — 칸보다 1.3배 큰 아이콘을 왼쪽 끝에 40% 걸쳐 흐리게, 이름은 왼쪽 아래 (Pretendard). 아이콘은 Phosphor Icons Fill (MIT, `Design/ui_assets/icons_src/phosphor` + LICENSE) 을 `render_lobby_icons.py` 가 흰 글리프로 굽는다 (path 의 d 값만 꺼내 다시 씀) |
| 배치 | 화면 아래 기준으로 쌓음: 라인업 · 뽑기(2칸) / 인벤토리 · 강화 · 훈련(3) / 조합 · 분해 · 골글(3) / 저장 · 빠른 시작(2) / 리그 입장(한 줄, 흰 채움). 라인업이 비면 리그 칸이 흐려지고 못 누른다 |
| 입체 엠블럼 | `TeamEmblemTokenView` — `EmblemTokenMesh` 가 엠블럼 알파를 GPU 로 읽어(`ReadPixels`, 엠블럼 읽기 가능 불필요) `AlphaContour`(마칭 스퀘어) 로 윤곽을 뽑고 옆벽을 세운 메시 + 앞면 한 장. `CommandBuffer` 로 깊이 있는 렌더 텍스처(1024)에 직접 그린다(카메라 · 레이어 없음). `EmblemToken` 셰이더: 벽 = 윤곽 안쪽 색 × 빛 방향 밝기, 앞면 = 빛 띠. `PremultipliedImage` 로 옅게(알파 0.12) 얹음. 1320 크기(처음의 2배)로 화면 폭을 살짝 넘겨 메뉴 뒤로 깔린다. Y 축 ±20° 7초 왕복, 4.5초마다 빛 띠 + 끝에서 별빛 플립북(`render_lobby_fx.py` → `fx_glint.png`) |
| 머리 | '베이스볼 매니저' · 팀 이름 · '해금 티어 · 교체 방식' 줄 삭제 (라인업 상태만). 재화 줄은 밝은 바탕(`UiPalette.BgLight`) + 검정 굵은 글자, `CurrencyBarView.Bake(parent, types)` 로 화면마다 고름 — 로비 `WithoutTickets`, 뽑기 `AllTypes` |

- 🔴 엠블럼 그림(`Resources/UI/Emblems`)은 커밋하지 않는다 — 토큰은 실행 중에 불러오고, 없으면 경고 한 줄과 함께 숨는다. 로비 프리팹 · 재질에 엠블럼 참조 없음 확인
- 🔴 선형 색 공간에서 흰색 저알파 아이콘은 생각보다 훨씬 밝다 — 칸 아이콘 알파 0.035 (0.09 는 회색 덩어리로 보였다), 엠블럼 토큰 0.12 (0.3 이 거의 불투명으로 보였다)
- 🔴 판을 겹쳐 두께를 내던 첫 방식은 크게 그리면 겹친 판 수만큼 픽셀을 칠해 모바일에서 무겁다 → 윤곽 옆벽 메시로 바꿈
- 엠블럼 원본이 최대 512px (한화 264 · SSG 380) 이라 2배 크기에서는 살짝 흐리다. 고해상도 원본을 같은 이름으로 넣으면 바로 선명해진다
- 렌더 텍스처는 로비가 꺼질 때 놓는다 (`OnDisable`)
- ⏭️ 메뉴 칸 색 입히기 (작성자: 아직 색 넣지 않음) · README 크레딧에 Phosphor Icons (MIT) 추가

✅ PR #23 으로 `develop` 머지 (11-14, `1a40d65`) — 2-0-V 공용 배경도 함께 들어감

### 2-0-X. 📺 리그 화면 개편 — 중계 그래픽 B안 (세션 65 · 11-14, `feature/league-ui`)

시안 3종(먹 스크림 · 중계 그래픽 · 스코어북)을 실제 배경 · 사진 · 폰트로 목업해 비교 → 작성자가 **B 중계 그래픽** 선택.

| 부분 | 한 것 |
|---|---|
| 공용 판 | `BroadcastPanel` — 카드 · 버튼처럼 오른쪽 위 · 왼쪽 아래를 깎은 어두운 판(`cut_panel` + 윗변 빛줄), 끝에서 가운데로 옅어지는 팀 색 면(`GradientDither`, 어두운 팀 색은 밝기 올림), 판 가장자리에 반쯤 걸친 흐린 엠블럼(런타임에만 불러옴), 깎인 버튼, 이사만루 숫자. 스프라이트 `cut_panel · cut_fill · cut_outline · cut_fill_small` (`render_button_art.py`) |
| 로고 | `TeamEmblemView` 로고에 `StickerOutline` 셰이더 — 알파를 16방향 · 두 거리로 넓힌 흰 테두리. KT(검정) · 롯데 · 두산도 어두운 판에서 읽힘 |
| 리그 로비 | 다음 경기 판(상대 로고 · 팀 색 · 엠블럼) / 순위표 `StandingsTableView`·`StandingsRowView`(폭 전체 · 팀 로고 · 줄이 판 높이를 나눠 가짐 · 내 팀 금색) / 교체 모드 판 + `ModeSwitchView`(수동 · 자동 슬라이드 손잡이, 반대쪽을 누를 때만 바꿈) / 저장 · 로비로 · 가을야구 깎인 아이콘 칸(가을야구는 없으면 흐리게) / 경기 시작 · 시즌 보상 맨 아래 한 줄. 새 아이콘 집 · 깃발은 Phosphor 굵기로 직접 그림(`icons_src/authored`) |
| 경기 준비 | 대진 판: 팀 색 면 + 걸친 엠블럼 + 로고 VS 로고, 팀 이름은 아래 귀퉁이. 선발 판: 가운데 '선발 투수' 한 줄, 양 끝에 실제 카드(`CardView`)를 판 위로 걸쳐 기울임. 타순은 팀별 판 2개로 떼어 놓음(`MatchLineupColumnView` · `MatchLineupRowView`, 얼굴 사진 `PlayerFaceView`) · 경기 시작 한 줄 칸 |
| AI 카드 | `CardDisplayInfo.TryCreateFromMaster` · `TryCreateForSnapshot` — AI 스냅샷 번호는 카드 번호라 보유 카드 없이 마스터로 사진 · 등급을 그린다 |
| 경기 중 | 스코어보드: 팀 색 면 · 로고 · 이름 아래 · 이사만루 점수 · 회색 이닝 칩. 타자 · 투수 칩에 얼굴 사진. 체력 바 44px, '체력 N/M' 을 바 안 왼쪽에(채움이 짧으면 흰 글자). 중계 이닝 칩 회색 하나로 · 굵은 글씨 없앰 · 깎인 판 |
| 이펙트 | 득점 · 홈런 · 도루를 구슬 파티클 대신 플립북으로 — `render_match_fx.py` 가 R=흰 심 · A=색 번짐 두 겹을 한 장에 굽고(충격파 · 빛줄기 · 꼬리 불똥 · 렌즈 줄 · 속도선) `AdditiveFlare` 셰이더가 더한다. `UiEffectLayer` 가 6장 돌려씀. 다른 연출(강화 · 조합 · 우승)은 그대로 |
| 경기 결과 | 이닝 점수표 줄 72 · 숫자 38(이사만루), 기록 표 줄 88 · 숫자 38 · 이름 34, 이름 칸 300. 표 뒤에 깎인 판, 돌아가기 칸 |
| 이름 '연도 | `HitterSnapshot` · `PitcherSnapshot.DisplayName`(생성 때 한 번 만듦) 을 시뮬 로그 · 도루가 쓰므로 중계 · 기록 표 모두 `이름 '26` |
| 로비 | 입체 엠블럼 2배 → 1.5배(990) — 원본 해상도가 낮아 흐려 보였다 |

- 🔴 선형 색 공간: 줄무늬 흰 알파 0.035 도 회색 띠로 보여 0.015, 내 팀 줄 0.045 로 낮춤
- 확인: 플레이 모드에서 세이브를 쓰지 않는 하니스(이어하기 읽기 + `PeekNextPlayerGameContext` + 별도 `GameSession` 시뮬)로 네 화면 · 이펙트 캡처
- ⚠️ `GoldenGloveCraftScreen.prefab` 이 구단 로고 10종 GUID 를 참조한다 (이전 커밋부터) — 별도 작업으로 뺌
- ⏭️ ~~일시정지 화면~~ (세션 66) · 포스트시즌 화면도 같은 판으로 맞추기 · 경기 결과 탭을 깎인 모양으로

#### 세션 66 (11-15) — 피드백 15건

| 부분 | 한 것 |
|---|---|
| 로고 흰 바탕 | 🔴 `StickerOutline` 이 `Blend One One`(더하기)이라 투명 자리에 테두리색(흰색)이 그대로 더해져 칸 전체가 하얗게 떴다 → 프리멀티플라이 `Blend One OneMinusSrcAlpha` 로 바꿔 테두리만 남김. 테두리 0.055 → 0.04 |
| 포스트시즌 | 화면 글자 '가을야구' → '포스트시즌'(리그 칸 · 포스트시즌 화면 제목 · 종료 · 보상 버튼). 아이콘 깃발 → 왕관(`icons_src/authored/crown-fill.svg`) |
| 얼굴 칸 반짝임 | `PlayerFaceView` 바탕에 카드와 같은 홀로(`CardMaterials.GetHolo`), 사진 위에 광택 띠(`CardMaterials.Shine`, 작은 칸이라 세기 ×2.2) — 타순 · 칩 · 교체 줄 모두 |
| 이펙트 | 플립북 크기 · 세기 낮춤(득점 380→240 · 홈런 680→440 · 도루 420→300, 정점색 알파 0.55~0.65). 중계 줄의 득점 터짐 · 홈런 금색 번쩍 뺌(스코어보드 쪽만 터짐) |
| 일시정지 · 교체 | B 판으로 다시 짬: 상황 판 / `SubstitutionPreviewView`(나가는 선수 붉은 면 ↔ 들어오는 선수 청록 면, 얼굴 · 이름 50 · 교체 화살표 스프라이트 — '⇄' 글리프가 폰트에 없어 네모로 나오던 것 해결) / `LineupRowView` 를 얼굴 사진 · 별 · 깎인 칸 · 비례 줄 높이로 개편. 투수 교체 때는 대기 투수 아래 '상대 다음 타자' 3명. '그냥 재개' → '재개' |
| 경기 중 | 스코어보드에 걸친 엠블럼. 점수 두 칸이 세로 정렬 기준이 달라(`Right`=Middle · `MidlineLeft`=Midline) 오른쪽 숫자가 내려앉아 보이던 것 → 둘 다 Midline · 같은 칸. 타자 · 루 · 투수를 판 3개로 떼고, OVR 을 얼굴 바로 옆 · 역할 앞으로. 타자 판 아래 '다음 타자'. 체력 바는 숫자 빼고 '체력' 만 |
| 팀 색 | NC `#315288` → `#006A80`(청록 · 마린블루) → `#005E7E`(세션 67, 한 톤 짙게) |
| 경기 준비 | 선발 카드 기울기 제거 |
| 공용 | `PlayerLabelFormat.NameWithSmallYear` — 굵은 이름 + 작고 옅은 '연도 (타순 · 교체 줄 · 선발 판 · 미리보기 공용) |

#### 세션 66-2 (11-15) — Android 텍스처 압축

- 🔴 첫 APK 803MB · 텍스처 2.1GB. 원인 두 겹: ① Player Settings 의 Android 압축 형식이 `ETC` 하나라 텍스처마다 둔 ASTC 지정이 RGBA32 로 풀렸다 → `ASTC` 로. ② **NPOT + 밉맵이면 압축 자체가 안 된다**(POT 이거나 밉맵을 끄면 ASTC 로 들어감, 직접 확인)
- `PlayerPhotoImporter`: 원본 사진(768×960, 360폭 넘는 카드 · 타이틀에만 씀)은 밉맵 끔 → 3.9MB → 0.33MB. 썸네일은 작게 줄여 그려지므로 밉맵 유지
- 결과: 텍스처 2,157MB → 630MB, APK 803MB → 315MB
- ⏭️ 남은 RGBA32: 썸네일 289MB(320×400) · 카드 아트 180MB(1398×1957). 밉맵을 지키며 누르려면 POT 크기로 바꿔야 한다(빈 여백을 붙인 POT 캔버스 + 스프라이트 영역 지정) — 셰이더 UV 영향 확인 후 진행

#### 세션 66-3 (11-15) — UI 최적화 ① 에디터 = 기기 화면 맞추기

- 🔴 폰에서 그림이 이상했던 원인: ASTC 6×6. 원본 대비 실측 — 체크 아이콘 최대 오차 141 · LG 로고 87(가장자리가 깨짐). 4×4 는 사진 50.5dB · 큰 배경 51~71dB(최대 오차 ≤26)
- `MobileTextureFormatImporter`(신규) — 모바일 압축 형식을 한곳에서 정한다. 사진 원본 · 배경 · 타이틀 · 라인업 판 · 뽑기 배경 · 경기 연출 = ASTC 4×4, 그 밖(아이콘 · 로고 · 엠블럼 · 뱃지 · 도형 · 카드 아트 · 썸네일) = 무손실 RGBA32. `CardArtImporter` · `PlayerPhotoImporter` 는 크기 · 밉맵만 맡는다
- 🔴 에디터는 품질 'Very Low'(밉맵 텍스처 절반 해상도), 폰은 'Medium' 으로 달랐다 → 품질 단계를 Medium 하나로 줄여 에디터 · 모든 플랫폼 공용
- 🔴 안드로이드 기본 30프레임 → `AppFrameRate` 로 60 고정(에디터와 같은 부드러움)

#### 세션 66-4 (11-15) — UI 최적화 ② 실측 후 병목 제거

에디터 플레이 모드 · 1080×2340 · 프로파일러 버퍼 실측(가만히 있는 화면 120프레임 평균)

| 화면 | 전 | 후 | 원인 · 조치 |
|---|---|---|---|
| 인벤토리 | 캔버스 2.74ms · 그래픽 1,684 | 0.76ms · 476 | 🔴 `CardGridView` 가 카드 수만큼 칸을 켜 두어 RectMask2D 가 매 프레임 전부를 훑음 → 보이는 줄 ±1줄만 칸을 만들어 스크롤 때 돌려 씀(자리 번호 % 칸 수). 강화 · 훈련 · 조합 · 분해 · 카드 선택 목록도 같은 위젯이라 함께 0.55~0.6ms |
| 경기 중(경기 끝 무렵) | 중계 줄 ~110줄 전부 켜짐 | 32줄 · 그래픽 199 · 컬링 0.135ms | `PlayLogView` — 최신 따라가기 중엔 뷰포트 + 6줄만 켜고 지난 줄은 끔(자리 고정). 위로 올리면 다시 켬 |
| 타이틀 · 로비 · 라인업 · 뽑기 · 리그 · 골글 | 0.04~0.14ms | — | 문제 없음. 가만히 있을 때 GC 할당 0 |

- 🔴 버그: `PlayLogView` 스크롤 리스너를 Build(베이크)에서만 걸어 프리팹에 안 남았다 → 위로 올려도 자동 스크롤이 안 멈추고 '최신으로' 버튼이 한 번도 안 떴다. `BindEvents` 로 옮김
- `CardView` 길게 누르기: 카드마다 돌던 Update → 공용 트윈 시계(`UiAnimator`)로. 누르는 동안에만 돈다. 꺼질 때 끊어 숨은 카드에서 상세가 열리지 않게
- 에디터 Game 뷰를 가로 Free Aspect(캔버스 1080×616) → 1080×2340 세로로 (폰과 같은 화면)
- 🧹 정리: 테스트 캡처 `Assets/Screenshots`(72장) · 미리보기 도구 `UiPreviewBuilder`(구운 프리팹 + `UiSceneBuilder` 로 대체) · 일회성 `LeagueTierDefaultsFiller`(다시 누르면 입력한 티어 값을 덮어씀) · 안 쓰는 `Match/scrollbar_handle · scrollbar_track`(Common 스크롤바로 대체) · 2D 템플릿 잔재(`Lit2DSceneTemplate` · `URP2DSceneTemplate.unity`) · 빈 `Prefabs/` `Sounds/` 삭제. 메서드 안 주석 81줄 · 구분선 4줄 삭제(주석 규칙), 위치가 어긋난 '생성자 본문' 주석 2곳 바로잡음
- ⏭️ 남은 후보: 동적 폰트 아틀라스(새 한글 글리프 첫 등장 때 래스터화 히치 — 기기 실측 필요) · 경기 첫 진입 16ms(사진 · 연출 첫 로드) · 썸네일 · 카드 아트 POT 압축

#### 세션 67 (11-16) — 플레이테스트 디버깅 1차 (`feature/playtest-debug`)

| # | 요청 · 증상 | 원인 · 조치 |
|---|---|---|
| 1 | 시작 화면 선수 조금 아래로 | `TitleKeyArtView.PlayerDrop` 40 (1920 무대의 약 2%) |
| 2 | 시작 화면 빨강 → 초록 | `title_brush_red.png` 를 같은 이름으로 다시 칠함(GUID 유지) — #BD0E1C → #0E762F, 결 · 알파 그대로. `render_title_art.py` 도 GREEN 으로. `UiPalette.BrushDefault`(팀 고르기 전 배경 붓질)는 아직 붉은색 |
| 3 | 팀 선택 NC 가 너무 민트 | NC `#006A80` → `#005E7E`. 팀 선택 칸은 밝기를 0.6 이상으로 올려 그리므로 색상도 파랑 쪽으로 5° (칸 #007F99 → #007299) |
| 4 | 🔴 라인업 두 번째 교체부터 후보 OVR 이 세로로 찌그러짐 | `CardView` 가 세 자리 OVR 을 누를 기준(두 자리 최대 폭)을 처음 한 번 재서 캐시. 카드 선택 창은 숨긴 채 칸을 만들어 TMP Awake 전 → 폭을 1/10 로 잼. 칸을 재사용하는 두 번째부터 깨어난 뒤 잰 실제 폭과 섞여 1/10 로 눌림 → 기준 문자열을 들고 매번 같은 순간에 함께 잰다 |
| 5 | 김민준(SSG 투수)이 2B | 데이터 행 오류(동명이인 아님). 타자 CSV `131 … 2B` 삭제 → 투수 CSV `50386,김민준,SSG,26,N,3,RP,72,61,63,38,58` 추가. ⚠️ **역할 · 능력치는 임시값**(N 3성 RP 최빈값) — 작성자가 실제 값으로 고칠 것. 세이브에 131 이 있으면 목록에서 빠진다 |
| 6 | 인벤토리 확장 전에 확인 팝업 | `ConfirmPopupView` 신규(B 판 · 배경 흐림, 런타임 생성이라 베이크 무관). "정말 확장하시겠습니까?" / "보관함 +10칸 · 비용 : 골드 1,000" / 보유 골드. 확인만 확장, 취소 · 바깥 · 뒤로 · 화면 떠남은 닫기만 |
| 7 | 로비 뽑기 아이콘을 부채꼴 카드로 | `Design/ui_assets/render_gacha_fan_icon.py` 신규(PIL 8배 그려 축소). 카드 3장 ±25° + 앞 카드 별, 카드 사이 틈. `render_lobby_icons.py` 목록에서 gacha 제거(덮어쓰기 방지) |
| 8 | 조합 "3성 → 4성 승급" · "N성 카드 / 이름" 문구 제거 | 결과 카드가 떠 있으면 안내 칸을 비움(`BuildResultMessage` 삭제). 알림 "N성 카드를 받았습니다" · 승급 이펙트는 유지 |
| 9 | 카드 뒷면 OVR 라벨 작게 · 숫자 이사만루 | `<size=80%>OVR</size>` + 숫자는 `UiFontProvider.WrapCardFont` 로 `<font="CardFont">` 태그. TMP 는 이 태그를 `Resources/Fonts & Materials/` 에서 찾으므로 `TMP_Text.OnFontAssetRequest` 로 카드 폰트 자산을 돌려준다(정적 생성자에서 1회 구독) |
| 10 | 자동 저장 · 저장 버튼 제거 | `GameFlowManager.AutoSave`(플레이어 + 진행 중 정규시즌). 시점 = 로비 복귀 · 빠른 시작 · 리그 입장 · `OnApplicationPause(true)` · `OnApplicationQuit`. 새 게임 / 이어하기 성공 전에는 저장 안 함(빈 상태 덮어쓰기 방지). 로비 저장 칸 제거(빠른 시작 한 줄), 리그 화면 2칸. `icon_save.png` 삭제 |

#### 세션 68 (11-17) — 플레이테스트 디버깅 2차 (21건)

| # | 요청 | 조치 |
|---|---|---|
| 1 · 4 | NC 그라데이션 더 짙게 · 두산은 짙은 군청 | `UiPalette` 팀 색을 자동 밝기 올림(RaiseValue) 대신 **표 두 개로 고정** — `TeamColorsOnDark` · `TeamBrushColors`. NC 칸 `#00546F`, 두산 칸 `#213078` · 붓 `#2C3C9C` |
| 2 | 시작 시 붉은 붓질 배경 제거 · 초록 더 짙게 | `BrushDefault` 붉은색 → `#0E6B32`(짙은 초록). 타이틀 붓 `GREEN (0.03, 0.32, 0.14)` 로 다시 그림 |
| 3 | 팀 선택 칸 뒤 배경이 비침 | 칸 맨 아래에 아주 짙은 팀 색(`GetTeamColorDeep`, V 0.16) 불투명 판을 깔고 그 위에 기존 그라데이션 |
| 5 | 붓질 조금 더 | `render_app_backdrop.py` 색 붓 4개 추가 · 알파 0.85 → 0.9 |
| 6 | 라인업 '비어 있음' + 동시 표시 · 빈 카드 반투명 | 글자 없앰. `card_slot_empty.png` 채움 4% → 94% 남회색(#3F4A62) · 점선 · + 는 밝게 |
| 7 | 라인업 탭 이름 | '타자' · '투수' |
| 8 · 11 | OVR 글자 살짝 작게 · 별 크게 · 별 간격 · 선수 사진 조금 크게 | OVR 230 → 218, 별 칸 132 → 148 · 보이는 별 106 → 119 · 간격 6 → 12. 사진 칸을 카드보다 4% 크게(-28, 185, 1454 × 1818) 깔고 **`CardPhoto` 셰이더가 `_PhotoRect` 로 카드 모양 밖을 지운다** (RectMask2D 안 씀 → 목록 비용 그대로) |
| 9 | 모든 UI 에 검정 바탕 금지 | 토큰 `BgApp/Panel/Row/Selected/Line*` 를 짙은 남회색 계열로(#1E2738 · #263147 · #2F3B54 · #3C4A68), `Text3 · TextOff` 도 한 단 밝게. 공용 배경 바탕을 남색으로 물들임(`NAVY_LIFT/GAIN`). 검게 칠해 둔 판 스프라이트는 `lift_dark_sprites.py` 로 들어 올림, `panel_large/small` 은 흰 판으로 바꿔 색을 곱한다. 팝업 덮개 · 강화 카드 칸 · 1회 뽑기권 · 카드 뒷면도 남색 계열 |
| 10 | 폰 카메라 구멍에 재화 바가 가림 | 로비 재화 줄 32 → 96 (라인업 상태 · 엠블럼 영역도 같이 내림). 안전 영역(Screen.safeArea) 처리는 아직 없음 |
| 12 | 조합 확률은 3장 다 넣었을 때만 | 1 ~ 2장이면 "3장을 모두 넣으면 확률이 보입니다" |
| 13 | 조합 이펙트 개선 (중력 · 원 금지) | `render_combine_fx.py` — 새 플립북 2종(가산 합성): 재료 = 세로 빛기둥 + 위로 솟는 쐐기 조각, 결과 = 비대칭 섬광 가시 + 갈라지는 번개 + 깨진 파편(곧은 궤적). `UiEffectKind.CombineAbsorb/Forge/GradeUp`, 승급은 같은 그림을 크게 · 금색 |
| 14 | 시그니쳐 조합 '다른 종류' | '선택 불가' |
| 15 · 17 | 강화 위 '강화 카드 M장' 삭제 · 최대 강화 문구 | 위 요약은 같은 카드 장수만. 최대 강화면 위 문구 없음 · 목록 쪽 "최대 강화 카드입니다" |
| 16 | 강화도 세부 스탯 표시 | 2 × 2 "구속 75 → 77" (오를 값 금색). 메달 168 → 150 으로 줄여 자리 확보 |
| 18 | 필터 팀 로고 흰 원판 제거 | 판 없이 `StickerOutline`(흰 테두리)만. **골든글러브 제작 화면이 로고 GUID 를 프리팹에 굽던 문제도 수정** — 로고는 처음 보일 때 불러 붙인다 |
| 19 ~ 21 | 다 뒤집기 전 재뽑기 막기 · 뽑기 로비 새로 · 연출은 새 화면 · 확인으로 복귀 | `GachaScreen` = 뽑기 로비: 큰 배너(`GachaBannerView`: 종류 색 빛살 무늬 + 대표 카드 3장 부채꼴(내 팀 OVR 순) + 이름 · 설명 · "10회 뽑기 시 4성 이상 1장 확정" 띠, 좌우 화살표 · 옆으로 밀기 · 넘김 점), 천장 안내, 아래에 1회 · 10회. 뽑으면 `GachaRevealStage` 가 화면 전체를 덮는 무대(남색 바탕 + 최고 등급 색 빛살 회전)에서 카드를 깐다. 뒷면이 남으면 뒤로 가기 무시, 다 뒤집히면 건너뛰기 자리가 **확인** → 로비로. 탭 · `gacha_bg.png` 삭제 |

- 확인: 플레이 모드에서 타이틀 · 팀 선택 · 로비 · 라인업 · 강화 · 조합(2 / 3장 · 이펙트) · 필터 · 리그 · 뽑기 로비 · 10회 연출(건너뛰기 → 확인, 뒤로 가기 막힘) 캡처. 세이브는 테스트 전 백업 → 끝나고 복원
- 프리팹 19장 모두 다시 구움. 사진 · 로고 · 엠블럼 GUID 참조 0 확인

#### 세션 69 (11-18) — 플레이테스트 디버깅 3차 (9건)

| # | 요청 | 조치 |
|---|---|---|
| 1 | 팀 선택 그라데이션이 칸을 꽉 채움 | 바탕 = 버튼색(`BgRow`)에 아주 짙은 팀 색 35% 만 섞음. 그라데이션 판을 칸 너비 80% 로 줄이고(셰이더 공용 값은 그대로) 세기 0.55 → 0.7 |
| 2 | LG 만 골라도 선명해지지 않음 | LG 엠블럼은 흰 부분이 없는 빨강 · 검정이라 회색으로 눌러 얹으면 빨간 칸에 묻힘. 고른 칸은 **엠블럼 제 색을 그대로**(흰색 0.75) 띄운다 — 모든 팀 같은 규칙, 그림은 안 건드림 |
| 3 | 라인업 빈 카드 100% 불투명 · 카드 모양 | `card_slot_empty` 를 `card_shape.py` 가 만든다 — 완전 불투명 + 카드와 같은 사선(오른쪽 위 · 왼쪽 아래) + 모양을 따라가는 점선 + `+`. `render_assets.py` 에서는 뺌 |
| 4 | 배경과 버튼(남회색) 분간이 안 감 | `BgRow` #2F3B54 → #3A4866, `BgSelected` → #4A5A7E, `LineBorder` → #5A6B8E. 로비 메뉴 칸 채움을 바탕색(BgApp 0.8) → `BgRow` 0.92, 아이콘 0.035 → 0.05 |
| 5 | 뽑기 배너 대표 카드를 무조건 내 팀으로 | 후보를 내 팀 → 등급 → OVR 순으로 정렬(5성 제한 제거). 5성이 모자란 팀(키움 2장)은 4성 · 3성으로 채움. 내 팀 카드가 3장 미만일 때만 다른 팀 |
| 6 | 배너 빛줄기가 중간에서 끊기고 아래가 빔 | 무대 그림 1016×1800 을 배너 위에 붙여 끝까지 덮음(위 조명 · 카드 뒤 빛무리 · 무대 끝선 · 바닥 빛줄 · 아래 망점). 빛살은 따로 2800 크기로 가운데 카드 뒤에서 천천히 돌고 가장자리로 0 이 돼 끊김 없음. 대표 카드 580 / 400 으로 키워 내리고, 넘김 화살표는 무대 끝선 양끝 |
| 7 | 연출 배경 빛줄기 · 네모가 부실하고 뽑기 진행과 안 맞음 | 바탕은 빛살 · 바닥 격자 없는 차분한 남색으로. 무대에서 돌던 빛살 · 네모 번짐(card_bloom) 제거. 대신 **진행에 맞춘 이펙트**: 열면 빛줄기가 가운데로 빨려 들어 모였다 터지고(`fx_gacha_summon`) 그 순간 카드를 나눠 줌(`DealPause` 0.42) → 뒤집을 때마다 카드 뒤에서 카드 둘레 번쩍임 + 가시 · 파편 폭발(`fx_reveal_burst`, 등급이 높을수록 진함) → 카드 뒤 빛 안개(`gacha_stage_haze`)가 그 카드 색으로 차올랐다 가라앉음 |
| 8 | 시그니쳐 뒤집을 때 눈부시게 | 시그 · 골글: 흰빛에 가까운 번쩍임 + **긴 빛살 · 가로 섬광**(`fx_reveal_glare`)이 펼쳐져 0.75초 머물다 은은하게 남아 돌고, 네 갈래 **반짝임**(`Fx/glint`) 7개가 잇따라 터진 뒤 가끔 하나씩 반짝임. 카드를 맨 앞으로 올려 빛이 이웃 카드 위로 번짐. 무대 전체도 잠깐 번쩍임. 1장 뽑기는 빛살 1300 상한 |
| 9 | 모든 카드 선수 크기 살짝 더 | 사진 칸 4% 더 (-57, 185, 1512 × 1891). 머리 높이(별 아래)는 그대로 두고 아래 · 좌우로 키움 |

- 새 그림: `render_gacha_stage_art.py`(바탕 · 배너 무늬 · 배너 빛살 · 빛 안개) · `render_gacha_reveal_fx.py`(소환 · 폭발 플립북, 빛살, 반짝임). 빛은 모두 그림 가장자리 전에 둥글게 0 으로 사라져 네모 경계가 안 보인다. `glare` · `glint` 는 작게 줄여 그리므로 **밉맵 켬**(끄면 가는 줄기가 깨져 사라짐). `gacha_reveal_rays.png` 삭제
- 확인: 팀 선택(LG 선택) · 로비 · 라인업(빈 칸 2개) · 키움 배너 · 소환(모임 / 터짐) · 10회 공개(3 · 4 · 5성 · 시그 · 골글) · 1장 시그 공개 캡처. 세이브 백업 → 매 플레이 후 복원(cmp 일치)
- ⚠️ 플레이 중에 스크립트를 고치면 Unity 가 재컴파일하며 싱글톤이 비어 버린다 → 검증 중에는 코드 수정 금지, 멈추고 고칠 것
- 프리팹 19장 다시 구움. 사진 · 로고 · 엠블럼 GUID 참조 0

✅ PR #24 로 `develop` 머지 (11-18, `ca3d9b2`) — 리그 화면 개편 · 모바일 압축 · UI 성능 · 자동 저장 · 플레이테스트 디버깅 1~3차 (커밋 20개). 스크린샷은 원본 그림만(실제 사진 · 로고 화면 제외)

### 2-0. 남은 일 한눈에 (세션 48 기준)

**코드 결함은 전부 닫혔다.** 남은 것은 데이터 입력 · 인스펙터 수치 · 미착수 기능뿐이다.

#### A. 데이터 — 다른 일의 선행 조건

| # | 항목 | 담당 | 선행 | 상태 |
|---|---|---|---|---|
| A1 | **시그니쳐·골든글러브 마스터 CSV 입력** | 🔒 작성자 | — | 🔧 작성 중 |
| ~~A2~~ | ~~`StartingSignatureTable` 10팀 × 후보 3장 지정~~ | 🔒 작성자 | A1 | ✅ 입력 완료 (11-29) — 3칸 인스펙터 · 선택 화면과 함께 |
| A3 | `StatBaseline` 재측정 후 조정 판단 | Claude (하니스) | A1 | ⏭️ |
| ~~A4~~ | ~~포스트시즌 보상 5칸~~ | 🔒 작성자 | — | ✅ 입력 완료 (세션 48) |
| ~~A5~~ | ~~`Minor1~Legend3` `_statBonus`~~ | 🔒 작성자 | — | ✅ 10→30 단조 증가로 입력 (세션 48) |
| ~~A6~~ | ~~골글 제작 비용 코드 기본값 정렬~~ | Claude | — | ✅ 씬 값과 일치 (세션 48) |

> **A1 규모 가이드** (세션 48 역산): 5성 평균으로 들어온다고 가정하면
> **타자 약 95~100장 / 투수 약 50~55장**에서 현재 `StatBaseline` 상수에 자연 수렴한다.
> 이 범위면 A3는 "확인만 하고 끝"이 되고, 벗어나면 상수를 실측값으로 맞춘다.
> A1은 시그 뽑기 빈 결과 2.94%와 골글 제작 항상 실패도 함께 해소한다.

#### B. 인스펙터 확인 — ✅ 세션 48에서 스크립트 검증으로 전부 닫음

`.meta` 6개 · 매니저 15종 참조 · 개명으로 풀린 필드 8종의 실제 적용값까지 확인했다. 2-3 상단 참고.

#### C. 코드 — 착수 대기

| # | 항목 | 비고 |
|---|---|---|
| ~~C1~~ | ~~로드맵 **9번 경기 UI**~~ | ✅ 세션 52 구현 완료 (2-6) |
| ~~C2~~ | ~~`LiveGameController` 씬 배치 + `SetInterruptHandler` 연결~~ | ✅ `GameUiBootstrap`이 런타임에 만들어 주입 |
| C3 | 무승부 상대전적 표시 판단 | 리그 순위표에 무승부 열을 넣었으므로 상대전적에도 넣을지만 남았다 |
| C4 | 로드맵 **11번 튜토리얼** | 최종 |

#### D. 재량 — 안 해도 굴러가는 것

2-5 목록. 다시 꺼내지 않으며 필요해지는 시점에 판단한다.

#### E. 도구 — ✅ 완료 (세션 48)

`Tools/BaseBallManager/StatBaseline 드리프트 측정` — `Assets/Editor/StatBaselineValidator.cs`.
상수 vs 현재 CSV 평균 · 확률 영향 실측 · 상수 도달에 필요한 5성급 장수를 콘솔에 찍는다.
**확률은 튜닝 상수를 복제하지 않고 실제 `BatterOutcomeCalculator`를 20만 타석 돌려 잰다** —
현재 카드풀 카드와 "편차가 정확히 0인 가상 카드"를 같은 조건으로 붙여 차이만 보여준다.
허용 오차 ±0.5점을 넘으면 `LogWarning`, 아니면 `Log`.

---


### 2-1. 🔴 `StatBaseline`이 현재 카드풀과 어긋남 (= 2-0의 A3)

**밸런스 노브가 아니라 정규화 기준점이다.** `BaseStrikeOutProb` 같은 튜닝 상수는 플레이하며 느낌으로 잡는 값이지만,
`StatBaseline`은 "내 카드풀의 평균이 몇이냐"는 **측정하면 답이 나오는 사실값**이다.
이게 어긋나 있으면 노브가 거짓말을 한다 — `BaseHitProb 0.303`(타율 .270 목표)이 실제로는 .256을 낸다.
**기준점을 먼저 맞춘 뒤 노브를 튜닝해야** 돌린 만큼 결과가 움직인다. 순서를 뒤집으면 두 번 일한다.

`StatBaseline`은 "카드풀 평균"이어야 편차 정규화(`GetEdge`)가 의도대로 동작한다.
지금은 상수가 실제 평균보다 높게 잡혀 있어, **평균 타자 대 평균 투수 대결조차 기준 확률에서 벗어난다.**

| 상수 | 값 | 현재 CSV 실제 평균 | 차이 |
|---|---|---|---|
| `HitterPower` | 67 | 63.65 | **-3.35** |
| `HitterContact` | 61 | 58.36 | **-2.64** |
| `HitterRun` | 58 | 56.34 | -1.66 |
| `HitterDefense` | 66 | 64.94 | -1.06 |
| `PitcherStuff` | 68 | 66.08 | -1.92 |
| `PitcherControl` | 66 | 64.69 | -1.31 |
| `PitcherPower` | 72 | 70.24 | -1.76 |

**영향** — 평균 타자 대 평균 투수에서 공식이 내놓는 값 (세션 48 계산):
삼진율 +2.3% / 볼넷율 -4.1% / **홈런율 -8.6%** / BABIP -1.2% / **2루타 비중 -6.3%** / 3루타 비중 -8.9% / 추가 진루 -1.6%.
타자 쪽 드리프트(-3.35)가 투수 쪽(-1.76)보다 커서 상쇄되지 않고 공격 지표가 한 방향으로 눌린다.
1000경기 실측: 타율 .256(기준 .270) / 장타율 .363(.401) / 경기당 득점 7.37(8.53).
타자 쪽 드리프트가 투수 쪽보다 커서 공격 지표가 일관되게 낮다.

**지금 상수를 낮추면 안 되는 이유**: 현재 CSV는 타자 159 / 투수 166장으로
**시그니쳐·골든글러브가 아직 미입력**(2-3의 5번)이다. 이들은 5성 고정이라 스탯이 높아,
입력되면 풀 평균이 다시 올라간다. **시그·골글 CSV 입력 후 재측정하는 것이 맞다.**

**자동 계산으로 바꾸지 않는다.** 런타임에 카드풀에서 평균을 구하게 만들면 편해 보이지만,
**카드 한 장을 추가할 때마다 게임 전체 확률이 흔들려** 플레이테스트에서 잡은 감이 CSV 수정 한 번에 무효화된다.
고정 상수 + 마일스톤마다 수동 재동기화가 맞는 설계다.

측정 방법은 3-3의 검증 하니스(`StatBaseline이 카드풀 평균과 일치` 항목)가 수치까지 찍어준다.

### 2-2. 미처리 호출부 대기표

검수로 public 시그니처가 바뀌어 아직 안 고친 곳. **그 파일 검수 차례에 함께 처리한다.**

**현재 비어 있다.** 세션 46부터 파급 호출부를 즉시 고치므로 이 표는 원칙적으로 쌓이지 않는다.

세션 46에서 바뀐 public 시그니처(호출부 모두 동반 수정 완료):
`CurrencyManager.Restore` `void`→`bool` / `StealCalculator.IsSuccess`에서 `GameState` 매개변수 제거 /
`TrainManager.GetMaxTrainLevel()`→`MaxTrainLevel` 프로퍼티 / `Hittersubstitution`→`HitterSubstitution`

### 2-3. Unity 에디터 작업 (코드 아님)

> 세션 48에서 **인스펙터 확인 8건(옛 1·2·4·8·9·10·11·12)을 스크립트로 검증해 닫았다.**
> `.meta` 6개 전부 존재 / 매니저 15종 스크립트 참조 불일치 0건 /
> 개명으로 풀린 필드는 전부 코드 기본값이 기획서 확정치와 같아 실제 값이 맞다
> (천장 50 · 시그 확률 0.15 · 훈련 분배 2 · 돌파 비용 50/20/10/5/3 · 강화카드 분배 60/30).
> 씬에 남은 옛 이름(`_gradeSigProbabilitySig` · `_breakthroughCardCost_*`)은 무시되는 잔재이고,
> Unity가 씬을 한 번 저장하면 정리된다.

| # | 항목 | 비고 |
|---|---|---|
| 5 | 시그니쳐 · 골든글러브 마스터 CSV 입력 | 🔒 작성자. cardId **append-only** — 타자 `160~` / 투수 `50167~` |
| 6 | `StartingSignatureTable._entries` 채우기 | **5번이 끝나야 가능.** 현재 비어 있어 전 팀이 시작 카드 없이 출발 |
| 13 | 🔒 시그니쳐·골글 CSV 입력 후 `StatBaseline` 재측정 | 2-1 참고. 하니스가 수치를 찍어준다 |

### 2-4. 코드 쪽 대기

**로드맵 9번 착수 — `경기_UI_명세.md` 작성 완료 (세션 50).** 디자인은 Claude Desktop에서 진행한다.
아래는 명세대로 화면을 채우려면 **UI 코드보다 먼저** 뚫어야 하는 것들이다 (하니스로 확인한 실제 공백).

| # | 없는 것 | 필요한 화면 | 해결 방향 |
|---|---|---|---|
| U1 | `HitterSnapshot`·`PitcherSnapshot`에 **년도** | 전 화면의 선수 표기 | 스냅샷에 `Year` 추가. AI는 `AiRosterBuilder`, 플레이어는 `SimulationContextBuilder`가 마스터에서 채운다 |
| U2 | 스냅샷에 **OVR** | 전 화면 | 4스탯 평균이라 UI가 계산해도 되지만, 내림 규칙이 `CardStatsCalculator`에 있으므로 스냅샷에 담는 편이 안전 |
| U3 | 스냅샷에 **포지션** | 라인업 행의 포지션 표기 | U1과 같은 경로 |
| U4 | `SimulationContext`에 **팀명** | 경기 전·중 스코어보드 | 시뮬 코어는 팀을 몰라도 되므로 UI가 `LeagueGame`에서 받는 쪽이 맞다. 결정 필요 |
| U5 | **팀 로고 애셋 10종** | 경기 전 대진 | **실제 구단 로고 사용 확정** (세션 52, 개인 소장용 · 배포 안 함). 사진과 같이 커밋 제외 — 명세 3-3 |
| U6 | **교체 모드(자동/수동) 설정** | 경기 중 일시정지 버튼 노출 | `PlayerSaveData`에 필드 추가 + `LeagueManager.SetInterruptHandler` 연동 |
| U7 | **타석 진행 코루틴 드라이버** | 경기 중 자동 흐름 | `GameSession.StepAtBat()`을 일정 간격으로 돌리는 MonoBehaviour. `LiveGameController`도 아직 씬에 없다 |

**U1~U4 · U6 · U7 완료 (세션 50).** 남은 것은 U5(팀 로고 애셋 10종, 작성자)뿐이다.
- U1~U3 `HitterSnapshot`·`PitcherSnapshot`에 `Year`·`Position` 추가, `OVR`은 최종 4스탯 평균 프로퍼티
- U4 `LeagueManager.NextPlayerGame` — 팀명은 `LeagueGame`에서 받는다. 시뮬 코어는 팀을 계속 모른다
- U6 `SubstitutionMode`(Auto/Manual) 신설. `PlayerDataManager` 보유 + 세이브 왕복 +
  `LeagueManager.ActiveInterruptHandler`가 자동 모드에서 창구를 끊는다
- U7 `GamePlaybackDriver` — `StepAtBat()`을 일정 간격으로 돌리고 로그를 이벤트로 흘린다.
  일시정지는 예약이라 타석 경계에서만 실제로 멈춘다 (`IsPauseRequested` → `IsPaused`)
- 🔴 **선수 사진은 사용한다** (인물 × 연도 단위, 수천 장 — 세션 51 확정). 규격·파이프라인·매핑은 `경기_UI_명세.md` 3-2
  - `CardMasterData.PhotoKey` + CSV `photo` **선택 열** 신설. 열이 없거나 비어 있으면 사진 없음으로 돌아간다
  - 노말·시그·골글이 같은 인물이면 같은 사진을 쓰므로 **cardId가 아니라 인물 단위**로 매핑한다
  - 🔴 **저장소가 GitHub 공개**라 사진은 커밋하지 않는다. `.gitignore`로 `Assets/Resources/Photos/` 제외
  - **실제 선수 사진·실제 구단 로고를 쓴다** (세션 52 확정 — 개인 소장용 · 배포 안 함). 로고도 같은 규칙으로 커밋 제외
  - `PhotoPipeline/build_photos.py` — 경기·미디어 사진용으로 재작성 (세션 51). YuNet 눈·입 검출 + 2차 정밀 검출 → BiRefNet-portrait 누끼(출력 영역만) →
    관중 조각 제거 · 배경색 번짐 제거 → **768×960**. 이어하기 + `output/review.html` 검수 시트. CPU 장당 약 8초
  - 카드 베이스는 **1398×1957 3종**(노말·시그·골글). **노말 3·4·5성은 같은 베이스에 별 개수만 다르다**
  - 저장소는 공개 유지. 사진만 로컬 보관 (작성자 확정)

- U1~U3은 한 번에 처리한다. 스냅샷은 `readonly struct`라 필드 추가가 곧 생성자 변경이고, 호출부는 `AiRosterBuilder`·`SimulationContextBuilder` 두 곳뿐이다
- **U4는 판단이 필요하다.** 4-1의 "`Simulation/`은 `Cards/`를 모른다" 원칙과 "팀명을 컨텍스트에 넣는 편의" 중 선택


| 항목 | 상태 |
|---|---|
| 로드맵 9번 경기 UI | ✅ 세션 52 구현 완료 (2-6) |
| `LiveGameController` 씬 배치 + `LeagueManager.SetInterruptHandler` 호출 | ✅ `GameUiBootstrap` → `AppFlowController.StartLeague`에서 주입 |
| 무승부 상대전적 표시 (`TeamRecord._drawsAgainst`) | ⏸️ 순위표에는 무 열을 넣었다. 경기 전 화면 상대전적은 승·패만 표시 중 |
| 로드맵 11번 튜토리얼 | ⏭️ 최종 |

---

### 2-6. 경기 UI 구현 (세션 52 완료)

**플레이 모드에서 타이틀 → 팀 선택 → 리그 → 경기 관전 → 박스스코어 → 리그가 한 바퀴 돈다.**
씬 `GameScene`에 루트 오브젝트 `UI`(`GameUiBootstrap`)를 배치해 두었으므로 ▶를 누르면 바로 시작된다.

| 계층 | 파일 | 역할 |
|---|---|---|
| 조립 | `UI/GameUiBootstrap.cs` | 캔버스(1080×1920 · Match=Width) · EventSystem(**새 입력 시스템**) · 드라이버 · 교체 창구 생성 |
| 흐름 | `UI/Flow/AppFlowController.cs` | 타이틀 → 팀 선택 → 리그 → 경기 4화면 전환, 드라이버 이벤트 구독 |
| 흐름 | `UI/Flow/RosterBootstrapper.cs` | 새 게임 직후 튜토리얼 보상 + 자동 10연차 + `LineUpAutoFill` |
| 코어 | `UI/Core/` 9개 | `UiPalette`(6-2 색 토큰) · `UiBuilder`(좌표 1:1 배치) · `UiSprites` · `UiFontProvider` · `UiScreen` · `UiRouter` · `PlayLogTextProvider` · `PlayerLabelFormat` · `LeagueTierNames` |
| 위젯 | `UI/Widgets/` 10개 | 라인업 행(96) · 타석 칩(120) · 스코어보드(264) · 베이스 · 체력 바 · 중계 로그 · 라인스코어 · 기록 표 · 팀 심볼 · 행 상태 |
| 화면 | `UI/Screens/` 7개 | 타이틀 · 팀 선택 · 리그 · 경기 전 · 경기 중 · 일시정지 · 경기 후 |

**설계 결정**

- **UI를 프리팹이 아니라 코드로 조립한다.** 명세 6장이 1080×1920 좌표를 그대로 주므로
  `UiBuilder.Place(x, y, w, h)`(왼쪽 위 원점)로 시안 값을 1:1로 옮긴다. 씬 병합 충돌도 없다
- **애셋은 `Assets/Resources/UI/`로 옮겼다.** 코드가 런타임에 `Resources.Load<Sprite>`로 집어야 하기 때문이다.
  `manifest.json`의 PPU·9-슬라이스 테두리는 `.meta`에 직접 써 넣어 Unity를 켜지 않고 반영했다
- **글꼴은 OS 폰트에서 런타임에 TMP 자산을 만든다** (`TMP_FontAsset.CreateFontAsset(familyName, ...)`).
  한글 글리프를 가진 TMP 폰트 자산이 프로젝트에 없어서다. Pretendard → 맑은 고딕 순으로 찾는다.
  `TMP Essential Resources`는 패키지에서 추출해 `Assets/TextMesh Pro/`에 넣었다
- **입력은 새 입력 시스템.** `ProjectSettings.activeInputHandler: 1`이라 `StandaloneInputModule`은 동작하지 않는다.
  `InputSystemUIInputModule`을 붙여야 버튼이 눌린다 (붙이면 기본 액션을 스스로 할당한다)
- **스프라이트가 없으면 단색 사각형으로 떨어진다.** 팀 로고 10종이 아직 없어도 화면이 깨지지 않는다
  (팀 컬러 판 + 이니셜로 대체. `Resources/UI/Team/logo_<팀명>`을 넣으면 자동으로 바뀐다)

**관전을 위해 손본 기존 코드**

| 파일 | 변경 | 이유 |
|---|---|---|
| `LeagueRunner` | `BuildNextPlayerGameContext` · `BeginPlayerGame` · `CommitPlayerGame` 신설, 하루 확정 로직을 `ApplyDayScores`로 공용화 | 기존 `SimulateNextGame`은 내 경기까지 한 번에 돌려버려 관전할 틈이 없다. 내 경기만 세션으로 열고, 끝난 뒤 같은 날 AI 4경기를 돌려 확정한다 |
| `LeagueManager` | 위 3종 노출 + `CurrentTier` | UI 진입점 |
| `GameSession` | `Context` 프로퍼티 | 라인업·벤치·투수진을 그려야 한다 |
| `GamePlaybackDriver` | `SetSecondsPerAtBat` | 런타임 생성이라 인스펙터 값을 못 쓴다 |
| 🔴 `LeagueManager.ActiveInterruptHandler` 제거 | 교체 모드 판정을 `LiveGameController`로 이전 | **버그**: 리그 시작 시점의 모드가 `LeagueRunner`에 박혀, 리그 중에 수동으로 바꿔도 일시정지가 먹지 않았다. 모드는 매 타석 확인하는 것이 맞다 |

**검증** — 하니스 PASS 57 / FAIL 0 (기존 35 + 포스트시즌 15 유지, 관전 경로 22 신설).
관전 22건은 실제 CSV로 새 게임 → 자동 뽑기 → 라인업 자동편성 → 일정 → 타석 단위 전진 → 하루 확정 →
순위표·박스스코어까지 돌려 확인했다. 컴파일은 `net9.0` + `netstandard2.1`(C# 9) 양쪽 통과.

**남은 것**

| 항목 | 담당 |
|---|---|
| 팀 로고 10종 (`Resources/UI/Team/logo_<팀명>.png`) | 🔒 작성자. **실제 구단 로고를 로컬에 넣는다** (명세 3-3 · 커밋 제외) |
| ~~카드 베이스 3종 · 인벤토리/뽑기/강화 화면~~ | ✅ 세션 53에서 전 화면 구현 (2-7). 카드 베이스 PNG만 넣으면 카드가 완성된다 |
| ~~포스트시즌 화면~~ | ✅ 세션 53 `PostSeasonScreen` |
| 실기기 폰트 | OS 폰트 의존이라 모바일 빌드 전에 Pretendard TTF를 프로젝트에 넣어야 한다 |

---

### 2-7. UI 전체 구현 (세션 53 완료)

**앱 실행 → 타이틀 → 팀 선택 → 로비 → (뽑기 · 라인업 · 육성) → 리그 → 경기 관전 → 가을야구까지 전부 화면이 있다.**
화면 19장 · 위젯 16종 · 코어 12종. 전부 `UiBuilder` 좌표 조립 방식이고 프리팹은 쓰지 않는다.

| 분류 | 화면 | 데이터 출처 |
|---|---|---|
| 시작 | `TitleScreen` · `TeamSelectScreen` | `GameFlowManager` |
| 허브 | `LobbyScreen` (메뉴 11칸 + 재화 줄) | `PlayerDataManager` · `CurrencyManager` · `LineUpManager` |
| 리그 | `LeagueScreen` · `PostSeasonScreen` | `LeagueManager` · `PostSeasonRunner` |
| 경기 | `PreGameScreen` · `LiveGameScreen` · `PauseSubstitutionScreen` · `PostGameScreen` | 2-6 |
| 수급 | `GachaScreen` · `InventoryScreen` | `GachaManager` · `InventoryManager.GetFiltered` |
| 편성 | `LineUpScreen` (야수 9 · 벤치 5 · 투수 11) | `LineUpManager` · `LineUpAutoFill` |
| 육성 | `EnhanceScreen` · `TrainScreen` · `CombineScreen` · `DismantleScreen` · `GoldenGloveCraftScreen` | 각 매니저 |
| 오버레이 | `CardDetailScreen` · `CardPickerScreen` | `CardDisplayInfo` |

**공용 구조 (중복을 없앤 곳)**

- `CardDisplayInfo` — instanceId 하나로 마스터 + 인스턴스 + 최종 스탯을 모은 **읽기 전용 구조체**.
  모든 카드 UI가 이것만 본다. 화면이 `CardStatsCalculator`를 직접 부르지 않는다
- `CardPickerScreen` — 강화 · 훈련 · 조합 · 분해 · 라인업이 **같은 선택 모달**을 쓴다.
  고를 수 있는 카드 판정만 `Func<CardDisplayInfo, bool>`로 주입한다
- `CardActionScreen` — 육성·경제 화면 5장의 공통 틀(제목 · 재화 줄 · 본문 · 로비 버튼)
- `CardView`(상세·사진 포함) / `CardCellView`(그리드·사진 없음) **2단 분리** —
  카드 1장이 사진 768×960을 물고 있어, 200장 그리드에 전체 카드를 깔면 메모리가 터진다.
  그리드는 축약 타일, 상세만 전체 카드. 사진은 `PlayerPhotoProvider`가 **12장 상한 LRU**로 들고 있다가 화면을 떠날 때 내린다
- `ToastView` — 매니저가 bool만 돌려주므로 성공·실패를 알릴 창구가 필요했다. 흐름 제어기가 `Update`에서 깎는다

**바뀐 기존 코드**

| 파일 | 변경 | 이유 |
|---|---|---|
| `GachaResult` | `InstanceId` 추가 (+ 4인자 생성자) | 뽑기 화면이 **방금 뽑은 카드**를 그려야 한다. 기존엔 `AddCard`의 반환값을 버려 화면이 결과를 특정할 수 없었다 |
| `GachaManager` | `PityLimit` 노출 · Roll1/Roll10이 instanceId를 담아 반환 | 천장 `45 / 50` 표기 · 위와 같음 |
| `LeagueScreen` | 로비 버튼 · 가을야구 버튼 추가 | 로비 중심 흐름으로 재편 |

**검증** — 하니스 **PASS 87 / FAIL 0** (기존 35 + 포스트시즌 15 + 관전 22 + **화면 데이터 경로 30 신설**).
화면 데이터 경로 30건은 실제 CSV로 표시 정보 · 필터 · 뽑기 instanceId · 강화(전용 카드) · 훈련 · 돌파 ·
분해(미리보기/보상/카드 소멸) · 조합 · 제작 비용 · 라인업 슬롯·타순 거절 · 색 변환까지 확인한다.
컴파일은 `net9.0` + `netstandard2.1`(C# 9) 양쪽 통과.

**Desktop ↔ CLI 분업은 문서로 고정했다** — `Design/handoff/디자인_요청서.md`
(단계별 담당 · 화면별 데이터 출처 · 넣으면 바로 반영되는 애셋 경로 · 요청 문구 틀).

**남은 것**

| 항목 | 담당 | 없을 때 |
|---|---|---|
| 실제 구단 로고 10종 | 🔒 작성자 | 팀 컬러 + 이니셜로 대체 |
| 선수 CSV 업데이트 (시그·골글) | 🔒 작성자 | 시그 뽑기 빈 결과 · 골글 제작 실패 유지 |
| 누끼 사진 | 🔒 작성자 | 카드 상세의 사진 자리만 빈다 |
| 카드 베이스 3종 PNG | 🔒 작성자 (보유분) | 팀색 반투명 패널로 대체 |
| ~~뽑기·강화 연출 · 카드 3D 플립~~ | ✅ 세션 54 (2-8) | — |
| 로드맵 11 튜토리얼 | 최종 | — |

---

### 2-8. 연출 (세션 54 완료)

**트윈 코어** — 뷰가 MonoBehaviour가 아니라 코루틴을 못 쓰므로 중앙 틱 방식으로 만들었다.
`AppFlowController.Update`가 `UiAnimator.Tick(Time.unscaledDeltaTime)` 하나만 부른다.

| 파일 | 역할 |
|---|---|
| `UiTween` | 지속시간 · 지연 · 이징 · 완료 콜백을 가진 애니메이션 1개 |
| `UiAnimator` | 활성 트윈 목록을 매 프레임 갱신. Tick 중 추가분은 다음 프레임에 합쳐 목록이 흔들리지 않게 한다 |
| `UiEase` | Linear · InCubic · OutCubic · OutBack · Pulse |
| `UiEffects` | FadeIn · FadeOutAndHide · SlideUp · Pop · Flash · CountUp · Flip · Spin · SpinForever + 파티클 창구 |
| `UiEffectLayer` | 화면 맨 위 파티클 레이어. Image 조각 160개를 돌려쓴다 |
| `UiParticleSettings` | 연출 8종 프리셋(개수 · 스프라이트 · 색 · 속도 · 중력 · 수명 · 회전) |

🔴 **Unity `ParticleSystem`을 쓰지 않은 이유** — ScreenSpace-Overlay 캔버스 위로는 월드 렌더러가 그려지지 않는다.
외부 에셋(`UIParticle` 등)도 결국 파티클을 캔버스 메시로 다시 그려 이 문제를 푼다.
패키지 해석 실패가 전체 컴파일을 깨뜨릴 수 있고 Unity를 켜 검증할 수 없어, **UI 네이티브로 직접 구현**했다.
VFX Graph나 에셋스토어 파티클 프리팹을 쓰려면 캔버스를 `ScreenSpaceCamera`로 바꾸고 전용 카메라를 세워야 한다 (후순위).

**외부 파티클 애셋을 쓰는 방법** — `Assets/Resources/UI/Fx/`의 `spark.png` · `star.png` · `confetti.png`를
같은 이름으로 덮어쓰면 코드 수정 없이 바뀐다. 흰색 기준으로 그리면 프리셋 색으로 틴트된다.
(현재 파일은 파이프라인으로 생성한 기본 도형이다)

**들어간 연출**

| 위치 | 연출 |
|---|---|
| 모든 화면 | 전환 시 페이드 인 (0.16초) |
| 중계 로그 | 행이 아래에서 올라오며 등장 · 홈런은 행 전체 금색 플래시 + 색종이 40개 · 득점은 `+N점` 배지 팝 + 불꽃 14개 |
| 스코어보드 | 점수가 오른 쪽만 팝 + 금색 플래시 + 파티클 |
| 베이스 | 도루 시 주자 점이 출발 → 도착 베이스로 이동. 성공은 도착 베이스 팝 + 파티클, 실패는 붉은 점 |
| 일시정지 | 예약됨 상태에서 `spinner_00~07` 8프레임 회전 (애셋 없으면 Z축 회전으로 대체) |
| 경기 전 | 양 팀 심볼 팝 + 라인업 18행 순차 등장 |
| 경기 후 | FINAL/WIN 팝 + 점수 팝 · 승리면 색종이 |
| 뽑기 | 결과 카드가 0.08초 간격으로 순차 공개 · 5성·시그·골글은 플래시 + 파티클 |
| 카드 상세 | 누르면 가운데에서 눌렸다 펴지며 앞뒤 전환 (오버레이 캔버스라 3D 회전 대신 스케일 플립) |
| 강화 | 대상 줄 플래시 + 팝 + 파티클 |
| 훈련 | 스탯 4줄이 0.06초 간격으로 플래시 + 팝 · 돌파는 금색 플래시 + 별 파티클 |
| 조합 | 승급 시 결과 줄 플래시 + 별 32개 |
| 골글 제작 | 결과 줄 팝 + 금색 별 36개 |
| 가을야구 | 우승 확정 시 1회 — 우리 팀이면 색종이 64개 |
| 로비 | 메뉴 11칸 순차 팝 |
| 토스트 | 아래에서 올라오며 등장, 시간이 지나면 페이드 아웃 |

**검증** — 하니스 **PASS 101 / FAIL 0** (연출 코어 14건 신설: 진행값 · 완료 1회 · 지연 · 취소 · 이징 양 끝 · 프리셋 8종).

### 2-5. 미적용 개선 후보 (작성자 판단 대기)

검수 중 발견했으나 적용하지 않은 것들. 재량으로 판단하며, 다시 꺼내지 않는다.

| 대상 | 내용 |
|---|---|
| `CardCSVLoader` | `ReadCSV`에 `asset == null` 검사 없음 / `ParseHeaders`에 `.Trim()` 없음 / `throw new Exception` → `ArgumentException` |
| `CardMasterData` 계열 | `Position`이 문자열(오타가 컴파일에서 안 잡힘) / `OVR` → `BaseOVR` / `HitterMasterData.Run` → `Speed` / 생성자 매개변수 12개 전부 `int` |
| `LoadHitters`/`LoadPitchers` 공통화 | 보류. 앱 실행당 1회 호출이라 성능 무관, 카드 종류가 2개로 고정. **로더에 검사 로직을 추가하는 시점에 재판단** |
| `InventoryManager.TryExpandCapacityWithGold` | 인벤토리가 `CurrencyManager` + 가격 정책을 앎(SRP). 호출부 0건 + 단일 가격이라 **누진 곡선 도입 시점에 분리** |
| `SingletonBehaviour` 전환 | 검수 차례가 온 매니저부터. `OnSingletonAwake`가 필요한 건 `LineUpManager`(슬롯 초기화) · `LeagueManager`(세이브 서비스 생성) 2개, 나머지는 `Awake` 삭제로 끝 |
| `GoldenGloveCraftManager` 코드 기본값 | 확정치의 1/166(300 / 15,000 / 20). 씬 값이 맞아 지금은 정상이나 **필드 개명 한 번이면 씬 값이 풀려 조용히 무너진다.** 작성자가 인게임 밸런싱 때 정리 |
| 시그니쳐 뽑기 빈 결과 2.94% | 5성 중 15%가 시그 풀을 찾는데 CSV가 비어 있어 `null` 반환(10,000회 중 294회). 천장도 49에서 영구 대기. **시그 CSV 입력으로 해소된다** |
| `BoxScoreBuilder` 투수 등판 순서 | 타석 로그를 전부 돌린 뒤 도루 로그를 처리하므로, 타자를 한 명도 상대하지 않고 **도루자 아웃만 잡은 투수**가 목록 맨 뒤로 간다. 로그에 전역 순번이 없어 보류 |
| `SingletonBehaviour`에 `OnDestroy` 없음 | `Instance`를 비우지 않아 도메인 리로드를 끈 에디터에서 죽은 참조가 남을 수 있다. 실기기에는 영향 없음 |

---

## 3. 프로젝트 불변 규칙

### 3-1. cardId는 append-only 🔴

로스터 SO(`AiTeamRosterData`)와 `StartingSignatureTable`이 **cardId만 저장**하므로,
CSV에서 cardId를 재배치하면 **모든 SO가 예외·로그·컴파일 에러 없이 조용히 오염된다.**

| 허용 | 금지 |
|---|---|
| 새 카드를 맨 뒤 번호로 추가 | 기존 cardId 재배치·재정렬 |
| 기존 카드의 스탯·이름 수정 | 삭제한 cardId 재사용 |
| 시트에서 행 정렬해 보기 (파서가 헤더 기반) | 정렬 결과로 cardId 재부여 |

- 신규 시작 번호: 타자 `160~` / 투수 `50167~`
- 카드 제외 시 **행 삭제보다 cardId를 비워두는 편이 안전** — 검증기가 "없는 cardId"로 잡아준다

### 3-2. 소스 인코딩

- `.cs`는 **UTF-8 BOM 포함**. 루트 `.editorconfig`(`[*.cs] charset = utf-8-bom`)로 강제
- Unity Roslyn은 BOM 없는 소스를 UTF-8로 가정 → CP949 파일의 **문자열 리터럴이 화면·콘솔에 깨져 노출**된다
- CSV는 UTF-8 **BOM 없음** (구글 시트 내보내기 기본값). `TextAsset.bytes`로 받아 직접 디코딩

### 3-3. 테스트는 프로젝트에 넣지 않는다

- 검증은 **스크래치패드 dotnet 하니스**(UnityEngine 최소 셰임 + `JsonUtility` 재현 + 실제 CSV 로드)에서만 한다
- 프로젝트 테스트 파일 **0개 유지**. 하니스는 검증 후 삭제
- **검증 하니스** (세션 46~48): 컴파일 + 런타임 검증 50건. `dotnet run -c Release`로 실행한다
  - 세이브 왕복(리그·포스트시즌) · 손상 세이브 거부 · 일정 결정성/공정성
  - 재화 규약(`SpendAll` 중복·음수 복원) · 인벤 일괄 제거 원자성 · 저장소 원자적 쓰기
  - **실제 CSV 325장 파싱** (cardId 유일성 · 포지션 해석 · OVR = 4스탯 평균 · 팀 10개)
  - **확률 실측**: 조합 승급(75/22.5/2.5%) · 뽑기 등급(70/25/5%) · 천장 50회 · 1000경기 시뮬 지표
  - `JsonUtility`는 셰임에서 리플렉션 기반으로 재현했다 (공개 필드만 직렬화하는 Unity 규칙)
  - 세션 48 추가: **투수 교체 팀 판별** · **인터럽트 교체 3종**(벤치 중복·체력 리셋·강판 재투입) · **실책 진루** ·
    **투수 이닝 = 타석 아웃 + 도루자 아웃** · **세이브 부분 실패 롤백** · **포스트시즌 보상 15건**(도달 단계·중복 수령·세이브 왕복)
- **UI 셰임 추가** (세션 52, 세션 53에 `Resources.UnloadAsset` 등 보강): `UnityUiShim.cs` — `Vector2/3/4` · `Color` · `RectTransform` · `Canvas` · `CanvasScaler` ·
  `Image` · `Button` · `ScrollRect` · `EventSystem` · `InputSystemUIInputModule` · `TMP_Text` 등 최소 표면.
  UI 코드도 Unity를 켜지 않고 컴파일 검증한다
- **컴파일 검증 하니스** (세션 46 신설): 스크래치패드에 `UnityShim.cs`(UnityEngine 최소 셰임) + `harness.csproj`를 두고
  `dotnet build -p:GameRoot=<프로젝트 경로>`로 `Assets/Scripts/**` 전체를 컴파일한다. Unity를 켜지 않고 오류를 잡는다.
- **`StatBaseline` 드리프트는 에디터 메뉴로도 본다** — `Tools/BaseBallManager/StatBaseline 드리프트 측정`.
  하니스를 켜지 않고 Unity 안에서 2-1을 확인할 수 있다 (세션 48 신설)
  셰임이 덮는 범위: `MonoBehaviour` · `ScriptableObject` · `Debug` · `Mathf` · `Random` · `JsonUtility` · `Application` · `Resources` · `TextAsset` + 직렬화 속성 8종
- **API 표면 검사 하니스** (세션 48 신설): 같은 스크립트를 `netstandard2.1` + `LangVersion 9.0` **라이브러리로 한 번 더 컴파일**한다.
  실행용 하니스는 `net9.0`이라 **Unity에 없는 BCL 오버로드를 통과시킨다** — `File.Move(string, string, bool)`을 그렇게 놓쳐
  세션 48 커밋이 Unity에서 `CS1501`로 깨졌다. 프로젝트 설정은 `apiCompatibilityLevel: 6`(.NET Standard 2.1) · `LangVersion 9.0`.
  **하니스가 통과해도 이 검사를 함께 돌려야 Unity를 켜기 전에 잡힌다.**
- 하니스 함정: `SingletonBehaviour.Awake`는 `Instance`가 있으면 조기 반환한다. 섹션마다 새 매니저를 만들려면
  `<Instance>k__BackingField`를 리플렉션으로 null로 밀어야 한다. 미전환 매니저는 백킹 필드가 자기 자신에 있으므로 `BaseType`을 따라 올라가며 찾는다

### 3-4. 코딩 컨벤션 (CLAUDE.md 보충)

- `if` 중괄호: 본문 **한 줄이면 생략, 두 줄 이상이면 사용**
- 주석: **public은 `<summary>` 2줄 이내 / private는 `//` 1줄 이내 / 메서드 내부 주석 금지** (세션 46 확정)
  - **기획서 참조를 달지 않는다.** `(기획서 9.1)` 같은 인용은 주석·`[Header]`·`[Tooltip]`·`Debug` 로그 어디에도 쓰지 않는다.
    작성자가 기획서를 다 알고 있어 장·절 번호가 정보가 되지 않고, 개정되면 번호만 어긋난 채 남는다 (세션 49에 102건 일괄 제거)
  - 근거·트레이드오프는 PROGRESS와 응답에 쓴다. 설명하고 싶은 블록은 주석 대신 **메서드로 추출해 이름으로 드러낸다**
- 검수 응답은 지적과 수정안을 **코드 단에서 함께**, `diff` 블록으로 기존/수정 구분
- 검수에서 발견한 결함의 수정안은 **빈 뼈대가 아니라 완성 코드**로 제시
- 작성자가 지적을 안 고치고 넘어가면 **재량 판단**으로 보고 다시 꺼내지 않는다

---

## 4. 확정 설계 결정

### 4-1. 레이어 구조

```
Cards / CSVParse      마스터 데이터 (CSV) · CardInstance (보유 카드)
Inventory / Gacha / Enhance / Train / Combine / Dismantle / GoldenGlove / Currency
Line Up               슬롯 편성 (야수 9 + 벤치 5 + 투수 SP5·RP5·CP1)
Builders              브릿지 — 게임 데이터 → 시뮬 입력 (양쪽에 의존하므로 별도 폴더)
Simulation            경기 상태·진행 (순수 C#, Cards 무의존)
ProbabilityModels     스탯 → 확률 변환 (순수 C#)
Record                박스스코어 집계 (사후 변환)
League                일정 · 순위표 · 진행 · 포스트시즌
Player / Save         세이브 · 시작 플로우
Core                  SingletonBehaviour
```
**씬 하이어라키** (세션 49) — 매니저 15종을 한글 그룹 7개 아래로 묶었다. 루트 17 → 9개

```
데이터        CardDataManager · PlayerDataManager
보유 관리     InventoryManager · CurrencyManager
카드 수급     GachaManager · GoldenGloveCraftManager · CombineManager · DismantleManager
카드 육성     EnhanceManager · TrainManager · BreakthroughManager
라인업        LineUpManager
리그          LeagueManager · AiRosterManager
게임 흐름     GameFlowManager
```

- `DontDestroyOnLoad`는 **루트에만 걸린다.** 자식이 된 매니저를 살리려고
  `SingletonBehaviour`가 `transform.root.gameObject`에 건다 — 그룹째로 넘어간다
- 중복 인스턴스는 `Destroy(gameObject)`로 **자기 자신만** 지운다. 부모를 지우면 형제 매니저까지 사라진다
- 매니저를 추가할 때는 **반드시 그룹 중 하나의 자식**으로 넣는다. 루트에 두면 그룹 규칙이 무너진다


- **시뮬 코어는 MonoBehaviour 배제** — 리그 일괄 시뮬을 UI 없이 고속 반복하기 위함 (기획서 원칙)
- `Simulation/`은 `Cards/`를 모른다. 강화·훈련이 반영된 **최종값 스냅샷(struct)만** 주입받는다

### 4-2. 규약

| 규약 | 내용 |
|---|---|
| `-1` 센티넬 | 시뮬 코어의 "없음" (베이스 주자, 빈 슬롯, 투수 슬롯 소진). **산술에 들어가는 값에는 쓰지 않는다** (`GetStatBonus` 실패값이 `0`인 이유) |
| `0` 센티넬 | 에디터 SO의 빈 카드 슬롯. cardId가 1부터라 안전하고 `int` 기본값이 곧 빈 슬롯 |
| 컬렉션 반환 | 실패 시 `null`이 아니라 **빈 컬렉션** (CLAUDE.md 3-2) |
| 투수 배열 | `[0]=SP / [1~5]=RP / [6]=CP` 7칸 |
| 공수 판별 | **확률 모델은 `GameState.IsTopInning`을 직접 읽지 않는다.** 호출부가 타석 시작 시점에 캡처한 `isTopInning`을 매개변수로 넘긴다 (`StealCalculator.IsSuccess` · `PitcherChangeEvaluator.GetNextPitcherSlot`) |
| 실패 시 전부 롤백 | `Restore` · `BuildRosters` · 임포터 — **부분 성공 상태를 남기지 않는다** |
| 재화 소모 | `SpendAll`은 "전부 검사 → 전부 차감" 2패스. 강화·훈련·돌파는 되돌릴 수 없어 부분 차감이 곧 영구 손실 |
| 강화 전용 카드 | 인벤토리 카드가 아니라 **재화**(`CurrencyType`). 카드로 만들면 마스터 CSV에 스탯·포지션이 없는 유령 카드가 200장 한도를 먹고 라인업·분해·필터가 전부 예외 분기를 갖는다 |
| 소모 순서 | **재료 소멸보다 결과 확보를 먼저 확인** — 후보 풀이 비면 재료만 먹고 카드를 못 준다 (골글 제작·카드 조합에서 실제로 밟은 교훈) |

### 4-3. 표현할 수 없는 상태는 만들지 않는다

- `AiHitterSlot`에 `battingOrder` 필드 없음 — **배열 인덱스가 곧 타순.** 필드를 두면 "3번이 두 명"이 표현 가능해지고 검증 코드가 필요해진다
- `LeagueTierEntry`에 `LeagueTier` 필드 없음 — 같은 이유. 대가는 인스펙터에 `Element 0`으로만 보이는 것
- 딕셔너리는 **선언 시 생성 + `readonly`** — null이 되는 순간 자체가 없어져 조회 메서드마다 null 검사를 붙이는 구조가 끊긴다

### 4-4. 데이터 소유권

| 데이터 | 소유자 | 이유 |
|---|---|---|
| 카드 마스터 325장 | CSV (구글 시트) | 벌크 + OVR 수식은 시트가 적합 |
| AI 로스터 편성 | SO (`AiTeamRosterData`) | 슬롯별 판단이라 인스펙터가 적합 |
| 티어별 수치 (경기 수·보정·보상) | SO (`LeagueTierTable`) | MonoBehaviour에 두면 씬마다 값이 갈라진다 |
| 확률·비용 튜닝 노브 | `[SerializeField]` | 게임 규칙 수치도 변경 가능성이 있으면 열어둔다 |
| 데이터 계약 (강화 계수 등) | `const` | 세이브에 레벨만 저장되고 스탯은 재계산 → 값 변경이 기존 카드에 소급 적용된다 |

- 순수 C# 클래스는 `[SerializeField]` 불가 → 인스펙터 튜닝이 필요하면 **MonoBehaviour가 생성자로 주입**한다
- `StatBaseline`(카드 풀 평균)은 단일 출처. 네 군데 공식이 같은 값을 쓰는데 복제하면 CSV 개편 시 한쪽만 고쳐진다

### 4-5. 시뮬 엔진 주의점

- **`isTopInning` / `scoreBefore` / `inningRunsBefore`는 `Apply()` 전에 캡처한다.**
  `Apply()` 내부 `AddOut()`이 3아웃 시 공수를 반전시키므로, 이후 참조하면 **엉뚱한 팀**의 상태를 읽는다
  (세션 25·38·48에서 같은 원인으로 버그 3건 발생)
- **`IsTopInning == true`는 초 = 원정 공격 = 홈 수비.** 투수 판별 시 반전 주의
- **`SimulationContext`는 이름과 달리 라인업 배열이 mutable** — `ApplyInterruptDecision`이 직접 덮어쓴다.
  AI 로스터 원본을 그대로 넘기면 대타 교체 1회가 고정 로스터를 영구 오염시킨다 → `CopyLineup`으로 사본 전달
- **`AddOut()`을 두 번 부르거나 그 뒤에 `AddRun()`을 부르는 코드는 3아웃 가드를 반드시 둔다.**
  병살·희생플라이가 그렇다. 가드가 없으면 득점이 공수가 바뀐 **상대 팀**에 들어간다
- **9회 초 종료 시 홈팀이 앞서면 말 공격 없이 종료** (`GameState.AddOut`). 없으면 득실차가 부풀려져 순위 타이브레이커가 왜곡된다
- 진행 루프는 `GameSession` 한 벌 — `SimulateGame()`도 `while (session.StepAtBat()) { }` 로 경유한다.
  두 루프를 따로 두면 일괄 시뮬과 실시간 관전의 규칙이 언젠가 갈라진다

### 4-6. 로드맵 9번 UI 구성 (확정, 코드 착수는 디자인 후)

| 화면 | 띄우는 것 | 데이터 출처 |
|---|---|---|
| 경기 전 | 양 팀 라인업 · 로고 · 선발 · 해당 리그 상대전적 | `SimulationContext` + `TeamRecord` |
| 경기 중 | 이닝/아웃/베이스 · 스코어 · 타석 로그 자동 흐름 · 일시정지 | `GameSession` |
| 경기 후 | 라인스코어 · R/H/E · 선수별 기록 | `BoxScore` |
| 일시정지 | 벤치 야수 / 대기 투수 + 교체 버튼 | `LiveGameController` |

- 실시간 로그는 타석마다 **자동 진행**(탭 넘김 아님) → UI에 코루틴 타이머 필요
- 시뮬 진행 중 조작은 **일시정지 · 배속(1 · 2 · 4) · 건너뛰기(결과까지 바로)** (기획서 8.5)

---

## 5. 확정 수치

### 5-1. 밸런스 (1000경기 실측 vs KBO)

편차 정규화(`StatBaseline.GetEdge`) 도입으로 튜닝 완료.

| 지표 | 실측 | KBO |
|---|---|---|
| 타율 / 출루율 / 장타율 | .270 / .337 / .401 | .270 / .345 / .400 |
| 삼진율 / 볼넷율 / 홈런율 | 17.6% / 9.0% / 1.8% | 17.5% / 9.3% / 2.0% |
| 경기당 총득점 | 8.53 | ~9.0 |
| 경기당 도루 / 성공률 | 1.42개 / 70.3% | 1.2~1.6 / ~70% |

**의도적으로 수용한 차이**
- 출루율 -.008 — 사구(HBP)가 모델에 없음. 구조적으로 낮게 나오는 것이 정상
- 득점 -0.5 — 진루 규칙 단순화(1·2루 태그업 없음, 실책 후 추가 진루 없음). 여기서 안타 확률을 올리면 타율이 목표를 벗어난다

**v1.0 제외 확정**: 태그업 중 아웃 · 삼중살 · 사구 · 희생번트 · 대주자 교체 · 포지션 스왑 · 타이브레이커 경기 · 일괄 시뮬

### 5-2. 리그 티어 (`LeagueTierTable.asset`, 21행 입력 완료)

| 티어 | 경기 수 | `_statBonus` | `_goldReward` |
|---|---|---|---|
| `Basic1~3` | 9 / 36 / 36 | 0 | 3,000 / 8,000 / 8,000 |
| `Rookie1~3` | 54 | 2 | 15,000 |
| `Amateur1~3` | 81 | 4 | 25,000 |
| `Pro1~3` | 108 | 7 | 40,000 |
| `Minor1~Minor3` | 144 | 10 / 12 / 14 | 60,000 |
| `Major1~Major3` | 144 | 15 / 17 / 19 | 85,000 / 92,500 / 100,000 |
| `Legend1~Legend3` | 144 | 20 / 24 / 30 | 150,000 / 200,000 / 250,000 |

- 골글 포인트는 **프로1부터** 지급 (500~5,000) — 골글 제작을 중후반으로 게이팅
- 경기당 보상 확률 50~100%. **`Basic1`의 0%는 의도된 값** — 9경기짜리 첫 리그는 맛보기라 육성 재료를 주지 않는다
- 경기당 보상은 **승패와 무관하게 지급** — 못 이기는 구간에서 보급이 끊기면 영영 따라잡을 수 없다

### 5-3. `Minor1~Legend3` 난이도 곡선 (세션 48 입력 완료)

| 티어 | `_statBonus` | 이 티어에서 승률 .540이 되는 플레이어 육성량 |
|---|---|---|
| `Minor1` / `Minor2` / `Minor3` | 10 / 12 / 14 | 전 스탯 +8.5 / +10.5 / +12.5 (강화 4~6) |
| `Major1` / `Major2` / `Major3` | 15 / 17 / 19 | +13.5 / +15.5 / +17.5 (강화 7~9) |
| `Legend1` / `Legend2` / `Legend3` | 20 / 24 / 30 | +18.5 / +22.5 / +28.5 (강화 10 + 훈련) |

- 실측 경험식: **`AI _statBonus ≈ 플레이어 스탯 증가분 + 1.5`** 에서 승률 .540 (강화 레벨 N = 전 스탯 +2N)
- 플레이어 상한은 강화 10(+20) + 훈련 50(스탯당 평균 +24.5) = **약 +44.5**.
  `Legend3`의 30은 만렙 플레이어가 확실히 이기는 지점이라 **엔드 콘텐츠 완주 보상**으로 설계된 값이다
- 이전에는 9티어가 전부 10이라 8단계가 같은 경험의 반복이었다. 이제 단조 증가 곡선이 생겼다


### 5-4. 재화 · 제작 비용

**골든글러브 제작** (작성자 확정 — 엔드 콘텐츠이므로 쉽게 만들 수 없어야 함)

| 제작 | 골글 포인트 | 포인트 | 훈련 카드 |
|---|---|---|---|
| 일반 (전체 랜덤) | 50,000 | **2,000,000** | 100 |
| 팀 선택 | 100,000 | 5,000,000 | 300 |

> 포인트는 세션 48에 1,000,000 → **2,000,000**으로 올렸다 (기획서 4장 초안치에서 상향).
> 코드 기본값도 같은 값으로 맞춰 뒀다 — 필드 개명으로 씬 값이 풀려도 조용히 무너지지 않는다.

**포스트시즌 보상** (세션 48 입력 — 도달한 가장 높은 단계 하나만 지급)

| 단계 | 골드 | 골글 포인트 | 시그권 | 골카 전용 |
|---|---|---|---|---|
| 와일드카드 진출 | 50,000 | 100 | 0 | 0 |
| 준플레이오프 진출 | 150,000 | 150 | 0 | 0 |
| 플레이오프 진출 | 300,000 | 200 | 1 | 0 |
| 한국시리즈 진출 | 500,000 | 300 | 1 | 1 |
| **한국시리즈 우승** | 1,000,000 | 500 | 2 | 1 |

- 티어와 무관한 고정값이다. `Minor1` 우승과 `Legend3` 우승이 같은 보상을 준다
- 정규시즌 1위도 골카 전용을 1장 받으므로, **1위 + 한국시리즈 진출이면 한 시즌에 2장**이 들어온다
- ⚠️ 골드가 정규시즌 보상을 크게 앞선다 (`Legend3` 1위 250,000 대비 우승 1,000,000 = 4배 / `Minor1` 기준 16.7배).
  다만 **골드 싱크가 인벤 확장(1회 1,000골드) 하나뿐**이라 이미 중반부터 남아도는 재화다 —
  기획서 9.3의 "확장 비용 누진 여부 TBD"가 풀리기 전에는 여기서 조정해도 의미가 크지 않다


**카드 조합** — 재료 3장 → 1장. 무작위 재료 1장의 등급을 기준으로 승급 판정(3→4: 25%, 4→5: 10%, 연쇄 가능)

| 재료 구성 | 3성 | 4성 | 5성 |
|---|---|---|---|
| 3/3/3 | 74.8% | 22.5% | 2.7% |
| 4/4/4 | 0% | 90.2% | 9.8% |
| 4/5/5 | 0% | 29.8% | 70.2% |

- 시그·골글은 5성 고정이라 승급 없이 같은 종류 안에서 리롤(중복 허용)
- ⚠️ 포인트의 유일한 획득 경로가 **분해**다. 승급 확률이 후하면 잉여 3성이 전부 조합으로 흘러 포인트 경제가 멈춘다
- ⚠️ 골글 조합은 사실상 죽은 기능(3장 태워 1장 = 순손실 2장). 규칙 일관성 때문에 막지 않았을 뿐

**시작 지급**: 일반 뽑기권 **150장** + 시작 시그니쳐 1장 (인벤 한도 200)
- 근거 실측(각 1000회): 50장 37.1% / 100장 94.7% / 120장 97.1% 라인업 완성률
- 뽑기권 재획득 경로가 리그 보상뿐이고 리그는 라인업이 있어야 입장 가능 → 못 채우면 데드락.
  구제 지급·분해 보상 추가 대신 **지급량 상향으로 종결**(작성자 결정)

---

## 6. 과거에 실제로 낸 버그 유형 (재발 방지)

| 유형 | 사례 |
|---|---|
| **인접한 비슷한 메서드를 복사** | `ParseCardGrade`가 `ParseCardType`의 `"N"/"S"/"G"`를 그대로 물려받아 게임이 아예 안 뜸. "모양만 바꾸는" 리팩토링에서도 분기 값이 바뀔 수 있다 |
| **공수 판별 반전** | `GetNextPitcherSlot`이 `!IsTopInning`으로 판별 → 지고 있을 때 마무리 투입. 세션 23에서 고친 버그가 26에 되살아났고, **48에서 세 번째로 재발**(`Apply()` 이후의 `gameState.IsTopInning`을 읽음). 3,000경기 중 이닝 경계 교체의 20%가 반대 팀 기준으로 판단. 이번엔 매개변수로 못 박아 구조적으로 막았다 |
| **`Apply()` 이후 상태 참조** | 인터럽트 교체가 상대 팀에 적용 → AI 벤치가 빈 배열이라 `IndexOutOfRangeException` |
| **얕은 복사 후 원본 Clear** | `InterruptDecision`에 리스트 참조를 넘기고 `_pending.Clear()` → 반환 객체까지 비워짐 |
| **씬 인스펙터 값이 코드 기본값을 덮음** | `_useAiRosterForPlayerTeam`이 씬에 `1`로 남아 **AI 로스터로 리그가 돌고 있었음.** 필드 개명 시 씬 값이 풀리는 것도 같은 계열 |
| **검사 순서** | 카드 조합에서 중복 재료 검사를 존재 검사보다 뒤에 두면 1장으로 3장 조합이 성립(카드 복제) |
| **반환값을 버림** | `Restore`를 `bool`로 바꿨는데 호출부가 안 받아 인벤이 빈 채로 "이어하기 성공" 보고 |
| **선발 기준 오용** | `LineUpAutoFill`이 OVR로 선수 선발 → OVR은 4스탯 단순 평균이라 타자 정확과 상관 +0.33뿐. 타율 .207로 붕괴 |
| **전제가 깨진 공식** | `0.22 + 0.30 * (구위̂ - 정확̂)`는 "두 스탯군 평균이 같다"를 전제. 실제 11점 차라 볼넷 매치업의 96.5%가 하한에 고정 |
| **케이스를 합치며 규칙이 흡수됨** | `switch`에서 `Walk`와 `Error`를 한 케이스로 묶자 실책이 밀어내기로 바뀜(기획서는 전원 +1베이스). 1,000경기 중 58회 진루 누락. **중복 제거는 두 케이스의 규칙이 같을 때만 한다** |
| **쓰이지 않는 검사** | `GameState.IsHitterUsed`를 만들어 두고 읽는 곳이 0곳이라 대타 재투입이 뚫려 있었다. **Mark만 있고 Is가 없으면 그 불변식은 없는 것이다** |
| **재생성으로 상태가 초기화됨** | 인터럽트가 현재 등판 슬롯을 다시 지정하면 `new PitcherState(...)`가 체력을 만땅으로 되돌렸다(20→80). **같은 대상으로의 교체는 no-op이 아니라 리셋이다** |
| **부분 적용 후 실패 반환** | `PlayerSaveService.Load`가 플레이어 데이터를 먼저 덮어쓴 뒤 인벤 복원에 실패 → `false`인데 팀·티어는 이미 바뀜. **검증을 전부 끝낸 뒤 적용한다** |

📝 테스트가 실패하면 **먼저 기대값 산수를 의심한다.** 세션 37·40에서 실패 7건이 전부 테스트 오류였고 프로덕션 코드는 정상이었다.

---

## 7. 세션 이력 요약

| 세션 (기간) | 한 일 |
|---|---|
| 1~5 (06-13 ~ 07-03) | CSV 포맷 확정 · 카드 마스터 데이터 모델(추상 클래스 + 타자/투수) · `CardCSVLoader` · `CardInstance` · `CardDataManager` |
| 6 (07-05) | 인벤토리 시스템 — `InventoryManager` · `CardFilter`(enum + `None` 센티넬 방식) |
| 7 (07-06) | 기획서 최종본 확정 (교체 모드 · 벤치 5칸 · 10연 천장 · KBO 승률 · `ISaveStorage`) + GitHub 마일스톤 12개 |
| 8~9 (07-08) | 뽑기 시스템 — 확률표 · 10연 천장 · 50연 팀 확정 · `PlayerDataManager` |
| 10~11 (07-09 ~ 07-10) | 강화 시스템 — 동일 카드 판정 · 재료 검증 · `ApplyEnhance` |
| 12 (07-11) | 훈련·돌파 — `TrainManager` / `BreakthroughManager` SRP 분리, `_trainDelta`를 `IReadOnlyList`로 노출 |
| 13~14 (07-12 ~ 07-16) | 라인업 — 포지션 enum + 파서, `LineUpManager` 전체 (야수 9 · 벤치 5 · 투수 11) |
| 15~16 (07-17 ~ 07-19) | 시뮬 데이터 구조 — 스냅샷 struct · `SimulationContext` · `GameState` · `PitcherState` |
| 17~20 (07-19 ~ 07-25) | 타석 확률 모델(`BatterOutcomeCalculator`) + 진루 처리(`BaseRunningCalculator`) 전 케이스 |
| 21~23 (07-25 ~ 08-01) | 투구 수 산출 · 투수 피로 패널티 · 교체 판단 · 불펜 운영 |
| 24~25 (08-01 ~ 08-02) | 경기 루프 통합(`GameSimulator`) + 코드 리뷰 반영 (순서 의존성 제거, `-1` 센티넬 도입) |
| 26~27 (08-03 ~ 08-06) | 인터럽트·수동 교체 — `IGameInterruptHandler` · 사용 완료 트래킹 · `LiveGameController` |
| 28 (08-08) | 타순 중복 검증 버그 수정 + 라인업 조회 API. **"시뮬 엔진이 한 번도 실행된 적 없음"(데이터 브릿지 부재) 발견** |
| 29 (08-08) | 데이터 브릿지 — `CardStatsCalculator`(기획서 1.4 공식) · `SimulationContextBuilder` |
| 30~35 (08-09 ~ 08-14) | **리그 시스템 전체.** AI 로스터를 자동 편성 → **SO 기반 수동 편성으로 재설계**(동일 인물 중복 출장 · 난이도 노브 부재 때문) · 에디터 도구 5종(카드 검색 드롭다운) · 씨앗 임포터 · 검증기 · 일정 생성(원형 라운드 로빈) · 순위표 · 리그 진행 · 포스트시즌 · 시즌 저장 · **밸런스 튜닝(편차 정규화)** |
| 36 (08-16) | 플레이어 배관 — 재화 12종 · 분해 · 플레이어 세이브 · 시작 플로우 · 리그 보상/해금 · 라인업 자동 편성 (신규 11 + 수정 16 파일) |
| 37 (08-16) | 경기 기록 데이터 레이어 — 박스스코어 + **9회초 종료 규칙 버그 수정** |
| 38 (08-16) | 전 모듈 통합 테스트 309건 + 버그 3건 수정 (공수 판별 · 인터럽트 크래시 · 자동 편성 기준) |
| 39 (08-17) | 씬 매니저 배선 8개 추가(14종) · 테스트 코드 프로젝트에서 제거 · 티어 테이블 수치 입력 · 티어별 밸런스 실측 |
| 40 (08-18) | 미해결 33건 일괄 처리 — 기획서 정정 · 리그 진행 단위 1경기 확정 · **도루 구현** · 강화 전용 카드(재화로 처리) · **골든글러브 제작** · 시작 시그니쳐 에디터화 · 리그 보상 확장 |
| 41 (08-25) | `GameSession` 구현(로드맵 9번 선행) · 시작 지급 150장 · **카드 조합 시스템** 신규 · 코드 검수 트랙 착수 |
| 42 (08-30) | 검수 #7~10. `SingletonBehaviour` 신설 · `CardInstance` 생성자 위임 · `CardDataManager` `TryAdd`. **`ParseCardGrade` 치명적 버그 발견·수정** |
| 43 (09-12) | 검수 #11~14. `InventoryManager` **List → Dictionary**(경로 18곳 O(n)→O(1)) · `CardFilter.Matches` 이관 · `GachaManager` 천장 카운터 버그 2건 + 풀 캐싱 |
| 44 (09-24) | 검수 #15 `PlayerDataManager` — `SingletonBehaviour` 전환 · `SetPlayerTeam`/`Restore` `bool`화 + 티어 범위 검증 · `PlayerSaveService` 호출부 동반 수정. **PROGRESS.md 2,812줄 → 축약 재구성**(세션별 나열 → 주제별. 완성 메서드 목록·중간 과정·튜닝 전 수치 제거, 살아있는 규칙·미결·수치만 보존. 원본은 git 히스토리) |
| 45 (09-25) | 검수 #16 `EnhanceManager` — `SingletonBehaviour` 전환 · 재료 `List<int>`→`int` 단일화 · **라인업 편성 카드 재료 사용 차단**(`CombineManager`·`DismantleManager`와 규칙 통일) · 실패 경로 로그 보강 · 동일 카드 판정 `IsIdenticalCard`로 통합 · `GetRequiredEnhanceCardType`의 `throw`를 `CurrencyType.None` 반환으로 교체 |
| 46 (09-25) | **검수 방식 전환 — Claude가 직접 리팩토링·커밋.** 주석 규칙 확정(public `<summary>` 2줄 / private `//` 1줄 / 메서드 내부 금지). 검수 #17~18 `TrainManager`·`BreakthroughManager` — `SingletonBehaviour` 전환 · **`ApplyTrain` 반환값 미수신**(재화만 소모되는 경로) 수정 · `TrainStatCount` `public const` 승격으로 매직넘버 `4` 제거 · 돌파 비용 필드 개명 + 중첩 switch 분리 · 대기표의 `LeagueManager` `SetPlayerTeam` 2건 처리 |
| 47 (09-25) | **전 파일 1회차 검수 완료** (45개 / 약 7,000줄). 🔴 수정: `GameSimulator` 자동 교체가 강판 슬롯을 기록하지 않던 문제 · `LineUpManager`가 `TryParse` 실패를 무시해 오타 카드를 LF/SP에 배치하던 문제 · `CurrencyManager.SpendAll`의 같은 재화 중복 차감(음수 가능) · 세이브 재화 복원 실패가 "이어하기 성공"으로 보고되던 문제. 구조: 시뮬 상수 `SimulationContext`/`GameState`로 통일 · 밀어내기 진루 로직 중복 제거 · `RunnerLookup` 신설 · 매니저 7종 `SingletonBehaviour` 전환 · 주석 규칙 일괄 적용(변환기 자동화) · **컴파일 검증 하니스 신설** |
| 47 (09-25) | **전 파일 정밀 검수 완료 + 검증 하니스 91건 구축.** 🔴 수정: `LocalFileStorage` 비원자적 저장(앱이 죽으면 세이브가 잘림) · `CombineManager` 재료 부분 소멸 · `CardCSVLoader`가 null을 Split + 파싱 오류에 행 번호 없음 · 타자/투수 cardId 교차 중복 미검출 · `GachaManager` 빈 카드 풀 미캐시(매 뽑기마다 325장 재순회) · 세이브 복원 검증 4종(티어 범위·진행도 정합성·null 항목·배열 길이). 실측 검증: 조합 승급·뽑기 확률·천장·CSV 325장·1000경기 시뮬 전부 통과. **`StatBaseline` 드리프트 발견(2-1)** |
| 48 (09-26) | **3회차 전수 검수 — 실측 기반.** 🔴 `PitcherChangeEvaluator` 공수 판별 반전 3회차 재발(이닝 경계 교체의 20%가 오판, 마무리 오투입 19.6%→0%) · 인터럽트 교체 3종(벤치 카드 중복 투입 · 같은 슬롯 재지정으로 체력 리셋 · 강판 투수 재투입) · `BaseRunningCalculator` 실책 진루가 밀어내기로 축소(기획서 8.3 위반) · `PlayerSaveService` 부분 적용 롤백. 🟠 `LocalFileStorage` 비원자적 교체(Delete→Move 창) · 도루자 아웃이 투수 이닝에서 누락(경기 27%) · `CombineManager` 씬 배치. 🟡 BOM 없는 `.cs` 5개 · `AssignHitter` 점유 슬롯 덮어쓰기 · `AiRosterManager` 딕셔너리 열거 순서 의존 · 병살/희생플라이 3아웃 가드. 신규: **포스트시즌 보상**(라운드별 절대값 인스펙터 · 중복 수령 차단 · 세이브 왕복) · `LeagueManager.SetInterruptHandler` 주입 경로. 검증: CSV 325장 · AI 로스터 SO 10팀 오류 0 · 일정 공정성 · 하니스 50건 전건 통과 |
| 51 (09-27, Desktop) | **로드맵 9 디자인 착수.** 사진: 원본 = 경기·미디어 사진, **인물 × 연도** 단위(작성자 확정) → `build_photos.py` 재작성 — YuNet 눈·입 + 2차 정밀 검출(해상도·15° 기울기와 무관하게 얼굴 크기 편차 1.1%) · BiRefNet-portrait 누끼(출력 영역만) · 관중 조각 제거 · 배경색 번짐 제거 · 이어하기 · `review.html` 검수 시트. 디자인: Claude 캔버스 시안 v0 7보드(경기 전 · 경기 중 · 일시정지 2 · 경기 후 · 컴포넌트 시트 · 카드 레이어) — 남색(노말 카드)+금색(골글 카드) 톤, 문자중계 강조 4단계, 등급 = OVR 타일 색 + 별 개수. **→ 작성자 피드백으로 v1**: 버튼 흰색·각진 모서리(노란 버튼 금지), 배경 무늬 제거, 금색은 홈런·득점·골글에만, AWAY/HOME 영문, 이닝 ▲(초)/▼(말), 아웃 점 2개, '중계', OVR = 배경 없이 카드 색 숫자(노말 3·4·5성은 색 통일, 별 개수로만 구분), 경기 전 라인업 원정 좌·홈 우 동시 표시, 이름 표기 `이름 '연도`, 결과 헤더 FINAL + WIN/LOSE/DRAW, 카드 앞면 = OVR 숫자·포지션·엠블럼·강화 육각형·사다리꼴 이름 띠만 / 뒷면 = 상세 스탯·강화·훈련·돌파(탭하면 뒤집힘), 강화 +1~+9 단계별 틴트 + +10 홀로. **→ v2**: 별은 등급 수만큼만(빈 별 없음) · 행의 시그/골글 태그 삭제(색으로만 구분) · MY TEAM 금색 · 이닝 숫자 92 · 연도·포지션·별·교체 미리보기 확대 · 카드 글자 전반 확대(OVR 270 · 이름 142 · 로고 180 · 강화 육각형 264) · 별은 카드 위 중앙 · 이름 명판을 종류별로(노말 청사진 HUD / 시그 붓터치 / 골글 금테+월계수 트로피) · 강화 테두리 3단(+1~3 흰 · +4~6 은 · +7~9 금), +9 블랙골드, +10 홀로 톤다운. **→ 카드 v3**: 강화 +1~+9를 한 모양(단색 + 단계 테두리 + 흰 글자)으로 통일하고 저채도로(+9 특수 처리 삭제), 강화 글자 88→100 · 이름 명판 삭제 → 테두리 없는 타원 그림자(종류별 색) · 포지션 92→108. **→ 작성자 승인, 디자인 v1 확정.** 명세 6장(색 토큰 · 서체 · 컴포넌트 · 화면 · 카드 좌표 · 강화 색) 신설, 1~3장의 어긋난 지침 정정, 3-1 애셋 목록 89→68종 개정(`out_dot` 2개 · `stamp_*` · `icon_pos_*` · `scoreboard_bg` · `bg_app` 등 삭제, `card_name_shadow` · `badge_enhance(_holo)` · `icon_inning` · `tag_outline` 등 추가). **→ PNG 애셋 69종 납품**: `Design/ui_assets/render_assets.py`(SVG → 헤드리스 Edge, 투명 배경) → `Assets/UI Assets/{Card 14, Match 35, Currency 12, Common 8}` · `manifest.json`(크기 · 9-슬라이스 테두리 · Image Type · 틴트) · `contact_sheet.png`. 강화 배지는 바탕 · 테두리 · 안쪽 선 3장으로 분리(한 장으로는 두 색 틴트 불가). 재화 아이콘 12종 · 로딩 스피너 8프레임은 이때 새로 디자인. 9-슬라이스는 늘림 시뮬레이션으로 검증 |
| 52 (10-09) | **로드맵 9 경기 UI 구현 완료.** 화면 7장(타이틀 · 팀 선택 · 리그 · 경기 전 · 경기 중 · 일시정지 · 경기 후) · 위젯 10종 · 코어 9종을 코드 조립 방식으로 신설(2-6). 애셋 69종을 `Resources/UI/`로 옮기고 `manifest.json` 규격을 `.meta`에 직접 기록(PPU · 9-슬라이스 20종). `TMP Essential Resources` 추출 + OS 폰트 런타임 TMP 자산. 씬에 `UI`(`GameUiBootstrap`) 배치 → ▶ 한 번으로 플레이 가능. 관전 지원을 위해 `LeagueRunner`를 `BeginPlayerGame`/`CommitPlayerGame`으로 분리. 🔴 교체 모드가 리그 시작 시점에 고정되던 버그 수정(판정을 `LiveGameController`로 이전). 검증 PASS 57 / FAIL 0 |
| 54 (10-09) | **연출 전면 투입.** 트윈 코어 신설(`UiTween` · `UiAnimator` · `UiEase` · `UiEffects`)과 UI 네이티브 파티클(`UiEffectLayer` · `UiParticleSettings` 8종 프리셋 · Image 조각 160개 풀). 화면 전환 페이드 · 중계 행 슬라이드업 · 홈런 색종이 · 득점 배지 팝 · 스코어 플래시 · 도루 주자 이동 · 예약 스피너 8프레임 · 뽑기 순차 공개 · 카드 스케일 플립 · 강화/훈련/돌파/조합/제작/우승 파티클 · 로비 스태거 · 토스트 등장퇴장 (2-8). 파티클 기본 스프라이트 3종을 생성해 `Resources/UI/Fx/`에 넣었고 같은 이름으로 덮어쓰면 외부 애셋으로 교체된다. 🔴 Unity ParticleSystem은 Overlay 캔버스 위로 안 그려져 UI 네이티브로 구현. 검증 PASS 101 / FAIL 0 |
| 53 (10-09) | **UI 전체 구현 — 앱 실행부터 플레이 전반까지.** 화면 19장(타이틀 · 팀선택 · 로비 · 리그 · 가을야구 · 경기 4 · 뽑기 · 인벤토리 · 라인업 · 강화 · 훈련 · 조합 · 분해 · 골글제작 · 카드상세 · 카드선택) · 위젯 16종 · 코어 12종(2-7). 공용화: `CardDisplayInfo`(카드 1장 표시 정보 집약) · `CardPickerScreen`(5개 화면 공용 선택 모달) · `CardActionScreen`(육성 화면 공통 틀) · `CardView`/`CardCellView` 2단 분리 + `PlayerPhotoProvider` 12장 LRU. 🔴 `GachaResult.InstanceId` 신설 — 뽑기 화면이 방금 뽑은 카드를 특정할 수 없던 구멍. `Design/handoff/디자인_요청서.md`로 Desktop↔CLI 분업 고정. 검증 PASS 87 / FAIL 0 |
| 55 (10-11) | **Unity MCP 연결 후 첫 실행 QA.** ▶ 실행으로 전체 흐름 완주 · 이어하기 복원 · 경기 중 연출까지 눈으로 확인하고 레이아웃 결함 7건 수정(2-0-B). 바탕화면에 있던 카드 베이스 3종(`BaseImage_SS/SG/GG`, 1398×1957)을 `Resources/UI/Card` 로 임포트 — 카드가 명세 6-6 좌표대로 렌더되는 것을 확인했다. 에디트 모드 미리보기 도구(`UiPreviewBuilder`) 신설. Unity 버전 표기를 6000.3.6f1 로 정정(초기 커밋부터 그 버전이었고 문서만 틀려 있었다). QA 파이프라인 규칙 7가지 기록 |
| 56 (10-11) | **UI 프리팹 전환.** 화면 19장·위젯 13종을 MonoBehaviour로 바꿔 `[SerializeField]` 참조가 프리팹에 직렬화되게 하고, `UiPrefabBaker` 로 `Resources/UI/Screens` 에 구웠다. 런타임은 Instantiate만 한다(프리팹이 없으면 코드 조립으로 폴백). `UiEventBinder` 로 Awake 재바인딩 · `UiRouter.Create<T>` · 구 `UiScreen` 삭제 · `UiFontAssetBuilder`(아틀라스·머티리얼 서브에셋 포함) · `UiTabStyle` 중복 4곳 통합. 🔴 변환기가 `PlayLogView.LogRow` 의 `Root` 대입을 같이 지워 중계 첫 줄 NRE로 관전 코루틴이 죽던 것 · 선택 탭 가독성 · 라인스코어 E 칸 잘림 · 미선택(-1) 조회 LogError 수정. 플레이 모드 완주 검증, 버튼 미연결·중복 0건. 하니스 PASS 101 / FAIL 0 (2-0-C) |
| 56-2 (10-11) | **씬 배치 + 팀 로고.** `UiSceneBuilder` 로 GameCanvas·EventSystem·화면 19장을 씬에 프리팹 인스턴스로 깔아 에디터에서 UI가 보이게 했다(2-0-D). 🔴 꺼진 화면은 Awake 가 안 돌아 버튼 141개 중 139개가 죽어 있던 것을 `OnEnable` + `_eventsBound` 가드로 수정. 실제 구단 로고 10종 반영 — `LogoPlate #5A6B86` 신설, `panel_small` 은 어두운 색이 그림에 박혀 틴트가 안 먹어 흰 채움 스프라이트로 교체, KT 로고 순수 검정 변환. TMP 동적 아틀라스가 자산을 2.4MB 로 불리던 것을 비우는 메뉴 추가. 버튼 미연결 0 · 중복 0, 전체 흐름 완주 |
| 57 (10-11~12) | **작성자 플레이테스트 착수 — 지시 반영 3차.** 🔴 프리팹에 저장되지 않는 것 두 종류를 잡았다: 꺼진 화면의 버튼 141개 중 139개가 죽어 있던 것(`OnEnable` 가드), 위젯 콜백을 `Build()` 에서 걸어 인벤토리·선택창 카드 클릭과 필터가 전부 먹통이던 것(`BindEvents` 이동). 라인업을 야구장 배치로(야수 9 + DH·벤치 6, 투수 SP5/RP5/CP1) · 그리드 카드를 실제 카드 그림으로 교체 · 4열 · 뽑기 10연 2행 5열 · 육성 화면 선택 모달을 인라인 카드 목록으로 · 로비 3열 · 팀선택 엠블럼 · 노말 카드 밝힘 · 5성 광택 완화 · `✕` 글리프 깨짐 수정 (2-0-E) |
| 58 (10-14) | **플레이테스트 4~6차.** 🔴 위젯 콜백을 `Build()` 에서 걸어 인벤토리·선택창 카드 클릭과 필터가 전부 먹통이던 것 수정(`BindEvents` 이동). 라인업 야구장 배치(C·DH 나란히 · 벤치 아래 줄 · 투수 3행) · 그리드를 실제 카드 그림으로 · 4열 · 뽑기 10연 2행 5열 · 육성 화면 선택 모달을 인라인 목록으로 · 조합을 직각 배선 + 물음표 결과 카드 + 흐르는 광으로 · 훈련/돌파 탭 분리 · 분해 30장 일괄 + 반환 재화 아이콘 · 타순 중복 허용(완성 판정에서 차단) · 카드 2초 롱프레스로 상세 + 기기 뒤로가기 · 배경을 짙은 회색으로 · 테스트 재화 일괄 지급. 하니스 PASS 104 / FAIL 0 (2-0-F) |
| 59 (10-15, Desktop) | **선수 사진 자동 수집 도구.** `PhotoPipeline/fetch_photos.py` — 네이버·카카오 이미지 검색 API → 그해 기사 사진만(2000년 이전은 `현역 시절` 검색 · 날짜 무시) → 후보 10장 YuNet 얼굴 검사(크기 · 흔들림 · 머리 잘림 · 다른 얼굴 · 하단/좌우 잘림) → 선수별 모든 연도 얼굴을 SFace로 대조해 다른 사람 제거 → 1등을 `input/{photo 키}.jpg`. 로컬 검수 화면(클릭 교체 · 없음 처리) · 이어하기 · 검색 캐시 · 직접 넣은 사진 보호 · 출처 `report.csv`. CSV `photo` 열 자동 채움(941명, 로마자 규칙 명세 3-2). 가짜 API로 전 흐름 검증, 실제 API는 키 발급 후 (2-0-G) |
| 60 (10-17~18) | **선수 사진 방식 변경.** 자동 수집 보류 · 인물당 1장 · 한글 파일명 `이름_팀`(골든글러브는 `_골글` 별도) · `CardMasterData.BuildPhotoKey`(photo 열이 비면 `이름_팀`) · 수집 목록 590장 자동 생성 · jpg 통일(avif 미지원) · 카드 사진이 베이스에 가려 안 보이던 레이어 순서 수정 · 무릎 기준 프레이밍 |
| 61 (11-03, Desktop) | **CLI → 데스크톱 앱 이관.** `PRODUCT.md`(impeccable init) 신설. **인게임 사진 문제 해결** — 원인 ① Unity 자동 슬라이스(Multiple) ② 보이는 몸 길이로 크기 맞춤 ③ 원본 저해상도. `PlayerPhotoImporter`(Single·Full Rect·밉맵·ASTC 6×6) · 프레이밍 B안(머리~허벅지, 얼굴 15.5% · 눈 21%) 작성자 확정 · `fit_to_frame` 폐기 · 썸네일 320×400 + `CardView.SetDisplayWidth`로 원본/썸네일 선택 · `PlayerPhotoProvider` 가 화면에 떠 있는 사진을 내리던 문제와 텍스처 미해제 수정 · `--install` · 검수 시트 카드 미리보기 · 수집 규칙(긴 변 1200px) (2-0-G) |
| 61 이어서 (11-03, `feature/ui-card`) | **카드 디자인 개편.** 컴프야 v26 레퍼런스 · HTML 시안 승인 → Unity 적용. 노멀 배경 등급별 3종 · 하단 물감 띠 · 골글 월계수 · 금속 육각 강화 메달 · 등급색 별 · 로고 오른쪽 위 · 이름 `곽빈'26` · 이사만루(로컬 전용) · 카드 셰이더 4종(사진 빛 · 그림자 · 광택 · 홀로) · 사진 칸 카드 폭 꽉 채움 · 사진 가로 정렬 몸통 쪽 보정 · 시그·골글 테두리 광이 카드 안에 그려지던 문제 수정 (2-0-H) |
| 62 (11-04) | **브랜치 정리 · 라인업 완성.** 이사만루 커밋(출처 표기는 README 때) · `feature/ui-card` → `feature/game-ui` 병합 · "선택한 UI 프리팹만 굽기" 메뉴 · 메뉴 브랜치 8개 생성. 라인업 야수 좌우대칭 · 세로 가운데 · 간격 · 야구장 선 배경 · 투수 간격 · 야구공 배경 · 카드 OVR 세 자리 가로 압축 · 팀 로고 확대 (2-0-I) |
| 63 (11-05~06, `feature/ui-gacha`) | **뽑기 화면 완성 · 카드 길게 누르기 · 자물쇠.** 구장 조명 배경 · 뽑기권 티켓 버튼 · 뒷면 나눠 주기 · 밀어서/눌러 뒤집기 · 건너뛰기 · 들린 틈에서 새는 가산 합성 빛과 빛 알갱이 · 기록 보기(100개) · 원형 게이지 상세 보기 · 왼쪽 아래 자물쇠 토글 · 골글 기본 잠금 · 사진 주인공 얼굴 고르기 수정 · 뒤집기를 왼쪽→오른쪽 경첩으로 · 카드 높이 전체 빛 · UIParticle · 버튼 눌림 반응 (2-0-J) |
| 64 (11-07, `feature/ui-inventory`) | **인벤토리 화면 완성 · 화면 상태 초기화 원칙.** 깔때기 필터 창(체크박스 조합, 묶음 안 합집합 · 묶음끼리 교집합) · 스크롤바 · 버튼 모양 통일(왼쪽 위 · 오른쪽 아래 직각) · 눌림 반응 밀림 버그 · 상세 보기 닫으면 썸네일 사라지던 문제 · 화면을 떠나면 필터 · 창 · 스크롤 · 탭 초기화 + 뒤로가기는 열린 창부터 · 스크롤 칸 흰 선 (2-0-K) |
| 64-2 (11-08, `feature/ui-enhance`) | **강화 화면 완성 · 카드 조작 화면 배치 원칙.** 위 절반 강화 칸 + 아래 절반 목록 고정 · 같은 카드 + 강화 전용 카드 묶음을 한 번에 넣는 일괄 강화(`EnhanceManager.Enhance`) · +3 → +5 메달 미리보기 · 한 단계씩 오르는 강화 연출 · 흰 선 체크 선택 표시 · 모든 카드 목록 위아래 흰 실선 (2-0-L) |
| 64-3 (11-08, `feature/ui-train`) | **훈련 화면 완성 · 카드 조작 공통 틀 `CardWorkScreen`.** 강화 · 훈련이 같은 위 · 아래 배치와 뒤로가기를 공유 · 훈련/돌파 탭 없이 상한에서 금색 돌파 버튼 · 스탯 2×2 + 금색 +N · 비용 칩 · 빈 자리 실선 버튼 모서리 · 카드 OVR · 포지션 36 내림 (2-0-M) |
| 64-4 (11-08, `feature/ui-combine`) | **조합 화면 완성.** 재료 3칸 → 배선 → 결과(?) · 누르는 순서대로 재료 · 다른 종류 흐리게 · 노말 결과 등급 확률 막대 · 관 안을 흐르는 빛 물줄기 · 재료 3장 동시 소멸 · 공통 틀을 `CardWorkScreen` / `TargetWorkScreen` 둘로 (2-0-N) |
| 64-5 (11-08, `feature/ui-dismantle`) | **분해 화면 완성 · 보상 팝업.** 담은 카드 줄 + 재화 미리보기 · 최대 30장 · 동시 소멸 · 가운데 흰 결과 창(재화 가로 한 줄 · 아무 곳이나 눌러 닫기) · 화면을 찍어 줄이는 방식의 뒤 블러 (2-0-O) |
| 64-6 (11-08, `feature/ui-goldenglove`) | **골든글러브 제작 화면 완성 · 메뉴 8개 마무리.** 금색 카드 칸 + 알약 탭(랜덤 / 팀 지정) · 팀 로고 타일 · 비용 칩 · 빛이 차오르는 제작 연출 · `CardActionScreen` 삭제 (2-0-P) |
| 64-7 (11-08, `feature/card-design`) | **카드 모양 확정 · 시그니쳐 데이터 · 사진 2차.** PR #20 머지 · 브랜치 정리 · 카드 오른쪽 위 · 왼쪽 아래 사선(`card_shape.py`, 셰이더 `CardShapeAlpha`) · 시그니쳐 122장 · 새 사진 71장 · 수집 목록 자동 생성 (2-0-Q) |
