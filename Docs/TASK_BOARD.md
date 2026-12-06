# TASK BOARD

> 상태: `TODO` · `DOING` · `REVIEW` · `DONE` · `BLOCKED`
> 담당: **CC** = Claude Code (시스템/코어 로직) · **AG** = Antigravity (씬/UI/파이프라인)
> 작업을 집을 때 상태를 `DOING (담당)`으로 바꾸고 커밋. 코어 API를 바꿨다면 `ARCHITECTURE.md`도 같은 커밋에서 갱신.
> Jira: [KAN](https://officialdeergames.atlassian.net/jira/software/projects/KAN) — 마일스톤 = 에픽, 작업 = `[ID] 제목` 작업 이슈, 라벨 `furtardew` + `claude-code`/`antigravity`. `—`는 Jira 미등록 (완료 또는 다른 작업에 흡수).
> 이 보드가 단일 진실 공급원이다. 새 작업을 추가하면 Jira 이슈도 만들고 키를 적는다.
> 최종 갱신: 2026-12-07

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

## Milestone 1 — 플레이 가능한 하루 (Vertical Slice) · 에픽 KAN-4

목표: 기상 → 부업밭 노역(빼돌리기) → 보직 제작 → 공물 → 생활총화 검열 → 소등 → 수면까지 한 바퀴를 실제로 플레이.

### Antigravity (씬 / UI / 파이프라인)

| ID | Jira | 작업 | 담당 | 상태 | 의존 / 비고 |
| --- | --- | --- | --- | --- | --- |
| A-01 | KAN-7 | `Barracks_Main` 화이트박스: 내무반, 부업밭(공식), 비밀 밭, 취사장, 공방, 연병장. Placeholder 타일셋 + Sprite Atlas | AG | TODO | |
| A-02 | KAN-8 | `GameSystems.prefab` 배치, `TileGridManager`에 arable/hidden/soil/crop 타일맵 + 흙 타일 연결, 작물 단계 타일 지정 | AG | TODO | A-01 · ARCHITECTURE §10 |
| A-03 | KAN-9 | 플레이어 프리팹: 탑다운 이동(Input System, `FixedUpdate` + Rigidbody2D), 상호작용 키, 바라보는 셀 하이라이트 | AG | TODO | C-08과 인터페이스 합의 |
| A-04 | KAN-10 | HUD: 시계(`UiText.Clock`) + 현재 일과 + 다음 일과, HP/정신력/의심도 바, 상태 아이콘, 할당량 진척 | AG | TODO | `EVT_TimeChanged`, `EVT_PhaseChanged`, `EVT_StatChanged`, `EVT_StatusChanged`, `TileGridManager.QuotaChanged` |
| A-05 | KAN-11 | 일과표 패널 (`DailyScheduleSO` 표시, 현재 페이즈 강조, 허용 행동 아이콘) | AG | TODO | |
| A-06 | KAN-12 | 관물대/주머니/은닉처 인벤토리 UI (드래그로 이동, 금제품·냄새 표시, 은폐 잔량 = `InspectionResolver.Evaluate`) | AG | TODO | |
| A-07 | KAN-13 | 주사위 판정 팝업: 2d6 굴림 연출 → 보정치 목록 → 성공/실패, 대성공/대실패 특수 연출. 표시 중 시간 정지 | AG | TODO | `EVT_SkillCheckResolved`, `UiText.SkillCheckBreakdown`, `SkillCheckService.PreviewChance` |
| A-08 | KAN-14 | 세력 창: 3파벌 친밀도 게이지, 티어/특권, 공물 미리보기(`PreviewTribute`) | AG | TODO | `EVT_FactionAffinityChanged`, `EVT_PerkUnlocked` |
| A-09 | KAN-15 | 제작 UI (작업대별 레시피 목록, 재료 보유, 불법 레시피 판정 확률) | AG | TODO | `Crafting.Validate/Craft` |
| A-10 | KAN-16 | 관물대 검열 컷신 + 하루 결산 카드 | AG | TODO | `EVT_InspectionResolved`, `EVT_DayEnded` |
| A-11 | KAN-17 | 2D 주야간: Global Light 2D를 `DayPhaseSO.AmbientLight`로 보간, 소등 후 플레이어 주변 라이트 | AG | TODO | `EVT_PhaseChanged` |
| A-12 | KAN-18 | 텍스트 팝업/드롭 아이템 풀링 (`ComponentPool<T>`) | AG | TODO | |

### Claude Code (시스템)

| ID | Jira | 작업 | 담당 | 상태 | 비고 |
| --- | --- | --- | --- | --- | --- |
| C-08 | KAN-19 | `Furtardew.Gameplay` 어셈블리: `PlayerInteractor`(셀 대상 till/plant/water/harvest/skim, 작업대 제작, NPC 공물, 수면) + 소지품 보너스 연결(`CarriedItemModifierSource`) | CC | TODO | A-03과 공동. 입력은 AG, 행동 라우팅은 CC |
| C-13 | KAN-20 | 영창(Brig) 플로우: `SanityDepleted`/`SuspicionMaxed`/검열 적발 → `GameState.Brig`, 수감 일수 동안 하루 자동 진행, `RecordErasure` 특권으로 형량 감경 | CC | TODO | |
| C-14 | KAN-21 | 감시 시스템: 경비 NPC 시야 콘(Physics2D, Layer 기반) + 행동 허용 여부(`ActivityFlags`) 위반 감지 → 의심도/즉시 판정 | CC | TODO | `night_sneak` 판정 사용 |
| C-15 | KAN-22 | 생활총화 미니 이벤트: 데이터 기반 선택지(`SelfCriticismEventSO`), 동료 감싸기/고발/뇌물, `self_criticism` 판정 | CC | TODO | |
| C-16 | KAN-23 | 은폐제 소모/열화 (젖은 털뭉치 일일 감소, 허브 주머니 유효 기간) + 봄 위생 검열(털갈이 부산물) | CC | TODO | |
| C-17 | — | 장마당/암시장 거래 (`BlackMarketAccess` 특권, `ItemDataSO.BlackMarketValue`, 초코파이 화폐) | CC | TODO | |
| C-18 | KAN-24 | NPC 컨트롤러: `NpcScheduleSO` + `NpcAvailability` → 웨이포인트 이동(`LocationId` 레지스트리) | CC | TODO | AG가 웨이포인트 배치 |
| C-19 | KAN-25 | PlayMode 스모크 테스트: `GameSystems.prefab` 인스턴스화 → 하루 전체 시뮬레이션 → 세이브/로드 일치 | CC | TODO | |

## Milestone 1.5 — 육식/초식 갈등 레이어 (GDD v2.0 §2~§5) · 에픽 KAN-5

| ID | Jira | 작업 | 담당 | 상태 | 비고 |
| --- | --- | --- | --- | --- | --- |
| C-22 | KAN-26 | **식성 냄새**: `DietClass`(종족), `ItemDataSO.DietScent`, `PlayerStats` 체취 게이지(일일 30% 기본값 회귀), 파벌 공물 체취 배율, 아침 점호 체취 점검 판정 + 신규 종족 4종(날다람쥐·두더지·고슴도치·산토끼) 데이터 | CC | TODO | 세이브 키 `survival.player`에 필드 추가 → `SaveSystem` v2 마이그레이션 |
| C-23 | KAN-27 | **분대 & 연대책임**: `SquadmateDataSO`(식성, 갈망/공포 게이지, 고유 기술), 본능 사고 → 분대 전원 처벌, 생활총화 고발/감싸기/무마 (C-15 확장) | CC | TODO | C-15 선행 |
| C-24 | KAN-28 | 식성별 본능 폭주 분기 (육식 포식 충동 / 초식 공황 도주 / 잡식 체취 추종) | CC | TODO | C-13과 함께 |
| C-25 | KAN-29 | **육식 단속 강도** 월드 상태(1~5): 동적 금제품 판정(`MeatGrade`), 검열·체취 점검 빈도, 암시장 가격, 확성기 공지 | CC | TODO | `InspectionScheduler`/`InspectionResolver`가 단속 강도를 읽도록 확장 |
| C-26 | KAN-30 | 숨은 루트 「식성 없는 식탁」 조건 + 특별 공급 장부 미스터리 아이템/이벤트 체인 | CC | TODO | C-20과 함께 |
| A-13 | KAN-36 | HUD 체취 게이지 (풀 ↔ 피 그라데이션) + 아침 점검 연출 | AG | TODO | C-22 이후 |
| A-14 | KAN-37 | 분대 침상 UI: 동료별 갈망/공포 아이콘, 밤에 초식 동료가 깨는 연출 | AG | TODO | C-23 이후 |
| A-15 | KAN-38 | 단속 강도 표시 + "귀뚜라미는 고기인가" 확성기 공지 연출 | AG | TODO | C-25 이후 |
| D-01 | — | 주인공 서사 확정: 누명 쓴 소시민 + 생성 시 식성 선택 (위장 요원은 분대 프락치로) | 기획 | DONE | GDD §7 |
| C-27 | KAN-31 | `PlayerProfile` (이름·식성·종족·죄목) + 주인공 종족 6종 데이터 + 식성별 시작값(의심도·친밀도·체취) | CC | TODO | 세이브 키 `core.profile` |
| C-28 | KAN-32 | 대사 시스템: 키 + 식성 변형 + 대체 규칙, `AddressTermTable` 호칭 토큰, 아이템 설명 식성 변형 | CC | TODO | 자체 테이블 vs Unity Localization Smart Strings 결정 포함 |
| C-29 | KAN-33 | 거래: `MerchantDataSO`, `TradePricing`(식성×식성, 특권, 위압/동정 흥정 판정), 갈취 이벤트 | CC | TODO | C-17 흡수 |
| C-30 | KAN-34 | 씨앗 수급: 출처별 발아율, 식성별 국가 배급, 야생 채집("풀눈"), 맛보기 | CC | TODO | `FarmGrid.Plant`에 발아 판정 추가 |
| C-31 | KAN-35 | ★ **식성 지각**: `ItemDataSO` 식성별 설명문 + `GetDescription(DietClass)` + 누락 검증, 생성기에 30개 아이템 문장 작성 (GDD §3.7 예시 기반) | CC | TODO | 핵심 아이디어. `DietClass`(C-22) 선행 |
| A-16 | KAN-39 | 캐릭터 생성 「입소자 신상조사서」 UI (서류·도장 연출) | AG | TODO | C-27 이후 |
| A-17 | KAN-40 | 대화창 UI (화자 초상, 토큰 치환 결과 표시, 공포·위협 어조 연출) | AG | TODO | C-28 이후 |

## Milestone 2 — 탈출 루트 & 콘텐츠 (예정) · 에픽 KAN-6

| ID | Jira | 작업 | 담당 | 상태 |
| --- | --- | --- | --- | --- |
| C-20 | KAN-41 | 탈출 진행도 시스템 (`EscapeRouteSO`: 파벌별 단계, 필요 특권/아이템/판정) + 3개 엔딩 | CC | TODO |
| C-21 | KAN-42 | 계절 이벤트: 겨울 동면 NPC 각성 퀘스트, 보름달 하울링, 봄 털갈이 | CC | TODO |
| A-20 | KAN-43 | 메인 메뉴 / Boot 씬 / 세이브 슬롯 UI | AG | TODO |
| A-21 | KAN-44 | 종족 스프라이트 & 애니메이션 파이프라인 (Aseprite 임포트) | AG | TODO |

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
| 2026-12-06 | GDD v2.0: 육식/초식 식성 계급을 테마 중심 갈등 엔진으로 채택 | 파벌 정치에 감정 축(공포 vs 갈망)과 매일의 도덕적 딜레마(연대책임·고발)를 더하기 위함 |
| 2026-12-06 | 파벌은 식성 진영이 아니라 **식성에 대한 입장**으로 정의 (각 파벌 내부에 식성 단층) | 파벌 = 식성이면 구도가 단순해짐. 내부 단층이 배신·포섭 퀘스트의 재료가 됨 |
| 2026-12-06 | ~~주인공 기본 종족은 잡식 너구리 유지~~ → 대체됨 (아래) | |
| 2026-12-06 | 주인공은 생성 시 육식/초식 2지선다. 잡식(너구리)은 2회차 해금 | 선택이 대사·경제·엔딩 의미를 모두 바꿔 재플레이 가치가 생김. 체취 위장은 '본성을 거스르는 대가'로 유지 |
| 2026-12-06 | 육식 = 강하지만 의심받음 (암시장·위압), 초식 = 신뢰받지만 약함 (씨앗·공식 루트) | 같은 게임을 다른 난이도와 플레이 성향으로 즐기게 함. 초식이 농사 중심의 입문 루트 |
| 2026-12-06 | 주인공 후보에서 늑대·토끼 제외 | 레퍼런스(비스타즈) 대표 조합을 연상시키지 않기 위함 |
| 2026-12-06 | ★ **식성 지각**(식성별 아이템 설명문)을 핵심 아이디어로 채택 | 텍스트 비용만으로 식성 선택을 게임 내내 체감시킴. 수치는 공통, 감각만 분리해 공정성 유지 |
| 2026-12-06 | 대사는 3층 구조 (토큰 ~70% / 변형 ~25% / 전용 ~5%) | 전체 대사를 두 벌 쓰는 비용 없이 모든 대사에서 차이를 체감하게 함 |
| 2026-12-06 | 수인 포식은 묘사하지 않음. 고기 = 지성 없는 가축·물고기·곤충 | 톤은 느와르 블랙코미디. 갈등은 공포와 위선으로 만들고 고어로 만들지 않음 |
| 2026-12-07 | Jira KAN에 M1~M2 작업 등록 (에픽 3 + 작업 38). Milestone 0·D-01은 완료라 제외, C-17은 C-29로 흡수되어 제외 | 진행 추적은 Jira, 작업 정의·의존 관계는 이 보드. 보드의 Jira 열로 양방향 연결 |
