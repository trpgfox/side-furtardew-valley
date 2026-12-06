using System.Collections.Generic;
using Furtardew.Core;
using Furtardew.Items;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Factions
{
    /// <summary>One of the three underground barracks factions (붉은 엄니파 / 밤안개 상단 / 잿빛 펜촉회).</summary>
    [CreateAssetMenu(menuName = "Furtardew/Factions/Faction", fileName = "FACTION_")]
    public sealed class FactionDataSO : IdentifiedSO
    {
        [SerializeField, TextArea] private string _description;
        [SerializeField] private Sprite _emblem;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private List<SpeciesDataSO> _memberSpecies = new List<SpeciesDataSO>();
        [SerializeField] private List<GiftPreference> _giftPreferences = new List<GiftPreference>();
        [Tooltip("Affinity for any tribute not listed in preferences.")]
        [SerializeField] private int _defaultGiftAffinity = 1;
        [Tooltip("Ascending thresholds.")]
        [SerializeField] private List<FactionTier> _tiers = new List<FactionTier>();
        [SerializeField] private List<FactionDataSO> _rivals = new List<FactionDataSO>();
        [SerializeField] private string _endingRouteId;
        [SerializeField, TextArea] private string _endingSummary;

        public string Description => _description;
        public Sprite Emblem => _emblem;
        public Color Color => _color;
        public IReadOnlyList<SpeciesDataSO> MemberSpecies => _memberSpecies;
        public IReadOnlyList<GiftPreference> GiftPreferences => _giftPreferences;
        public IReadOnlyList<FactionTier> Tiers => _tiers;
        public IReadOnlyList<FactionDataSO> Rivals => _rivals;
        public string EndingRouteId => _endingRouteId;
        public string EndingSummary => _endingSummary;

        public int GetGiftAffinity(ItemDataSO item)
        {
            for (int i = 0; i < _giftPreferences.Count; i++)
            {
                if (_giftPreferences[i].Item == item)
                {
                    return _giftPreferences[i].Affinity;
                }
            }
            return _defaultGiftAffinity;
        }

        /// <summary>Highest tier index reached at <paramref name="affinity"/>, or -1.</summary>
        public int GetTierIndex(int affinity)
        {
            int index = -1;
            for (int i = 0; i < _tiers.Count; i++)
            {
                if (affinity >= _tiers[i].Threshold)
                {
                    index = i;
                }
            }
            return index;
        }

        /// <summary>Union of perks of every tier reached at <paramref name="affinity"/>.</summary>
        public FactionPerk GetPerks(int affinity)
        {
            FactionPerk perks = FactionPerk.None;
            for (int i = 0; i < _tiers.Count; i++)
            {
                if (affinity >= _tiers[i].Threshold)
                {
                    perks |= _tiers[i].Perks;
                }
            }
            return perks;
        }
    }
}
