using System;

namespace Furtardew.Survival
{
    /// <summary>Character attributes used as skill-check modifiers.</summary>
    public enum AttributeType
    {
        Dexterity = 0,  // 손재주: 빼돌리기, 자물쇠
        Stealth = 1,    // 은신: 잠입, 냄새 은폐
        Persuasion = 2, // 언변: 생활총화, 뇌물
        Might = 3,      // 완력: 노역, 몸싸움
        Senses = 4,     // 감각: 야간 시야, 순찰 감지
    }

    [Serializable]
    public struct AttributeBonus
    {
        public AttributeType Attribute;
        public int Value;

        public AttributeBonus(AttributeType attribute, int value)
        {
            Attribute = attribute;
            Value = value;
        }
    }
}
