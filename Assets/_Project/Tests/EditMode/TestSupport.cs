using System;
using System.Collections.Generic;
using Furtardew.Core;
using Furtardew.EditorTools;
using Furtardew.Factions;
using Furtardew.Farming;
using Furtardew.Items;
using Furtardew.Stealth;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Tests
{
    /// <summary>Deterministic RNG: returns queued values in order and validates them against the requested range.</summary>
    internal sealed class FixedRandom : IRandomSource
    {
        private readonly Queue<int> _values;

        public FixedRandom(params int[] values)
        {
            _values = new Queue<int>(values);
        }

        public int Remaining => _values.Count;

        public void Enqueue(params int[] values)
        {
            for (int i = 0; i < values.Length; i++) _values.Enqueue(values[i]);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (_values.Count == 0) throw new InvalidOperationException("FixedRandom exhausted.");
            int value = _values.Dequeue();
            if (value < minInclusive || value >= maxExclusive)
                throw new ArgumentOutOfRangeException(nameof(value), $"{value} not in [{minInclusive},{maxExclusive}).");
            return value;
        }

        public float Value01() => 0f;
    }

    internal static class TestData
    {
        public static T So<T>() where T : ScriptableObject => ScriptableObject.CreateInstance<T>();

        public static T Identified<T>(string id) where T : IdentifiedSO => So<T>().Set("_id", id).Set("_displayName", id);

        public static ItemDataSO Item(string id, int maxStack = 20, bool contraband = false, int scent = 0, int conceal = 0) =>
            Identified<ItemDataSO>(id)
                .Set("_maxStack", maxStack)
                .Set("_isContraband", contraband)
                .Set("_scent", scent)
                .Set("_concealPower", conceal);

        public static DayPhaseSO Phase(DayPhaseType type, int hour, ActivityFlags allowed = ActivityFlags.None,
            SurveillanceLevel surveillance = SurveillanceLevel.Normal) =>
            Identified<DayPhaseSO>(type.ToString())
                .Set("_phaseType", type)
                .Set("_startHour", hour)
                .Set("_startMinute", 0)
                .Set("_allowedActivities", allowed)
                .Set("_surveillance", surveillance);

        /// <summary>06 Reveille, 07 FarmLabor, 19 SelfCriticism, 23 Night; pass out at 04:00.</summary>
        public static DailyScheduleSO Schedule()
        {
            DailyScheduleSO schedule = So<DailyScheduleSO>();
            schedule.EditorSetup(new List<DayPhaseSO>
            {
                Phase(DayPhaseType.Reveille, 6),
                Phase(DayPhaseType.FarmLabor, 7, ActivityFlags.Farming),
                Phase(DayPhaseType.SelfCriticism, 19, ActivityFlags.None, SurveillanceLevel.Lockdown),
                Phase(DayPhaseType.Night, 23, ActivityFlags.Sneak),
            }, 4);
            return schedule;
        }

        public static SurvivalConfigSO SurvivalConfig() => So<SurvivalConfigSO>();

        public static SkillCheckDefinitionSO Check(string id, AttributeType attribute, int dc) =>
            Identified<SkillCheckDefinitionSO>(id).Set("_attribute", attribute).Set("_difficulty", dc);

        public static CropDataSO Crop(string id, ItemDataSO seed, ItemDataSO harvest, int[] stages, SeasonMask seasons,
            int yieldMin = 1, int yieldMax = 1, int regrow = 0, bool quota = false) =>
            Identified<CropDataSO>(id)
                .Set("_seedItem", seed)
                .Set("_harvestItem", harvest)
                .Set("_stageDays", stages)
                .Set("_seasons", seasons)
                .Set("_yieldMin", yieldMin)
                .Set("_yieldMax", yieldMax)
                .Set("_regrowDays", regrow)
                .Set("_isQuotaCrop", quota);

        public static CropDatabaseSO CropDb(params CropDataSO[] crops)
        {
            CropDatabaseSO db = So<CropDatabaseSO>();
            db.EditorSetEntries(crops);
            return db;
        }

        public static ItemDatabaseSO ItemDb(params ItemDataSO[] items)
        {
            ItemDatabaseSO db = So<ItemDatabaseSO>();
            db.EditorSetEntries(items);
            return db;
        }

        public static FactionConfigSO FactionConfig() => So<FactionConfigSO>();

        public static InspectionConfigSO InspectionConfig(SkillCheckDefinitionSO concealCheck) =>
            So<InspectionConfigSO>().Set("_concealCheck", concealCheck);

        public static FarmingConfigSO FarmingConfig(SkillCheckDefinitionSO skimCheck) =>
            So<FarmingConfigSO>().Set("_skimCheck", skimCheck);
    }

    internal sealed class MemoryStorage : ISaveStorage
    {
        private readonly Dictionary<string, string> _slots = new Dictionary<string, string>();

        public bool Exists(string slot) => _slots.ContainsKey(slot);
        public void Write(string slot, string content) => _slots[slot] = content;
        public string Read(string slot) => _slots[slot];
        public void Delete(string slot) => _slots.Remove(slot);
    }

    internal sealed class FlatModifier : ISkillModifierSource
    {
        private readonly string _label;
        private readonly int _value;

        public FlatModifier(string label, int value)
        {
            _label = label;
            _value = value;
        }

        public void CollectModifiers(in SkillCheckRequest request, List<SkillModifier> results) =>
            results.Add(new SkillModifier(_label, _value));
    }
}
