using System.Collections.Generic;
using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Survival
{
    [CreateAssetMenu(menuName = "Furtardew/Survival/Species", fileName = "SPECIES_")]
    public sealed class SpeciesDataSO : IdentifiedSO
    {
        [SerializeField, TextArea] private string _description;
        [SerializeField] private Sprite _portrait;
        [SerializeField] private SpeciesTrait _traits;
        [SerializeField] private List<AttributeBonus> _attributeBonuses = new List<AttributeBonus>();
        [Tooltip("Extra daily sanity loss per season (Spring, Summer, Autumn, Winter).")]
        [SerializeField] private int[] _seasonalSanityDrain = new int[GameCalendar.SeasonsPerYear];

        public string Description => _description;
        public Sprite Portrait => _portrait;
        public SpeciesTrait Traits => _traits;
        public IReadOnlyList<AttributeBonus> AttributeBonuses => _attributeBonuses;

        public bool HasTrait(SpeciesTrait trait) => (_traits & trait) == trait;

        public int GetAttributeBonus(AttributeType attribute)
        {
            int total = 0;
            for (int i = 0; i < _attributeBonuses.Count; i++)
            {
                if (_attributeBonuses[i].Attribute == attribute)
                {
                    total += _attributeBonuses[i].Value;
                }
            }
            return total;
        }

        public int GetSeasonalSanityDrain(Season season)
        {
            int index = (int)season;
            return _seasonalSanityDrain != null && index < _seasonalSanityDrain.Length ? _seasonalSanityDrain[index] : 0;
        }
    }
}
