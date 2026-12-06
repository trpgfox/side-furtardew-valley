using System.Collections.Generic;

namespace Furtardew.Survival
{
    /// <summary>Base attributes + species bonuses as a skill modifier source.</summary>
    public sealed class PlayerAttributes : ISkillModifierSource
    {
        private const string BaseLabel = "기본";

        private readonly SurvivalConfigSO _config;
        private readonly SpeciesDataSO _species;

        public PlayerAttributes(SurvivalConfigSO config, SpeciesDataSO species)
        {
            _config = config;
            _species = species;
        }

        public int Get(AttributeType attribute)
        {
            int value = _config.GetBaseAttribute(attribute);
            if (_species != null)
            {
                value += _species.GetAttributeBonus(attribute);
            }
            return value;
        }

        public void CollectModifiers(in SkillCheckRequest request, List<SkillModifier> results)
        {
            int baseValue = _config.GetBaseAttribute(request.Attribute);
            if (baseValue != 0)
            {
                results.Add(new SkillModifier(BaseLabel, baseValue));
            }
            if (_species == null)
            {
                return;
            }
            int speciesBonus = _species.GetAttributeBonus(request.Attribute);
            if (speciesBonus != 0)
            {
                results.Add(new SkillModifier(_species.DisplayName, speciesBonus));
            }
        }
    }
}
