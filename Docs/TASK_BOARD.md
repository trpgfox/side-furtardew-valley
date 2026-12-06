# TASK BOARD

> 상태: `TODO` · `DOING` · `REVIEW` · `DONE` · `BLOCKED`
> 담당: **CC** = Claude Code (시스템/코어 로직) · **AG** = Antigravity (씬/UI/파이프라인)
> 작업을 집을 때 상태를 `DOING (담당)`으로 바꾸고 커밋. 코어 API를 바꿨다면 `ARCHITECTURE.md`도 같은 커밋에서 갱신.
> 최종 갱신: 2026-12-06

---

## Milestone 0 — 프로젝트 기반 ✅

| ID | 작업 | 담당 | 상태 | 비고 |
| --- | --- | --- | --- | --- |
| C-00 | Unity 6.3 LTS 2D URP 프로젝트 스캐폴딩, 폴더 구조, 패키지 매니페스트 | CC | DONE | 6000.3.0f1, URP 17.3 |
| C-01 | asmdef 계층 (Core → Survival → Items → Farming/Factions → Stealth → UI) | CC | DONE | ARCHITECTURE §2 |
| C-02 | Core: `GameTime`, `ScheduleClock`, `TimeScheduleManager`, `DayPhaseSO`, `DailyScheduleSO`, `IDayCycleListener` | CC | DONE | |
| C-03 | Core: `EventChannelSO<T>` + 기본 채널, `ComponentPool<T>`, `IRandomSource`/`XorShiftRandom`/`Dice`, `SaveSystem`, `GameManager` | CC | DONE | |
| C-04 | Survival: `PlayerStats`(HP/정신력/의심도/상태이상/영양/동면/영창), `SpeciesDataSO`, 2d6 `SkillCheck` + `SkillCheckService` | CC | DONE | |
| C-05 | Items: `ItemDataSO`, `Inventory`, `InventoryHolder`, `RecipeDataSO`, `Crafting`, `Consumables` | CC | DONE | |
| C-06 | Farming: `CropDataSO`, `FarmGrid`, `QuotaLedger`, `FarmingRules`(할당량/빼돌리기), `TileGridManager` | CC | DONE | |
| C-07 | Factions: `FactionDataSO`, `FactionStandings`(감쇠/라이벌/특권), `FactionManager`, NPC 데이터 | CC | DONE | |
| C-09 | Stealth: `InspectionResolver`(냄새/은폐/압수/영창), `InspectionScheduler`(주간/집중/랜덤 + 사전 유출), `InspectionSystem` | CC | DONE | |
| C-10 | Editor: `SampleDataGenerator` (MVP 콘텐츠 108개 에셋 + `GameSystems.prefab`), `DataAuthoring` | CC | DONE | 메뉴 `Furtardew ▸ Generate MVP Sample Data` |
| C-11 | EditMode 테스트 65개 (전 시스템 순수 로직) | CC | DONE | 65/65 통과 |
| C-12 | `Docs/ARCHITECTURE.md`, `TASK_BOARD.md`, `GDD_SUMMARY.md` | CC | DONE | |

## Milestone 1 — 플레이 가능한 하루 (Vertical Slice)

목표: 기상 → 부업밭 노역(빼돌리기) → 보직 제작 → 공물 → 생활총화 검열 → 소등 → 수면까지 한 바퀴를 실제로 플레이.

### Antigravity (씬 / UI / 파이프라인)

| ID | 작업 | 담당 | 상태 | 의존 / 비고 |
| --- | --- | --- | --- | --- |
| A-01 | `Barracks_Main` 화이트박스: 내무반, 부업밭(공식), 비밀 밭, 취사장, 공방, 연병장. Placeholder 타일셋 + Sprite Atlas | AG | TODO | |
| A-02 | `GameSystems.prefab` 배치, `TileGridManager`에 arable/hidden/soil/crop 타일맵 + 흙 타일 연결, 작물 단계 타일 지정 | AG | TODO | A-01 · ARCHITECTURE §10 |
| A-03 | 플레이어 프리팹: 탑다운 이동(Input System, `FixedUpdate` + Rigidbody2D), 상호작용 키, 바라보는 셀 하이라이트 | AG | TODO | C-08과 인터페이스 합의 |
| A-04 | HUD: 시계(`UiText.Clock`) + 현재 일과 + 다음 일과, HP/정신력/의심도 바, 상태 아이콘, 할당량 진척 | AG | TODO | `EVT_TimeChanged`, `EVT_PhaseChanged`, `EVT_StatChanged`, `EVT_StatusChanged`, `TileGridManager.QuotaChanged` |
| A-05 | 일과표 패널 (`DailyScheduleSO` 표시, 현재 페이즈 강조, 허용 행동 아이콘) | AG | TODO | |
| A-06 | 관물대/주머니/은닉처 인벤토리 UI (드래그로 이동, 금제품·냄새 표시, 은폐 잔량 = `InspectionResolver.Evaluate`) | AG | TODO | |
| A-07 | 주사위 판정 팝업: 2d6 굴림 연출 → 보정치 목록 → 성공/실패, 대성공/대실패 특수 연출. 표시 중 시간 정지 | AG | TODO | `EVT_SkillCheckResolved`, `UiText.SkillCheckBreakdown`, `SkillCheckService.PreviewChance` |
| A-08 | 세력 창: 3파벌 친밀도 게이지, 티어/특권, 공물 미리보기(`PreviewTribute`) | AG | TODO | `EVT_FactionAffinityChanged`, `EVT_PerkUnlocked` |
| A-09 | 제작 UI (작업대별 레시피 목록, 재료 보유, 불법 레시피 판정 확률) | AG | TODO | `Crafting.Validate/Craft` |
| A-10 | 관물대 검열 컷신 + 하루 결산 카드 | AG | TODO | `EVT_InspectionResolved`, `EVT_DayEnded` |
| A-11 | 2D 주야간: Global Light 2D를 `DayPhaseSO.AmbientLight`로 보간, 소등 후 플레이어 주변 라이트 | AG | TODO | `EVT_PhaseChanged` |
| A-12 | 텍스트 팝업/드롭 아이템 풀링 (`ComponentPool<T>`) | AG | TODO | |

### Claude Code (시스템)

| ID | 작업 | 담당 | 상태 | 비고 |
| --- | --- | --- | --- | --- |
| C-08 | `Furtardew.Gameplay` 어셈블리: `PlayerInteractor`(셀 대상 till/plant/water/harvest/skim, 작업대 제작, NPC 공물, 수면) + 소지품 보너스 연결(`CarriedItemModifierSource`) | CC | TODO | A-03과 공동. 입력은 AG, 행동 라우팅은 CC |
| C-13 | 영창(Brig) 플로우: `SanityDepleted`/`SuspicionMaxed`/검열 적발 → `GameState.Brig`, 수감 일수 동안 하루 자동 진행, `RecordErasure` 특권으로 형량 감경 | CC | TODO | |
| C-14 | 감시 시스템: 경비 NPC 시야 콘(Physics2D, Layer 기반) + 행동 허용 여부(`ActivityFlags`) 위반 감지 → 의심도/즉시 판정 | CC | TODO | `night_sneak` 판정 사용 |
| C-15 | 생활총화 미니 이벤트: 데이터 기반 선택지(`SelfCriticismEventSO`), 동료 감싸기/고발/뇌물, `self_criticism` 판정 | CC | TODO | |
| C-16 | 은폐제 소모/열화 (젖은 털뭉치 일일 감소, 허브 주머니 유효 기간) + 봄 위생 검열(털갈이 부산물) | CC | TODO | |
| C-17 | 장마당/암시장 거래 (`BlackMarketAccess` 특권, `ItemDataSO.BlackMarketValue`, 초코파이 화폐) | CC | TODO | |
| C-18 | NPC 컨트롤러: `NpcScheduleSO` + `NpcAvailability` → 웨이포인트 이동(`LocationId` 레지스트리) | CC | TODO | AG가 웨이포인트 배치 |
| C-19 | PlayMode 스모크 테스트: `GameSystems.prefab` 인스턴스화 → 하루 전체 시뮬레이션 → 세이브/로드 일치 | CC | TODO | |

## Milestone 2 — 탈출 루트 & 콘텐츠 (예정)

| ID | 작업 | 담당 | 상태 |
| --- | --- | --- | --- |
| C-20 | 탈출 진행도 시스템 (`EscapeRouteSO`: 파벌별 단계, 필요 특권/아이템/판정) + 3개 엔딩 | CC | TODO |
| C-21 | 계절 이벤트: 겨울 동면 NPC 각성 퀘스트, 보름달 하울링, 봄 털갈이 | CC | TODO |
| A-20 | 메인 메뉴 / Boot 씬 / 세이브 슬롯 UI | AG | TODO |
| A-21 | 종족 스프라이트 & 애니메이션 파이프라인 (Aseprite 임포트) | AG | TODO |

---

## 결정 기록 (Decision Log)

| 날짜 | 결정 | 이유 |
| --- | --- | --- |
| 2026-12-06 | 게임 하루 = 06:00 기상 기준 분 오프셋, 04:00 강제 기절 | 자정을 넘는 야간 잠입이 같은 날의 연속이어야 일과 상태 머신이 단순해짐 |
| 2026-12-06 | 하루 경계 처리는 `IDayCycleListener` 순서 실행, UI 알림은 EventChannel | 이벤트 구독 순서 비보장 → 작물 성장/검열 굴림 순서 버그 방지 |
| 2026-12-06 | 싱글턴 대신 `GameManager` 컴포지션 루트 + 직렬화 참조 | 테스트 용이성, 씬 간 숨은 의존 제거 |
| 2026-12-06 | 검열 판정에는 페이즈 감시 보정 미적용 | 검열은 항상 Lockdown 페이즈 → +5가 붙으면 통과율 ~17%로 은폐 플레이가 무의미해짐 |
| 2026-12-06 | `Scripts/Items/` 레이어 추가 (브리프 폴더 구조 외) | 아이템/인벤토리는 Farming·Factions·Stealth가 모두 공유 |
| 2026-12-06 | `Docs/`는 저장소 루트 (Assets 밖) | Unity가 .meta를 만들지 않고, 에디터 밖 도구에서 바로 읽힘 |
