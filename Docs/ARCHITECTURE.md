# ARCHITECTURE — Furtardew Valley: Break the People's Barracks

> **Single Source of Truth.** 코어 데이터 구조(`ScriptableObject`, `EventChannel`, 공개 API)를 바꾸는 에이전트는 같은 커밋에서 이 문서를 갱신한다.
> Owner: Claude Code (Lead Systems Architect) · 최종 갱신: 2026-12-06

---

## 1. 엔진 / 프로젝트

| 항목 | 값 |
| --- | --- |
| Unity | **6000.3.0f1 (Unity 6.3 LTS)** — `ProjectSettings/ProjectVersion.txt` |
| 렌더링 | URP 17.3 + 2D Renderer (`Assets/Settings/Renderer2D.asset`) |
| 주요 패키지 | 2D Tilemap / Tilemap Extras / Animation / Aseprite / PSD Importer / Pixel Perfect, Input System 1.16, Test Framework 1.6 |
| 메인 씬 | `Assets/_Project/Scenes/Barracks_Main.unity` (Build Settings 0번) |
| 시스템 프리팹 | `Assets/_Project/Prefabs/Systems/GameSystems.prefab` (모든 코어 시스템이 서로 연결된 상태) |

## 2. 어셈블리 의존 그래프

순환 참조는 asmdef 레벨에서 컴파일 에러가 나므로 **아래 방향만 허용**된다.

```text
Furtardew.Core            (의존 없음)  시간/일과, 이벤트 채널, RNG/주사위, 풀링, 세이브, GameManager
   ▲
Furtardew.Survival        → Core       스탯, 종족, 2d6 스킬 체크
   ▲
Furtardew.Items           → Core, Survival          아이템, 인벤토리, 가공(크래프팅), 소비
   ▲
Furtardew.Farming         → Core, Survival, Items   작물, 밭 그리드, 할당량/빼돌리기
Furtardew.Factions        → Core, Survival, Items   3대 파벌 친밀도, 특권, NPC 데이터
   ▲
Furtardew.Stealth         → Core, Survival, Items, Factions   관물대 검열, 냄새 은폐
   ▲
Furtardew.UI              → 모든 런타임 어셈블리   (Antigravity 소유)
Furtardew.Editor          → 모든 런타임 (Editor 전용)   데이터 생성기, 저작 헬퍼
Furtardew.Tests.EditMode  → 모든 런타임 + Editor (Editor 전용)
```

- 폴더 = 어셈블리 = 네임스페이스. (`Scripts/Items/` 는 브리프 폴더 구조에 추가된 레이어: 모든 게임플레이 시스템이 공유하므로 Core 위, Farming/Factions 아래에 둔다.)
- 플레이어 이동/상호작용(Input System 사용)은 아직 어셈블리가 없다. 추가 시 `Furtardew.Gameplay` (→ 모든 런타임)로 만들고 이 표를 갱신할 것.

## 3. 설계 원칙 (코드 리뷰 체크리스트)

1. **Pure logic + Scene adapter.** 규칙은 Unity 비의존 순수 C# 클래스(`ScheduleClock`, `PlayerStats`, `FarmGrid`, `FactionStandings`, `InspectionResolver`, `Crafting`)에 있고, `MonoBehaviour`는 얇은 어댑터(`TimeScheduleManager`, `PlayerSurvival`, `TileGridManager`, `FactionManager`, `InspectionSystem`, `InventoryHolder`)다. 규칙은 EditMode 테스트로 검증한다.
2. **이벤트 2단 구조.**
   - 순수 클래스 → C# `event` 발행.
   - 어댑터 → `EventChannelSO` 로 포워딩.
   - **UI/VFX/오디오는 EventChannel만 구독** (`OnEnable` 구독 / `OnDisable` 해제). 게임플레이 시스템끼리는 직접 참조 또는 C# event.
3. **순서가 중요한 하루 경계 처리는 이벤트가 아니라 `IDayCycleListener`.** 이벤트 구독 순서는 보장되지 않으므로, 일과 종료 시뮬레이션은 `DayCycleOrder` 오름차순으로 실행된다 (§5).
4. **싱글턴 없음.** 시스템 간 연결은 인스펙터 직렬화 참조. `GameManager`가 컴포지션 루트(공유 RNG, SaveSystem, GameState).
5. **랜덤은 반드시 `IRandomSource` 주입.** 주사위는 항상 `SkillCheckService.Roll()`을 통해 굴린다 (UI 팝업이 모든 판정을 볼 수 있도록). 테스트는 `FixedRandom`으로 결정적.
6. **데이터 참조는 ID로 저장.** 세이브 파일에는 `IdentifiedSO.Id` 만 기록하고 `RegistrySO<T>`로 복원. ID는 출시 후 변경 금지.
7. 핫 패스(`Update`) LINQ 금지, `GetComponent` 캐싱, 매직 넘버 대신 `const`/`enum`/Config SO.
8. 직렬화 필드는 `[SerializeField] private _camelCase` + 읽기 전용 프로퍼티. 세이브 DTO(`*SaveData`)만 JsonUtility 호환을 위해 `public camelCase` 필드 사용.

## 4. 시간 & 일과 상태 머신

- **게임 하루 = 기상(06:00)부터의 분 오프셋.** `GameTime { Day, Minute }` — `Minute`은 06:00 기준 경과 분이라 자정을 넘긴 야간도 같은 날로 취급. 벽시계 변환: `GameCalendar.ClockToOffset/OffsetToClock`, `GameTime.ClockHour/ClockMinute`.
- 1계절 28일, 1년 4계절. `GameTime.Season / DayOfSeason / Year / DayOfWeek`.
- **`DailyScheduleSO`** = 정렬된 `DayPhaseSO` 목록 + 기절 시각(`_passOutHour`, 기본 04:00).
- **`DayPhaseSO`**: `PhaseType`(의미 키), 시작 시각, `ActivityFlags AllowedActivities`(공개적으로 허용되는 행동), `SurveillanceLevel`(은밀 판정 DC 보정: None −2 / Low 0 / Normal +1 / High +3 / Lockdown +5), `AmbientLight`(2D 글로벌 라이트 강도 힌트), `Announcement`(확성기 문구).
- **`ScheduleClock` (순수)**: `Advance(minutes)`는 경계를 넘을 때마다 **한 단계씩** `PhaseChanged`를 발행(건너뛰는 페이즈 없음). 기절 시각 도달 → `EndDay(PassedOut)`.
  이벤트 순서: `DayEnding(ctx)` → (롤오버) → `DayStarted(now)` → `PhaseChanged(prev, Reveille)` → `TimeChanged`.
- **`TimeScheduleManager` (MonoBehaviour, ExecutionOrder −900)**: 실시간 7초 = 게임 10분 (인스펙터 조정). `Pause(token)/Resume(token)` 토큰 방식 일시정지(대화창, 주사위 팝업 등이 각자 토큰 사용), `Spend(minutes)`로 행동 시간 소모, `Sleep()`.

### 기본 일과표 (`SCHEDULE_Default`)

| 시각 | PhaseType | 허용 행동 | 감시 | 비고 |
| --- | --- | --- | --- | --- |
| 06:00 | Reveille | Eat | High | 아침 점호 |
| 07:00 | FarmLabor | Farming | Normal | 부업밭 노역, 할당량 |
| 12:00 | Meal | Eat, Tribute | Normal | 강냉이 죽 배식 |
| 13:00 | Duty | Crafting | Normal | 공방/취사장 보직 |
| 17:00 | FreeTime | Farming, Crafting, Tribute, Trade, Eat | Low | 내무반 정치 |
| 19:00 | SelfCriticism | — | Lockdown | 생활총화 + **관물대 검열 트리거** |
| 21:00 | LightsOut | Rest, Sneak | High | 불침번 순찰 |
| 23:00 | Night | Rest, Sneak, Trade, Farming | Normal | 심야 장마당 / 비밀 밭 |
| 04:00 | — | — | — | 미취침 시 기절 → 다음 날 |

## 5. 하루 경계 시뮬레이션 순서 (`IDayCycleListener`)

`OnDayEnding(in DayEndContext)` → 롤오버 → `OnDayStarted(GameTime)`, 각각 `DayCycleOrder` 오름차순.

| Order | 시스템 | OnDayEnding | OnDayStarted |
| --- | --- | --- | --- |
| 100 `Farming` | `TileGridManager` | 할당량 미달 기합(HP/정신력/의심도) → 작물 성장(물 준 날만) → 다음 날 계절 아니면 고사 | 할당량 리셋 |
| 200 `Survival` | `PlayerSurvival` | 영창 카운트다운 → 영양(짬밥 연속 일수 → 영양실조) → 정신력 감소(종족 계절 보정, 동면) → 의심도 자연 감소 → 기절 페널티 / HP 회복 | 식사 기록 리셋, 겨울 동면 졸음 |
| 300 `Factions` | `FactionManager` | — | 일일 공물 감쇠 카운트 리셋 |
| 400 `Stealth` | `InspectionSystem` | — | 오늘 밤 검열 여부 굴림 (밤안개 특권 시 `EVT_InspectionForewarning` 발행) |

## 6. 시스템별 공개 API (다른 에이전트가 호출하는 것)

### Core
| 타입 | API |
| --- | --- |
| `GameManager` | `Random`, `Saves`, `State`, `ChangeState(GameState)`, `SaveGame()`, `LoadGame()`, event `StateChanged` |
| `TimeScheduleManager` | `Now`, `CurrentPhase`, `IsPaused`, `TickProgress`, `Pause/Resume(token)`, `Spend(min)`, `Sleep()`, `EndDay(reason)`, `Register/Unregister(IDayCycleListener)`, events `TimeChanged/PhaseChanged/DayStarted/DayEnded` |
| `ComponentPool<T>` | `Get(position)`, `Release(item)` — 드롭 아이템, 텍스트 팝업, 파티클. 프리팹 컴포넌트에 `IPoolable` 구현 시 콜백 |
| `SaveSystem` | `Register(ISaveable)`, `Save(slot)`, `TryLoad(slot)` — `GameManager.Start`에서 씬의 모든 `ISaveable` 자동 등록 |

### Survival
| 타입 | API |
| --- | --- |
| `PlayerSurvival` | `Stats`, `Attributes`, `SkillChecks`, `Species` |
| `PlayerStats` | `Health/Sanity/Suspicion`, `Get/GetMax(StatType)`, `Modify(stat, delta)`, `Status`, `HasStatus`, `RecordMeal`, `ApplyStimulant`, `SendToBrig(days)`, `IsInBrig`, events `Changed/StatusChanged/SanityDepleted/FocusedInspectionTriggered/SuspicionMaxed` |
| `SkillCheckService` | `Roll(in SkillCheckRequest)`, `PreviewChance(req)`, `PreviewModifiers(req)`, `AddSource/RemoveSource(ISkillModifierSource)`, event `Resolved` |
| `SkillCheckDefinitionSO` | `ToRequest(dcAdjustment)` |
| `SkillCheck` (static) | 규칙: `2d6 + Σ보정 ≥ DC`, 6-6 대성공, 1-1 대실패. `SuccessChance(mod, dc)` = 정확한 성공 확률(UI 미리보기용) |

### Items
| 타입 | API |
| --- | --- |
| `InventoryHolder` | `Inventory`, `DisplayName` — 씬에 3개: `items.pockets`(주머니 12칸), `items.locker`(관물대 16칸, **검열 대상**), `items.stash`(마룻바닥 은닉처 4칸, 검열 제외) |
| `Inventory` | `this[i]`, `SlotCount`, `Count(item)`, `Contains`, `CanAdd`, `Add`(→남은 수량), `TryRemove`, `RemoveWhere`, event `Changed` |
| `Crafting` (static) | `Validate(recipe, inv, station)`, `Craft(recipe, inv, station, checks, stats)` → `CraftResult`. 불법 레시피는 `check_covert_craft` 판정; 실패 시 재료 소실 + 의심도, 대성공 시 +1개 |
| `Consumables` (static) | `TryConsume(inv, item, stats)` |
| `CarriedItemModifierSource` | 소지품 스킬 보너스(종류당 1회). 플레이어 생성 시 `SkillChecks.AddSource(new CarriedItemModifierSource(pockets.Inventory))` 로 연결 필요 (→ TASK C-08) |

### Farming
| 타입 | API |
| --- | --- |
| `TileGridManager` | `WorldToCell(worldPos)`, `Till(cell)`, `Water(cell)`, `Plant(cell, seedItem)`, `Harvest(cell, attemptSkim)` → `HarvestReport`, `Grid`, `Quota`, events `Harvested`, `QuotaChanged` |
| 타일맵 계약 | `_arableTilemap`: 타일이 있는 셀 = 경작 가능. `_hiddenZoneTilemap`: 겹치는 셀 = 비밀 밭(`FarmZone.Hidden`). `_soilTilemap`/`_cropTilemap`: 매니저가 SetTile로 렌더링. `_tilledSoilTile`/`_wateredSoilTile` + `CropDataSO._stageTiles/_harvestableTile/_witheredTile` 아트 슬롯 |
| 규칙 | 공식 밭은 `Farming` 허용 페이즈에만, 비밀 밭은 `Farming` 또는 `Sneak` 페이즈. 공식 밭의 할당량 작물은 할당량으로 귀속, `attemptSkim=true`면 손재주 판정(DC 8 + 감시 보정): 성공 2개, 대성공 전부, 실패 의심도 +8, 대실패 +20 |

### Factions
| 타입 | API |
| --- | --- |
| `FactionManager` | `Standings`, `HasPerk(FactionPerk)`, `TryGiveTribute(faction, inventory, item, out result)` → `TributeFailure`, event `TributeGiven` |
| `FactionStandings` | `GetAffinity`, `PreviewTribute`, `ApplyTribute`, `Modify`, `ActivePerks`; 같은 날 같은 파벌 반복 공물 50%씩 감쇠, 라이벌 파벌 −25% |
| `IPerkQuery` | 다른 시스템은 `FactionManager` 대신 이 인터페이스로 특권 질의 |
| `NpcAvailability.Resolve(npc, phase, season, awakened)` | NPC 스케줄 + 종족 본능(겨울 동면 → Sleeping, 야행성 → 밤에 Trading) |

### Stealth
| 타입 | API |
| --- | --- |
| `InspectionSystem` | `Scheduler.InspectionToday`, `PlayerKnowsSchedule`, `RunInspection()`, event `InspectionResolved` — `SelfCriticism` 페이즈 진입 시 자동 실행 |
| 규칙 (`InspectionResolver`) | 관물대 금제품 냄새 합 − 은폐력 합 = 순 냄새. 금제품 없음 → Clean(의심도 −5). 순 냄새 0 → Concealed(판정 없음). 그 외 은신 판정 DC = 7 + 순냄새/3 + `_inspectorDifficultyBonus`(검열관별 보정, 기본 0 — 페이즈 감시 보정은 적용하지 않음: 냄새 맡기는 은밀 행동이 아님). 실패 → 금제품 전량 압수, 의심도 +25, 정신력 −10, 영창 1일(대실패 3일) |

## 7. 이벤트 채널 (`Assets/_Project/Data/Events/`)

| 에셋 | 타입 | 페이로드 / 용도 |
| --- | --- | --- |
| `EVT_TimeChanged` | `GameTimeEventChannelSO` | 10분 틱 → 시계 UI |
| `EVT_PhaseChanged` | `DayPhaseEventChannelSO` | 새 페이즈 → 일과표 UI, 확성기 공지, 2D 글로벌 라이트(`AmbientLight`) |
| `EVT_DayStarted` | `GameTimeEventChannelSO` | 아침 → 날짜 카드 |
| `EVT_DayEnded` | `DayEndEventChannelSO` | 하루 결산 화면 (`Reason`: Slept/PassedOut/Jailed) |
| `EVT_StatChanged` | `StatChangedEventChannelSO` | `StatChange{Stat, Previous, Current, Max}` → HP/정신력/의심도 바 |
| `EVT_StatusChanged` | `IntEventChannelSO` | `(StatusEffects)value` → 상태 아이콘 |
| `EVT_SkillCheckResolved` | `SkillCheckEventChannelSO` | `SkillCheckResult` → **주사위 판정 연출** (`UiText.SkillCheckBreakdown` 참고) |
| `EVT_SanityDepleted` | `VoidEventChannelSO` | 본능 폭주 연출 |
| `EVT_FocusedInspection` | `VoidEventChannelSO` | "보위부가 당신을 주시한다" 경고 |
| `EVT_SuspicionMaxed` | `VoidEventChannelSO` | 체포 |
| `EVT_FactionAffinityChanged` | `FactionAffinityEventChannelSO` | `AffinityChange{FactionId, Previous, Current, TierIndex}` → 세력 창 |
| `EVT_PerkUnlocked` | `StringEventChannelSO` | `"factionId:Perks"` → 특권 해금 토스트 |
| `EVT_InspectionResolved` | `InspectionEventChannelSO` | `InspectionReport` → 검열 결과 컷신 |
| `EVT_InspectionForewarning` | `BoolEventChannelSO` | 밤안개 특권 보유 시 아침에 "오늘 밤 검열?" |

새 채널 추가 = `EventChannelSO<T>`를 닫는 클래스 1개 (파일명 = 클래스명) + 이 표 갱신.

## 8. 데이터 (ScriptableObject)

| 폴더 (`Assets/_Project/Data/`) | 타입 | 개수 |
| --- | --- | --- |
| `Schedule/` | `DayPhaseSO`, `DailyScheduleSO` | 8 + 1 |
| `Species/` | `SpeciesDataSO` (특성 플래그, 능력 보너스, 계절 정신력 감소) | 14 (플레이어 기본: 너구리) |
| `Items/` | `ItemDataSO` (카테고리, 금제품/냄새/은폐력, 영양/회복, 암시장가, 소지 보너스) | 30 |
| `Crops/` | `CropDataSO` (씨앗→수확물, 단계별 일수, 계절, 수확량, 재성장, 할당량 여부, 타일) | 8 |
| `Recipes/` | `RecipeDataSO` (재료, 결과, 작업대, 시간, 판정, 실패 의심도) | 10 |
| `SkillChecks/` | `SkillCheckDefinitionSO` | 6: skim, scent_conceal, lockpick, night_sneak, self_criticism, covert_craft |
| `Factions/` | `FactionDataSO` (선호 공물, 티어/특권, 라이벌, 엔딩) | 3 |
| `Npcs/` | `NpcDataSO`, `NpcScheduleSO` | 4 + 2 |
| `Config/` | `SurvivalConfigSO`, `FarmingConfigSO`, `FactionConfigSO`, `InspectionConfigSO` | 4 — **밸런싱은 여기서만** |
| `Databases/` | `ItemDatabaseSO`, `CropDatabaseSO`, `RecipeDatabaseSO`, `FactionDatabaseSO` | 4 — 새 데이터는 반드시 레지스트리에도 등록 |

**재생성:** 메뉴 `Furtardew ▸ Generate MVP Sample Data` (멱등: 기존 에셋 값을 덮어쓰고 GUID 유지). 디자이너가 인스펙터에서 튜닝을 시작하면 생성기 재실행은 그 값을 덮어쓰므로, 이후 콘텐츠는 생성기 또는 에셋 중 **한 쪽만** 원본으로 삼는다 (현재: 생성기가 원본).

## 9. 세이브

- `Application.persistentDataPath/saves/<slot>.json`, 임시 파일 → `File.Replace` (+`.bak`)로 원자적 쓰기.
- `SaveFile { version, savedAtUtcTicks, entries[{key, json}] }`, `SaveSystem.CurrentVersion = 1`. 버전 업 시 `SaveSystem.Migrate`에 단계별 변환 추가.
- 등록된 키: `core.game`(RNG 상태), `core.time`, `survival.player`, `items.pockets`, `items.locker`, `items.stash`, `farming.grid`, `factions.standings`, `stealth.inspection`. **키 변경 금지.**

## 10. 씬 구성 계약 (Antigravity용)

1. `GameSystems.prefab`을 `Barracks_Main`에 배치 (1개만).
2. `Farm` 오브젝트의 `TileGridManager`에 타일맵 4개 + 흙 타일 2개 연결.
3. UI는 `Furtardew.UI` 어셈블리에 작성하고 이벤트 채널 에셋을 인스펙터로 받아 구독. 게임 상태를 바꾸는 버튼(공물 주기, 제작, 수면)은 위 §6 API 호출.
4. 팝업/대화창은 열릴 때 `TimeScheduleManager.Pause(this)`, 닫힐 때 `Resume(this)`.
5. 2D 주야간: `EVT_PhaseChanged` → `DayPhaseSO.AmbientLight`로 Global Light 2D 강도 보간.

## 11. 테스트 & 빌드 검증

```bash
# EditMode 테스트 (65개)
Unity.exe -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile tests.log
# 데이터 재생성
Unity.exe -batchmode -nographics -projectPath . -executeMethod Furtardew.EditorTools.SampleDataGenerator.GenerateFromCommandLine -logFile gen.log
```

테스트 데이터 저작은 `Furtardew.EditorTools.DataAuthoring.Set(obj, "_field", value)` (에디터/테스트 전용 리플렉션 세터) — 런타임 클래스는 읽기 전용 API를 유지한다.
