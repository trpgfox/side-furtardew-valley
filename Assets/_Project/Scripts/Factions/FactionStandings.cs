using System;
using System.Collections.Generic;
using Furtardew.Core;
using Furtardew.Items;
using UnityEngine;

namespace Furtardew.Factions
{
    public readonly struct TributeResult
    {
        public readonly FactionDataSO Faction;
        public readonly int Delta;
        public readonly int NewAffinity;
        public readonly FactionPerk UnlockedPerks;

        public TributeResult(FactionDataSO faction, int delta, int newAffinity, FactionPerk unlockedPerks)
        {
            Faction = faction;
            Delta = delta;
            NewAffinity = newAffinity;
            UnlockedPerks = unlockedPerks;
        }
    }

    /// <summary>
    /// Pure affinity model. Tributes have diminishing returns per faction per day, and pleasing one
    /// faction annoys its rivals. Perks are the union of all reached tiers across factions.
    /// </summary>
    public sealed class FactionStandings : IPerkQuery
    {
        private const int PercentBase = 100;

        private readonly List<FactionDataSO> _factions = new List<FactionDataSO>();
        private readonly FactionConfigSO _config;
        private readonly Dictionary<FactionDataSO, int> _affinity = new Dictionary<FactionDataSO, int>();
        private readonly Dictionary<FactionDataSO, int> _tributesToday = new Dictionary<FactionDataSO, int>();
        private FactionPerk _activePerks;

        public FactionStandings(IReadOnlyList<FactionDataSO> factions, FactionConfigSO config)
        {
            _config = config;
            for (int i = 0; i < factions.Count; i++)
            {
                FactionDataSO faction = factions[i];
                if (faction == null || _affinity.ContainsKey(faction))
                {
                    continue;
                }
                _factions.Add(faction);
                _affinity[faction] = config.StartingAffinity;
                _tributesToday[faction] = 0;
            }
            RecomputePerks();
        }

        public event Action<FactionDataSO, AffinityChange> AffinityChanged;
        public event Action<FactionDataSO, FactionPerk> PerksUnlocked;

        public IReadOnlyList<FactionDataSO> Factions => _factions;
        public FactionPerk ActivePerks => _activePerks;

        public int GetAffinity(FactionDataSO faction) => _affinity.TryGetValue(faction, out int value) ? value : 0;

        public int GetTributesToday(FactionDataSO faction) => _tributesToday.TryGetValue(faction, out int value) ? value : 0;

        public bool HasPerk(FactionPerk perk) => (_activePerks & perk) == perk;

        /// <summary>Affinity a tribute would yield right now (UI preview), before rival penalties.</summary>
        public int PreviewTribute(FactionDataSO faction, ItemDataSO item, int count)
        {
            int baseValue = faction.GetGiftAffinity(item) * count;
            if (baseValue <= 0)
            {
                return baseValue;
            }
            int percent = PercentBase;
            int repeats = GetTributesToday(faction);
            for (int i = 0; i < repeats; i++)
            {
                percent = percent * _config.RepeatTributePercent / PercentBase;
            }
            return Mathf.Max(1, baseValue * percent / PercentBase);
        }

        public TributeResult ApplyTribute(FactionDataSO faction, ItemDataSO item, int count = 1)
        {
            int delta = PreviewTribute(faction, item, count);
            _tributesToday[faction] = GetTributesToday(faction) + 1;

            FactionPerk before = _activePerks;
            int applied = Modify(faction, delta);

            if (applied > 0)
            {
                IReadOnlyList<FactionDataSO> rivals = faction.Rivals;
                for (int i = 0; i < rivals.Count; i++)
                {
                    if (rivals[i] != null && _affinity.ContainsKey(rivals[i]))
                    {
                        Modify(rivals[i], -applied * _config.RivalPenaltyPercent / PercentBase);
                    }
                }
            }

            FactionPerk unlocked = _activePerks & ~before;
            return new TributeResult(faction, applied, GetAffinity(faction), unlocked);
        }

        /// <summary>Direct affinity change (events, betrayals). Returns the change actually applied after clamping.</summary>
        public int Modify(FactionDataSO faction, int delta)
        {
            if (delta == 0 || !_affinity.TryGetValue(faction, out int previous))
            {
                return 0;
            }
            int current = Mathf.Clamp(previous + delta, _config.MinAffinity, _config.MaxAffinity);
            if (current == previous)
            {
                return 0;
            }
            _affinity[faction] = current;

            FactionPerk factionBefore = faction.GetPerks(previous);
            FactionPerk factionAfter = faction.GetPerks(current);
            RecomputePerks();

            AffinityChanged?.Invoke(faction, new AffinityChange(faction.Id, previous, current, faction.GetTierIndex(current)));
            FactionPerk newlyUnlocked = factionAfter & ~factionBefore;
            if (newlyUnlocked != FactionPerk.None)
            {
                PerksUnlocked?.Invoke(faction, newlyUnlocked);
            }
            return current - previous;
        }

        public void ResetDailyTributes()
        {
            for (int i = 0; i < _factions.Count; i++)
            {
                _tributesToday[_factions[i]] = 0;
            }
        }

        public FactionSaveData Capture()
        {
            var data = new FactionSaveData();
            for (int i = 0; i < _factions.Count; i++)
            {
                FactionDataSO faction = _factions[i];
                data.entries.Add(new FactionSaveEntry
                {
                    factionId = faction.Id,
                    affinity = _affinity[faction],
                    tributesToday = _tributesToday[faction],
                });
            }
            return data;
        }

        public void Restore(FactionSaveData data)
        {
            for (int i = 0; i < data.entries.Count; i++)
            {
                FactionSaveEntry entry = data.entries[i];
                for (int f = 0; f < _factions.Count; f++)
                {
                    if (_factions[f].Id != entry.factionId)
                    {
                        continue;
                    }
                    _affinity[_factions[f]] = Mathf.Clamp(entry.affinity, _config.MinAffinity, _config.MaxAffinity);
                    _tributesToday[_factions[f]] = entry.tributesToday;
                }
            }
            RecomputePerks();
            for (int f = 0; f < _factions.Count; f++)
            {
                FactionDataSO faction = _factions[f];
                int value = _affinity[faction];
                AffinityChanged?.Invoke(faction, new AffinityChange(faction.Id, value, value, faction.GetTierIndex(value)));
            }
        }

        private void RecomputePerks()
        {
            FactionPerk perks = FactionPerk.None;
            for (int i = 0; i < _factions.Count; i++)
            {
                perks |= _factions[i].GetPerks(_affinity[_factions[i]]);
            }
            _activePerks = perks;
        }
    }

    [Serializable]
    public sealed class FactionSaveEntry
    {
        public string factionId;
        public int affinity;
        public int tributesToday;
    }

    [Serializable]
    public sealed class FactionSaveData
    {
        public List<FactionSaveEntry> entries = new List<FactionSaveEntry>();
    }
}
