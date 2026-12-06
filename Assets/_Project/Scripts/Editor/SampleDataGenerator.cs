using System;
using System.Collections.Generic;
using System.IO;
using Furtardew.Core;
using Furtardew.Factions;
using Furtardew.Farming;
using Furtardew.Items;
using Furtardew.Stealth;
using Furtardew.Survival;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Furtardew.EditorTools
{
    /// <summary>
    /// Generates (or refreshes, idempotently) the MVP content set described in Docs/GDD_SUMMARY.md:
    /// timetable, species, items, crops, recipes, skill checks, factions, NPCs, configs, event channels,
    /// registries and the wired GameSystems prefab. Re-running overwrites values on existing assets
    /// without breaking GUID references.
    /// </summary>
    public static class SampleDataGenerator
    {
        private const string DataRoot = "Assets/_Project/Data";
        private const string PrefabRoot = "Assets/_Project/Prefabs/Systems";
        private const string SystemsPrefabPath = PrefabRoot + "/GameSystems.prefab";

        private static readonly string ScheduleDir = DataRoot + "/Schedule";
        private static readonly string SpeciesDir = DataRoot + "/Species";
        private static readonly string ItemsDir = DataRoot + "/Items";
        private static readonly string CropsDir = DataRoot + "/Crops";
        private static readonly string RecipesDir = DataRoot + "/Recipes";
        private static readonly string ChecksDir = DataRoot + "/SkillChecks";
        private static readonly string FactionsDir = DataRoot + "/Factions";
        private static readonly string NpcsDir = DataRoot + "/Npcs";
        private static readonly string ConfigDir = DataRoot + "/Config";
        private static readonly string EventsDir = DataRoot + "/Events";
        private static readonly string DatabaseDir = DataRoot + "/Databases";

        [MenuItem("Furtardew/Generate MVP Sample Data")]
        public static void Generate()
        {
            GenerateInternal();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            BuildSystemsPrefab();
            AssetDatabase.SaveAssets();
            Debug.Log("[Furtardew] MVP sample data generated.");
        }

        /// <summary>Batch-mode entry point: Unity.exe -batchmode -executeMethod Furtardew.EditorTools.SampleDataGenerator.GenerateFromCommandLine</summary>
        public static void GenerateFromCommandLine()
        {
            try
            {
                Generate();
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static GeneratedData _data;

        private sealed class GeneratedData
        {
            public DailyScheduleSO Schedule;
            public SpeciesDataSO PlayerSpecies;
            public SurvivalConfigSO SurvivalConfig;
            public FarmingConfigSO FarmingConfig;
            public FactionConfigSO FactionConfig;
            public InspectionConfigSO InspectionConfig;
            public ItemDatabaseSO ItemDb;
            public CropDatabaseSO CropDb;
            public RecipeDatabaseSO RecipeDb;
            public FactionDatabaseSO FactionDb;
            public readonly Dictionary<string, ItemDataSO> Items = new Dictionary<string, ItemDataSO>();
            public readonly Dictionary<string, Object> Events = new Dictionary<string, Object>();
        }

        private static void GenerateInternal()
        {
            _data = new GeneratedData();

            BuildSchedule();
            Dictionary<string, SpeciesDataSO> species = BuildSpecies();
            Dictionary<string, SkillCheckDefinitionSO> checks = BuildSkillChecks();
            BuildItems();
            List<CropDataSO> crops = BuildCrops();
            List<RecipeDataSO> recipes = BuildRecipes(checks);
            List<FactionDataSO> factions = BuildFactions(species);
            BuildNpcs(species, factions);
            BuildConfigs(checks);
            BuildEventChannels();

            _data.ItemDb = Asset<ItemDatabaseSO>(DatabaseDir, "DB_Items");
            _data.ItemDb.EditorSetEntries(_data.Items.Values);
            EditorUtility.SetDirty(_data.ItemDb);
            _data.CropDb = Asset<CropDatabaseSO>(DatabaseDir, "DB_Crops");
            _data.CropDb.EditorSetEntries(crops);
            EditorUtility.SetDirty(_data.CropDb);
            _data.RecipeDb = Asset<RecipeDatabaseSO>(DatabaseDir, "DB_Recipes");
            _data.RecipeDb.EditorSetEntries(recipes);
            EditorUtility.SetDirty(_data.RecipeDb);
            _data.FactionDb = Asset<FactionDatabaseSO>(DatabaseDir, "DB_Factions");
            _data.FactionDb.EditorSetEntries(factions);
            EditorUtility.SetDirty(_data.FactionDb);

            _data.PlayerSpecies = species["species_raccoon"];
        }

        // ───────────────────────────── Schedule ─────────────────────────────

        private static void BuildSchedule()
        {
            var phases = new List<DayPhaseSO>
            {
                Phase("PHASE_01_Reveille", "phase_reveille", "기상 · 아침 점호", DayPhaseType.Reveille, 6, 0,
                    ActivityFlags.Eat, SurveillanceLevel.High, 0.75f, "전체 기상! 5분 내 점호 집합!"),
                Phase("PHASE_02_FarmLabor", "phase_farm_labor", "오전 부업밭 노역", DayPhaseType.FarmLabor, 7, 0,
                    ActivityFlags.Farming, SurveillanceLevel.Normal, 1f, "군량미 할당량을 완수하라. 낟알 하나도 인민의 것이다."),
                Phase("PHASE_03_Lunch", "phase_lunch", "점심 (강냉이 죽)", DayPhaseType.Meal, 12, 0,
                    ActivityFlags.Eat | ActivityFlags.Tribute, SurveillanceLevel.Normal, 1f, "배식 시작. 한 그릇 이상 금지."),
                Phase("PHASE_04_Duty", "phase_duty", "오후 보직 작업", DayPhaseType.Duty, 13, 0,
                    ActivityFlags.Crafting, SurveillanceLevel.Normal, 1f, "공방·취사장·보초 각 보직으로 이동."),
                Phase("PHASE_05_FreeTime", "phase_free_time", "개인 정비 시간", DayPhaseType.FreeTime, 17, 0,
                    ActivityFlags.Farming | ActivityFlags.Crafting | ActivityFlags.Tribute | ActivityFlags.Trade | ActivityFlags.Eat,
                    SurveillanceLevel.Low, 0.85f, "개인 정비. 단, 반동적 취미 활동은 엄금."),
                Phase("PHASE_06_SelfCriticism", "phase_self_criticism", "생활총화 · 관물대 검열", DayPhaseType.SelfCriticism, 19, 0,
                    ActivityFlags.None, SurveillanceLevel.Lockdown, 0.7f, "생활총화 시작. 동무들의 본능적 일탈을 고발하라."),
                Phase("PHASE_07_LightsOut", "phase_lights_out", "소등 · 불침번 순찰", DayPhaseType.LightsOut, 21, 0,
                    ActivityFlags.Rest | ActivityFlags.Sneak, SurveillanceLevel.High, 0.2f, "소등! 지금부터 이동 시 즉시 보고."),
                Phase("PHASE_08_Night", "phase_night", "심야", DayPhaseType.Night, 23, 0,
                    ActivityFlags.Rest | ActivityFlags.Sneak | ActivityFlags.Trade | ActivityFlags.Farming,
                    SurveillanceLevel.Normal, 0.08f, string.Empty),
            };

            DailyScheduleSO schedule = Asset<DailyScheduleSO>(ScheduleDir, "SCHEDULE_Default");
            schedule.EditorSetup(phases, 4);
            EditorUtility.SetDirty(schedule);
            _data.Schedule = schedule;
        }

        private static DayPhaseSO Phase(string file, string id, string displayName, DayPhaseType type, int hour, int minute,
            ActivityFlags allowed, SurveillanceLevel surveillance, float ambient, string announcement)
        {
            return Identified<DayPhaseSO>(ScheduleDir, file, id, displayName)
                .Set("_phaseType", type)
                .Set("_startHour", hour)
                .Set("_startMinute", minute)
                .Set("_allowedActivities", allowed)
                .Set("_surveillance", surveillance)
                .Set("_ambientLight", ambient)
                .Set("_announcement", announcement);
        }

        // ───────────────────────────── Species ─────────────────────────────

        private static Dictionary<string, SpeciesDataSO> BuildSpecies()
        {
            var map = new Dictionary<string, SpeciesDataSO>();
            void Add(string id, string name, SpeciesTrait traits, string description, int[] seasonal, params AttributeBonus[] bonuses)
            {
                map[id] = Identified<SpeciesDataSO>(SpeciesDir, "SPECIES_" + id.Substring("species_".Length), id, name)
                    .Set("_traits", traits)
                    .Set("_description", description)
                    .Set("_seasonalSanityDrain", seasonal ?? new int[GameCalendar.SeasonsPerYear])
                    .Set("_attributeBonuses", new List<AttributeBonus>(bonuses));
            }

            int[] winterHeavy = { 0, 0, 0, 3 };
            int[] springShed = { 2, 0, 0, 0 };

            Add("species_raccoon", "너구리", SpeciesTrait.Nocturnal | SpeciesTrait.LockPicker,
                "주인공 기본 종족. 섬세한 앞발과 야행성으로 빼돌리기와 야간 공작에 능하다.", null,
                B(AttributeType.Dexterity, 2), B(AttributeType.Stealth, 1));
            Add("species_brown_bear", "불곰", SpeciesTrait.Hibernator | SpeciesTrait.Carnivore,
                "붉은 엄니파의 주력. 겨울만 되면 꾸벅꾸벅 존다.", winterHeavy, B(AttributeType.Might, 3));
            Add("species_boar", "멧돼지", SpeciesTrait.KeenNose, "코로 땅을 뒤집는 돌격형 인민.", null,
                B(AttributeType.Might, 2), B(AttributeType.Senses, 1));
            Add("species_tiger", "호랑이", SpeciesTrait.Carnivore, "짬밥만 먹으면 눈빛이 변한다.", null,
                B(AttributeType.Might, 2), B(AttributeType.Stealth, 1));
            Add("species_bison", "들소", SpeciesTrait.None, "말없이 쟁기를 끄는 노력영웅.", null, B(AttributeType.Might, 3));
            Add("species_owl", "수리부엉이", SpeciesTrait.Nocturnal, "밤안개 상단의 눈. 고개가 270도 돈다.", null,
                B(AttributeType.Senses, 3));
            Add("species_bat", "박쥐", SpeciesTrait.Nocturnal, "초음파로 순찰 동선을 읽는다.", null,
                B(AttributeType.Senses, 2), B(AttributeType.Stealth, 1));
            Add("species_fox", "여우", SpeciesTrait.Nocturnal | SpeciesTrait.KeenNose, "장마당의 흥정꾼.", null,
                B(AttributeType.Persuasion, 2), B(AttributeType.Dexterity, 1));
            Add("species_crow", "까마귀", SpeciesTrait.None, "반짝이는 것은 일단 챙긴다.", null,
                B(AttributeType.Dexterity, 1), B(AttributeType.Senses, 1));
            Add("species_siamese", "샴고양이", SpeciesTrait.Climber | SpeciesTrait.Shedder, "잿빛 펜촉회의 서기. 캣닢에 약하다.", springShed,
                B(AttributeType.Persuasion, 2), B(AttributeType.Stealth, 1));
            Add("species_deer", "사슴", SpeciesTrait.Shedder, "온순해 보이지만 보고서는 칼같다.", springShed,
                B(AttributeType.Senses, 1), B(AttributeType.Persuasion, 1));
            Add("species_wolf", "늑대", SpeciesTrait.Howler | SpeciesTrait.Carnivore | SpeciesTrait.KeenNose,
                "보름달 밤 하울링을 참는 것이 사상투쟁이다.", null, B(AttributeType.Senses, 2), B(AttributeType.Might, 1));
            Add("species_snake", "뱀", SpeciesTrait.Hibernator, "보위부 밀고 담당.", winterHeavy, B(AttributeType.Stealth, 2));
            Add("species_hound", "사냥개", SpeciesTrait.KeenNose, "보위부 지도원. 관물대 냄새를 맡는다.", null,
                B(AttributeType.Senses, 3));
            return map;
        }

        private static AttributeBonus B(AttributeType attribute, int value) => new AttributeBonus(attribute, value);

        // ───────────────────────────── Skill Checks ─────────────────────────────

        private static Dictionary<string, SkillCheckDefinitionSO> BuildSkillChecks()
        {
            var map = new Dictionary<string, SkillCheckDefinitionSO>();
            void Add(string id, string name, AttributeType attribute, int dc, string success, string failure)
            {
                map[id] = Identified<SkillCheckDefinitionSO>(ChecksDir, "CHECK_" + id.Substring("check_".Length), id, name)
                    .Set("_attribute", attribute)
                    .Set("_difficulty", dc)
                    .Set("_successText", success)
                    .Set("_failureText", failure);
            }

            Add("check_skim", "수확물 빼돌리기", AttributeType.Dexterity, 8,
                "강냉이 몇 알이 소매 속으로 사라졌다.", "감시병의 눈이 당신의 불룩한 주머니에 꽂혔다.");
            Add("check_scent_conceal", "관물대 냄새 은폐", AttributeType.Stealth, 7,
                "지도원이 코를 킁킁대다 그냥 지나갔다.", "지도원의 코가 관물대 깊숙이 들어온다…");
            Add("check_lockpick", "자물쇠 따기", AttributeType.Dexterity, 9,
                "딸깍.", "핀이 부러졌다.");
            Add("check_night_sneak", "야간 잠입", AttributeType.Stealth, 8,
                "불침번의 손전등이 등 뒤를 스쳐 지나갔다.", "\"거기 누구야!\"");
            Add("check_self_criticism", "생활총화 설득", AttributeType.Persuasion, 8,
                "눈물의 자아비판에 분조장이 고개를 끄덕였다.", "\"동무의 반성에는 진정성이 없소.\"");
            Add("check_covert_craft", "몰래 제작", AttributeType.Stealth, 7,
                "아무도 냄새를 눈치채지 못했다.", "부글부글 끓는 소리가 너무 컸다.");
            return map;
        }

        // ───────────────────────────── Items ─────────────────────────────

        private static void BuildItems()
        {
            // Seeds
            Item("seed_corn", "강냉이 씨앗", ItemCategory.Seed, "군량미 1호 작물.", maxStack: 50);
            Item("seed_potato", "씨감자", ItemCategory.Seed, "척박한 황무지에서도 자란다.", maxStack: 50);
            Item("seed_speed_bean", "속도전 콩 씨앗", ItemCategory.Seed, "\"속도전으로 콩을 키우자!\"", maxStack: 50);
            Item("seed_catnip", "캣닢 씨앗", ItemCategory.Seed, "자본주의 향락 작물.", maxStack: 30, contraband: true, scent: 1);
            Item("seed_silvervine", "개다래 묘목", ItemCategory.Seed, "마따따비. 고양잇과를 무너뜨린다.", maxStack: 20, contraband: true, scent: 1);
            Item("seed_mint", "박하 씨앗", ItemCategory.Seed, "냄새를 덮는 허브.", maxStack: 30);
            Item("spawn_mushroom", "버섯 종균", ItemCategory.Seed, "어두운 곳에서 자라는 고단백 식량.", maxStack: 30, contraband: true, scent: 1);
            Item("seed_glow_berry", "야광 열매 씨앗", ItemCategory.Seed, "밤안개 상단이 탐내는 열매.", maxStack: 20, contraband: true, scent: 1);

            // Crops
            Item("crop_corn", "강냉이", ItemCategory.Crop, "할당량 작물. 생으로 씹으면 배는 찬다.",
                maxStack: 50, nutrition: NutritionQuality.Gruel, value: 1);
            Item("crop_potato", "감자", ItemCategory.Crop, "삶으면 그럭저럭 식사.", maxStack: 50, nutrition: NutritionQuality.Normal, hp: 3, value: 2);
            Item("crop_speed_bean", "속도전 콩", ItemCategory.Crop, "단백질 공급원.", maxStack: 50, nutrition: NutritionQuality.Normal, value: 2);
            Item("crop_catnip", "캣닢", ItemCategory.Crop, "한 잎이면 세상이 몽롱하다.",
                maxStack: 30, contraband: true, scent: 3, sanity: 8, value: 6);
            Item("crop_silvervine", "마따따비 열매", ItemCategory.Crop, "고양잇과 간부를 녹이는 열매.",
                maxStack: 30, contraband: true, scent: 4, sanity: 6, value: 8);
            Item("crop_mint", "박하", ItemCategory.Crop, "알싸한 향이 금제품 냄새를 덮는다.", maxStack: 30, conceal: 2, sanity: 1, value: 2);
            Item("crop_mushroom", "고단백 버섯", ItemCategory.Crop, "고기 맛이 나는 버섯. 육식 수인의 구원.",
                maxStack: 30, contraband: true, scent: 2, nutrition: NutritionQuality.Normal, hp: 4, value: 4);
            Item("crop_glow_berry", "야광 열매", ItemCategory.Crop, "어둠 속에서 은은히 빛난다.",
                maxStack: 30, contraband: true, scent: 2, sanity: 3, value: 10);

            // Food & processed
            Item("food_corn_gruel", "강냉이 죽", ItemCategory.Food, "배식 짬밥. 매일 먹으면 영양실조.",
                maxStack: 10, nutrition: NutritionQuality.Gruel, hp: 2);
            Item("proc_corn_liquor", "강냉이 밀주", ItemCategory.Processed, "고도수. 붉은 엄니파의 혈액.",
                maxStack: 10, contraband: true, scent: 5, sanity: 10, hp: -3, value: 15);
            Item("proc_meat_steak", "대체육 스테이크", ItemCategory.Processed, "버섯과 콩으로 빚은 고기의 환상.",
                maxStack: 10, contraband: true, scent: 4, nutrition: NutritionQuality.Rich, hp: 12, sanity: 4, value: 14);
            Item("proc_silvervine_cigar", "마따따비 시가", ItemCategory.Processed, "밤안개 상단 간부의 기호품.",
                maxStack: 10, contraband: true, scent: 4, sanity: 12, value: 18);
            Item("proc_catnip_tea", "고급 캣닢 허브티", ItemCategory.Processed, "잿빛 펜촉회 서기들의 은밀한 사치.",
                maxStack: 10, contraband: true, scent: 2, sanity: 15, value: 16);
            Item("proc_calming_potion", "진정 포션", ItemCategory.Processed, "본능을 잠재운다. 늑대들이 몰래 찾는다.",
                maxStack: 10, contraband: true, scent: 1, sanity: 20, value: 14);
            Item("proc_awakening_pill", "각성 환약", ItemCategory.Processed, "동면 수인을 깨운다. 겨울 필수품.",
                maxStack: 10, contraband: true, scent: 1, stimulant: true, value: 12);
            Item("proc_cashmere_liner", "털갈이 캐시미어 내피", ItemCategory.Processed, "모아둔 털로 짠 따뜻한 내피.",
                maxStack: 5, contraband: true, scent: 1, value: 20);

            // Concealers
            Item("proc_herb_pouch", "허브 주머니", ItemCategory.Concealer, "박하 향으로 관물대 냄새를 덮는다.", maxStack: 10, conceal: 6, value: 5);
            Item("proc_wet_furball", "젖은 털뭉치", ItemCategory.Concealer, "축축한 털 냄새가 모든 걸 덮는다. 위생 검열 주의.",
                maxStack: 10, conceal: 3, value: 1);

            // Tools & materials & valuables
            Item("tool_homemade_trowel", "사제 모종삽", ItemCategory.Tool, "숟가락을 갈아 만든 모종삽. 손재주 +1.",
                maxStack: 1, contraband: true, scent: 0, value: 6, bonuses: new List<AttributeBonus> { B(AttributeType.Dexterity, 1) });
            Item("mat_shed_fur", "털갈이 털뭉치", ItemCategory.Material, "봄마다 수북이 빠지는 털.", maxStack: 50, value: 1);
            Item("mat_scrap_metal", "고철", ItemCategory.Material, "녹슨 숟가락, 철사, 깡통.", maxStack: 30, value: 2);
            Item("val_chocopie", "초코파이", ItemCategory.Valuable, "남조선산 밀수품. 정(情)의 화폐.",
                maxStack: 20, contraband: true, scent: 2, sanity: 10, nutrition: NutritionQuality.Normal, value: 25);
        }

        private static ItemDataSO Item(string id, string name, ItemCategory category, string description,
            int maxStack = 20, bool contraband = false, int scent = 0, int conceal = 0,
            NutritionQuality nutrition = NutritionQuality.None, int hp = 0, int sanity = 0, int suspicion = 0,
            bool stimulant = false, int value = 0, List<AttributeBonus> bonuses = null)
        {
            ItemDataSO item = Identified<ItemDataSO>(ItemsDir, "ITEM_" + id, id, name)
                .Set("_category", category)
                .Set("_description", description)
                .Set("_maxStack", maxStack)
                .Set("_isContraband", contraband)
                .Set("_scent", scent)
                .Set("_concealPower", conceal)
                .Set("_nutrition", nutrition)
                .Set("_healthRestore", hp)
                .Set("_sanityRestore", sanity)
                .Set("_suspicionChange", suspicion)
                .Set("_isStimulant", stimulant)
                .Set("_blackMarketValue", value)
                .Set("_carriedBonuses", bonuses ?? new List<AttributeBonus>());
            _data.Items[id] = item;
            return item;
        }

        private static ItemDataSO I(string id) => _data.Items[id];

        // ───────────────────────────── Crops ─────────────────────────────

        private static List<CropDataSO> BuildCrops()
        {
            var list = new List<CropDataSO>();
            void Add(string id, string name, string seed, string harvest, int[] stages, SeasonMask seasons,
                int yieldMin, int yieldMax, int regrow, bool quota)
            {
                list.Add(Identified<CropDataSO>(CropsDir, "CROP_" + id.Substring("crop_".Length), id, name)
                    .Set("_seedItem", I(seed))
                    .Set("_harvestItem", I(harvest))
                    .Set("_stageDays", stages)
                    .Set("_seasons", seasons)
                    .Set("_yieldMin", yieldMin)
                    .Set("_yieldMax", yieldMax)
                    .Set("_regrowDays", regrow)
                    .Set("_isQuotaCrop", quota));
            }

            Add("crop_corn", "강냉이", "seed_corn", "crop_corn", new[] { 1, 2, 2 }, SeasonMask.Spring | SeasonMask.Summer, 2, 4, 0, true);
            Add("crop_potato", "감자", "seed_potato", "crop_potato", new[] { 1, 2, 1 }, SeasonMask.Spring | SeasonMask.Autumn, 1, 3, 0, true);
            Add("crop_speed_bean", "속도전 콩", "seed_speed_bean", "crop_speed_bean", new[] { 1, 1, 1 },
                SeasonMask.Spring | SeasonMask.Summer | SeasonMask.Autumn, 2, 3, 2, true);
            Add("crop_catnip", "캣닢", "seed_catnip", "crop_catnip", new[] { 1, 2 }, SeasonMask.Spring | SeasonMask.Summer, 1, 2, 3, false);
            Add("crop_silvervine", "마따따비", "seed_silvervine", "crop_silvervine", new[] { 2, 2, 2 }, SeasonMask.Summer | SeasonMask.Autumn, 1, 2, 4, false);
            Add("crop_mint", "박하", "seed_mint", "crop_mint", new[] { 1, 1 }, SeasonMask.Spring | SeasonMask.Summer | SeasonMask.Autumn, 1, 3, 2, false);
            Add("crop_mushroom", "고단백 버섯", "spawn_mushroom", "crop_mushroom", new[] { 1, 1, 1 }, SeasonMask.All, 1, 3, 0, false);
            Add("crop_glow_berry", "야광 열매", "seed_glow_berry", "crop_glow_berry", new[] { 2, 2, 2 }, SeasonMask.Summer | SeasonMask.Autumn, 1, 2, 3, false);
            return list;
        }

        // ───────────────────────────── Recipes ─────────────────────────────

        private static List<RecipeDataSO> BuildRecipes(Dictionary<string, SkillCheckDefinitionSO> checks)
        {
            var list = new List<RecipeDataSO>();
            SkillCheckDefinitionSO covert = checks["check_covert_craft"];
            void Add(string id, string name, CraftStation station, int minutes, bool illicit, int suspicion, ItemStack output, params ItemStack[] inputs)
            {
                list.Add(Identified<RecipeDataSO>(RecipesDir, "RECIPE_" + id.Substring("recipe_".Length), id, name)
                    .Set("_ingredients", new List<ItemStack>(inputs))
                    .Set("_output", output)
                    .Set("_station", station)
                    .Set("_craftMinutes", minutes)
                    .Set("_skillCheck", illicit ? covert : null)
                    .Set("_suspicionOnFailure", suspicion)
                    .Set("_isIllicit", illicit));
            }

            Add("recipe_corn_liquor", "강냉이 밀주 담그기", CraftStation.Kitchen, 60, true, 8, S("proc_corn_liquor", 1), S("crop_corn", 3));
            Add("recipe_meat_steak", "대체육 스테이크", CraftStation.Kitchen, 45, true, 6, S("proc_meat_steak", 1), S("crop_mushroom", 2), S("crop_speed_bean", 1));
            Add("recipe_silvervine_cigar", "마따따비 시가 말기", CraftStation.Locker, 30, true, 6, S("proc_silvervine_cigar", 1), S("crop_silvervine", 2));
            Add("recipe_catnip_tea", "고급 캣닢 허브티", CraftStation.Kitchen, 30, true, 5, S("proc_catnip_tea", 1), S("crop_catnip", 2), S("crop_mint", 1));
            Add("recipe_calming_potion", "진정 포션 조제", CraftStation.Workshop, 45, true, 6, S("proc_calming_potion", 1), S("crop_catnip", 1), S("crop_mint", 2));
            Add("recipe_awakening_pill", "각성 환약 조제", CraftStation.Workshop, 45, true, 6, S("proc_awakening_pill", 1), S("crop_silvervine", 1), S("crop_speed_bean", 2));
            Add("recipe_cashmere_liner", "캐시미어 내피 짜기", CraftStation.Workshop, 90, true, 4, S("proc_cashmere_liner", 1), S("mat_shed_fur", 6));
            Add("recipe_homemade_trowel", "사제 모종삽", CraftStation.Workshop, 60, true, 10, S("tool_homemade_trowel", 1), S("mat_scrap_metal", 2));
            Add("recipe_herb_pouch", "허브 주머니", CraftStation.Locker, 20, false, 0, S("proc_herb_pouch", 1), S("crop_mint", 2), S("mat_shed_fur", 1));
            Add("recipe_wet_furball", "젖은 털뭉치", CraftStation.Anywhere, 10, false, 0, S("proc_wet_furball", 1), S("mat_shed_fur", 2));
            return list;
        }

        private static ItemStack S(string itemId, int count) => new ItemStack(I(itemId), count);

        // ───────────────────────────── Factions ─────────────────────────────

        private static List<FactionDataSO> BuildFactions(Dictionary<string, SpeciesDataSO> species)
        {
            FactionDataSO redTusk = Identified<FactionDataSO>(FactionsDir, "FACTION_RedTusk", "faction_red_tusk", "붉은 엄니파");
            FactionDataSO nightFog = Identified<FactionDataSO>(FactionsDir, "FACTION_NightFog", "faction_night_fog", "밤안개 상단");
            FactionDataSO greyQuill = Identified<FactionDataSO>(FactionsDir, "FACTION_GreyQuill", "faction_grey_quill", "잿빛 펜촉회");

            redTusk
                .Set("_description", "무투파 군벌. 힘이 곧 사상이다.")
                .Set("_color", new Color(0.72f, 0.16f, 0.14f))
                .Set("_memberSpecies", Species(species, "species_brown_bear", "species_boar", "species_tiger", "species_bison"))
                .Set("_giftPreferences", Prefs((I("proc_meat_steak"), 12), (I("proc_corn_liquor"), 10), (I("val_chocopie"), 4),
                    (I("crop_mushroom"), 3), (I("proc_catnip_tea"), -3)))
                .Set("_defaultGiftAffinity", 1)
                .Set("_tiers", Tiers(
                    (10, "얼굴 아는 신병", FactionPerk.ExtortionImmunity),
                    (35, "엄니 형제", FactionPerk.PrimeFarmPlot),
                    (70, "돌격대장", FactionPerk.CoupSupport)))
                .Set("_rivals", new List<FactionDataSO> { greyQuill })
                .Set("_endingRouteId", "ending_coup")
                .Set("_endingSummary", "무력 쿠데타 — 장갑차로 정문을 정면 돌파한다.");

            nightFog
                .Set("_description", "밀수와 장마당을 쥔 야행성 상인 조직.")
                .Set("_color", new Color(0.29f, 0.33f, 0.55f))
                .Set("_memberSpecies", Species(species, "species_owl", "species_bat", "species_fox", "species_crow"))
                .Set("_giftPreferences", Prefs((I("crop_glow_berry"), 10), (I("proc_silvervine_cigar"), 12), (I("val_chocopie"), 6),
                    (I("crop_silvervine"), 5), (I("food_corn_gruel"), -2)))
                .Set("_defaultGiftAffinity", 1)
                .Set("_tiers", Tiers(
                    (10, "단골손님", FactionPerk.BlackMarketAccess),
                    (35, "밤안개 연락책", FactionPerk.InspectionForewarning),
                    (70, "선주의 동업자", FactionPerk.SmugglerBoat)))
                .Set("_rivals", new List<FactionDataSO> { greyQuill })
                .Set("_endingRouteId", "ending_river")
                .Set("_endingSummary", "국경 강 도하 — 밀수선 화물칸에 숨어 탈출한다.");

            greyQuill
                .Set("_description", "행정과 보위부를 장악한 서류의 권력.")
                .Set("_color", new Color(0.55f, 0.55f, 0.58f))
                .Set("_memberSpecies", Species(species, "species_siamese", "species_deer", "species_wolf", "species_snake"))
                .Set("_giftPreferences", Prefs((I("proc_catnip_tea"), 12), (I("proc_calming_potion"), 10), (I("proc_cashmere_liner"), 14),
                    (I("crop_catnip"), 4), (I("proc_corn_liquor"), -5)))
                .Set("_defaultGiftAffinity", 1)
                .Set("_tiers", Tiers(
                    (10, "협조적 인민", FactionPerk.NightPass),
                    (35, "서류의 친구", FactionPerk.RecordErasure),
                    (70, "성분 세탁 대상자", FactionPerk.TransferOrderForgery | FactionPerk.CentralPartyTransfer)))
                .Set("_rivals", new List<FactionDataSO> { redTusk, nightFog })
                .Set("_endingRouteId", "ending_transfer")
                .Set("_endingSummary", "성분 세탁 후 중앙당 전출 — 서류 한 장으로 걸어 나간다.");

            return new List<FactionDataSO> { redTusk, nightFog, greyQuill };
        }

        private static List<SpeciesDataSO> Species(Dictionary<string, SpeciesDataSO> map, params string[] ids)
        {
            var list = new List<SpeciesDataSO>();
            for (int i = 0; i < ids.Length; i++)
            {
                list.Add(map[ids[i]]);
            }
            return list;
        }

        private static List<GiftPreference> Prefs(params (ItemDataSO item, int affinity)[] entries)
        {
            var list = new List<GiftPreference>();
            for (int i = 0; i < entries.Length; i++)
            {
                list.Add(new GiftPreference { Item = entries[i].item, Affinity = entries[i].affinity });
            }
            return list;
        }

        private static List<FactionTier> Tiers(params (int threshold, string title, FactionPerk perks)[] entries)
        {
            var list = new List<FactionTier>();
            for (int i = 0; i < entries.Length; i++)
            {
                list.Add(new FactionTier { Threshold = entries[i].threshold, Title = entries[i].title, Perks = entries[i].perks });
            }
            return list;
        }

        // ───────────────────────────── NPCs ─────────────────────────────

        private static void BuildNpcs(Dictionary<string, SpeciesDataSO> species, List<FactionDataSO> factions)
        {
            NpcScheduleSO soldier = Asset<NpcScheduleSO>(NpcsDir, "NPCSCHED_Soldier").Set("_entries", new List<NpcScheduleEntry>
            {
                Entry(DayPhaseType.Reveille, "loc_parade_ground", NpcActivity.Idle),
                Entry(DayPhaseType.FarmLabor, "loc_farm_official", NpcActivity.Working),
                Entry(DayPhaseType.Meal, "loc_mess_hall", NpcActivity.Idle),
                Entry(DayPhaseType.Duty, "loc_workshop", NpcActivity.Working),
                Entry(DayPhaseType.FreeTime, "loc_barracks", NpcActivity.Trading),
                Entry(DayPhaseType.SelfCriticism, "loc_meeting_hall", NpcActivity.Idle),
                Entry(DayPhaseType.LightsOut, "loc_barracks", NpcActivity.Sleeping),
                Entry(DayPhaseType.Night, "loc_barracks", NpcActivity.Sleeping),
            });
            NpcScheduleSO inspector = Asset<NpcScheduleSO>(NpcsDir, "NPCSCHED_Inspector").Set("_entries", new List<NpcScheduleEntry>
            {
                Entry(DayPhaseType.Reveille, "loc_parade_ground", NpcActivity.Inspecting),
                Entry(DayPhaseType.FarmLabor, "loc_farm_watchtower", NpcActivity.Patrolling),
                Entry(DayPhaseType.Meal, "loc_mess_hall", NpcActivity.Patrolling),
                Entry(DayPhaseType.Duty, "loc_security_office", NpcActivity.Working),
                Entry(DayPhaseType.FreeTime, "loc_barracks", NpcActivity.Patrolling),
                Entry(DayPhaseType.SelfCriticism, "loc_barracks", NpcActivity.Inspecting),
                Entry(DayPhaseType.LightsOut, "loc_corridor", NpcActivity.Patrolling),
                Entry(DayPhaseType.Night, "loc_security_office", NpcActivity.Sleeping),
            });

            void Add(string id, string name, string speciesId, FactionDataSO faction, NpcScheduleSO schedule, bool officer, string bio)
            {
                Identified<NpcDataSO>(NpcsDir, "NPC_" + id.Substring("npc_".Length), id, name)
                    .Set("_species", species[speciesId])
                    .Set("_faction", faction)
                    .Set("_schedule", schedule)
                    .Set("_isOfficer", officer)
                    .Set("_bio", bio);
            }

            Add("npc_red_tusk_boss", "강철곰 특무상사", "species_brown_bear", factions[0], soldier, true,
                "붉은 엄니파 두목. 겨울엔 각성 환약 없이는 일어나지 못한다.");
            Add("npc_night_fog_boss", "수리 장마당 아바이", "species_owl", factions[1], soldier, true,
                "밤안개 상단의 우두머리. 낮에는 늘 졸고 있다.");
            Add("npc_grey_quill_boss", "삼묘 정치지도원", "species_siamese", factions[2], soldier, true,
                "잿빛 펜촉회 수장. 서류 한 장으로 누구든 사라지게 만든다.");
            Add("npc_inspector_hound", "견충성 보위부 지도원", "species_hound", null, inspector, true,
                "관물대 검열 담당. 코끝에 걸리면 끝이다.");
        }

        private static NpcScheduleEntry Entry(DayPhaseType phase, string location, NpcActivity activity) =>
            new NpcScheduleEntry { Phase = phase, LocationId = location, Activity = activity };

        // ───────────────────────────── Configs ─────────────────────────────

        private static void BuildConfigs(Dictionary<string, SkillCheckDefinitionSO> checks)
        {
            _data.SurvivalConfig = Asset<SurvivalConfigSO>(ConfigDir, "CFG_Survival")
                .Set("_baseAttributes", new List<AttributeBonus>
                {
                    B(AttributeType.Dexterity, 1),
                    B(AttributeType.Stealth, 1),
                    B(AttributeType.Persuasion, 0),
                    B(AttributeType.Might, 0),
                    B(AttributeType.Senses, 0),
                });
            _data.FarmingConfig = Asset<FarmingConfigSO>(ConfigDir, "CFG_Farming").Set("_skimCheck", checks["check_skim"]);
            _data.FactionConfig = Asset<FactionConfigSO>(ConfigDir, "CFG_Factions");
            _data.InspectionConfig = Asset<InspectionConfigSO>(ConfigDir, "CFG_Inspection").Set("_concealCheck", checks["check_scent_conceal"]);
        }

        // ───────────────────────────── Event Channels ─────────────────────────────

        private static void BuildEventChannels()
        {
            Channel<GameTimeEventChannelSO>("EVT_TimeChanged", "Every clock tick (10 game minutes).");
            Channel<DayPhaseEventChannelSO>("EVT_PhaseChanged", "Timetable phase entered.");
            Channel<GameTimeEventChannelSO>("EVT_DayStarted", "Reveille of a new day.");
            Channel<DayEndEventChannelSO>("EVT_DayEnded", "After all day-cycle listeners processed the day end.");
            Channel<StatChangedEventChannelSO>("EVT_StatChanged", "HP / Sanity / Suspicion changed.");
            Channel<IntEventChannelSO>("EVT_StatusChanged", "StatusEffects flags (cast to int).");
            Channel<SkillCheckEventChannelSO>("EVT_SkillCheckResolved", "Any 2d6 check resolved — drive the dice popup.");
            Channel<VoidEventChannelSO>("EVT_SanityDepleted", "Sanity hit 0: instinct frenzy.");
            Channel<VoidEventChannelSO>("EVT_FocusedInspection", "Suspicion crossed the focused-inspection threshold.");
            Channel<VoidEventChannelSO>("EVT_SuspicionMaxed", "Suspicion maxed: arrest.");
            Channel<FactionAffinityEventChannelSO>("EVT_FactionAffinityChanged", "Faction affinity changed.");
            Channel<StringEventChannelSO>("EVT_PerkUnlocked", "\"factionId:Perks\" when new perks unlock.");
            Channel<InspectionEventChannelSO>("EVT_InspectionResolved", "Locker inspection report.");
            Channel<BoolEventChannelSO>("EVT_InspectionForewarning", "Morning leak: inspection tonight? (forewarning perk only)");
        }

        private static void Channel<T>(string file, string description) where T : ScriptableObject
        {
            _data.Events[file] = Asset<T>(EventsDir, file).Set("_description", description);
        }

        private static T Evt<T>(string file) where T : Object => (T)_data.Events[file];

        // ───────────────────────────── Systems Prefab ─────────────────────────────

        private static void BuildSystemsPrefab()
        {
            EnsureFolder(PrefabRoot);
            var root = new GameObject("GameSystems");
            try
            {
                GameManager game = Child<GameManager>(root, "GameManager");
                TimeScheduleManager time = Child<TimeScheduleManager>(root, "TimeSchedule");
                GameObject player = new GameObject("PlayerState");
                player.transform.SetParent(root.transform, false);
                PlayerSurvival survival = player.AddComponent<PlayerSurvival>();
                InventoryHolder pockets = player.AddComponent<InventoryHolder>();
                InventoryHolder locker = Child<InventoryHolder>(root, "Locker");
                InventoryHolder stash = Child<InventoryHolder>(root, "HiddenStash");
                TileGridManager farm = Child<TileGridManager>(root, "Farm");
                FactionManager factions = Child<FactionManager>(root, "Factions");
                InspectionSystem inspection = Child<InspectionSystem>(root, "Inspection");

                game.Set("_time", time);

                time.Set("_schedule", _data.Schedule)
                    .Set("_timeChanged", Evt<GameTimeEventChannelSO>("EVT_TimeChanged"))
                    .Set("_phaseChanged", Evt<DayPhaseEventChannelSO>("EVT_PhaseChanged"))
                    .Set("_dayStarted", Evt<GameTimeEventChannelSO>("EVT_DayStarted"))
                    .Set("_dayEnded", Evt<DayEndEventChannelSO>("EVT_DayEnded"));

                survival.Set("_game", game)
                    .Set("_time", time)
                    .Set("_config", _data.SurvivalConfig)
                    .Set("_species", _data.PlayerSpecies)
                    .Set("_statChanged", Evt<StatChangedEventChannelSO>("EVT_StatChanged"))
                    .Set("_statusChanged", Evt<IntEventChannelSO>("EVT_StatusChanged"))
                    .Set("_skillCheckResolved", Evt<SkillCheckEventChannelSO>("EVT_SkillCheckResolved"))
                    .Set("_sanityDepleted", Evt<VoidEventChannelSO>("EVT_SanityDepleted"))
                    .Set("_focusedInspectionTriggered", Evt<VoidEventChannelSO>("EVT_FocusedInspection"))
                    .Set("_suspicionMaxed", Evt<VoidEventChannelSO>("EVT_SuspicionMaxed"));

                pockets.Set("_saveKey", "items.pockets")
                    .Set("_displayName", "주머니")
                    .Set("_slotCount", 12)
                    .Set("_database", _data.ItemDb)
                    .Set("_startingItems", new List<ItemStack>
                    {
                        S("seed_corn", 12), S("seed_potato", 6), S("seed_catnip", 3), S("seed_mint", 4), S("food_corn_gruel", 2),
                    });
                locker.Set("_saveKey", "items.locker")
                    .Set("_displayName", "관물대")
                    .Set("_slotCount", 16)
                    .Set("_database", _data.ItemDb)
                    .Set("_startingItems", new List<ItemStack> { S("mat_shed_fur", 3) });
                stash.Set("_saveKey", "items.stash")
                    .Set("_displayName", "마룻바닥 밑 은닉처")
                    .Set("_slotCount", 4)
                    .Set("_database", _data.ItemDb)
                    .Set("_startingItems", new List<ItemStack>());

                farm.Set("_game", game)
                    .Set("_time", time)
                    .Set("_player", survival)
                    .Set("_pockets", pockets)
                    .Set("_crops", _data.CropDb)
                    .Set("_config", _data.FarmingConfig);

                factions.Set("_time", time)
                    .Set("_factions", _data.FactionDb)
                    .Set("_config", _data.FactionConfig)
                    .Set("_affinityChanged", Evt<FactionAffinityEventChannelSO>("EVT_FactionAffinityChanged"))
                    .Set("_perkUnlocked", Evt<StringEventChannelSO>("EVT_PerkUnlocked"));

                inspection.Set("_game", game)
                    .Set("_time", time)
                    .Set("_player", survival)
                    .Set("_locker", locker)
                    .Set("_factions", factions)
                    .Set("_config", _data.InspectionConfig)
                    .Set("_inspectionResolved", Evt<InspectionEventChannelSO>("EVT_InspectionResolved"))
                    .Set("_forewarning", Evt<BoolEventChannelSO>("EVT_InspectionForewarning"));

                PrefabUtility.SaveAsPrefabAsset(root, SystemsPrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static T Child<T>(GameObject parent, string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            return go.AddComponent<T>();
        }

        // ───────────────────────────── Asset helpers ─────────────────────────────

        private static T Identified<T>(string folder, string file, string id, string displayName) where T : IdentifiedSO =>
            Asset<T>(folder, file).Set("_id", id).Set("_displayName", displayName);

        private static T Asset<T>(string folder, string file) where T : ScriptableObject
        {
            EnsureFolder(folder);
            string path = $"{folder}/{file}.asset";
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }
            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent))
            {
                EnsureFolder(parent);
            }
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
