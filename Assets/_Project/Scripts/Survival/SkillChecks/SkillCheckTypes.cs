using System;
using System.Collections.Generic;

namespace Furtardew.Survival
{
    public enum SkillCheckOutcome
    {
        CriticalFailure = 0, // 1-1: 무조건 실패 + 가중 페널티
        Failure = 1,
        Success = 2,
        CriticalSuccess = 3, // 6-6: 무조건 성공 + 보너스
    }

    /// <summary>One labelled line in the roll breakdown ("손재주 +2", "개다래 장갑 +1").</summary>
    [Serializable]
    public readonly struct SkillModifier
    {
        public readonly string Label;
        public readonly int Value;

        public SkillModifier(string label, int value)
        {
            Label = label;
            Value = value;
        }

        public override string ToString() => $"{Label} {(Value >= 0 ? "+" : string.Empty)}{Value}";
    }

    public readonly struct SkillCheckRequest
    {
        public readonly string CheckId;
        public readonly string DisplayName;
        public readonly AttributeType Attribute;
        public readonly int Difficulty;

        public SkillCheckRequest(string checkId, string displayName, AttributeType attribute, int difficulty)
        {
            CheckId = checkId;
            DisplayName = displayName;
            Attribute = attribute;
            Difficulty = difficulty;
        }

        public SkillCheckRequest WithDifficulty(int difficulty) => new SkillCheckRequest(CheckId, DisplayName, Attribute, difficulty);
    }

    /// <summary>Full, UI-ready record of a resolved 2d6 check.</summary>
    public sealed class SkillCheckResult
    {
        public SkillCheckResult(in SkillCheckRequest request, int die1, int die2, IReadOnlyList<SkillModifier> modifiers, int modifierTotal, SkillCheckOutcome outcome)
        {
            Request = request;
            Die1 = die1;
            Die2 = die2;
            Modifiers = modifiers;
            ModifierTotal = modifierTotal;
            Outcome = outcome;
        }

        public SkillCheckRequest Request { get; }
        public int Die1 { get; }
        public int Die2 { get; }
        public IReadOnlyList<SkillModifier> Modifiers { get; }
        public int ModifierTotal { get; }
        public SkillCheckOutcome Outcome { get; }

        public int DiceTotal => Die1 + Die2;
        public int Total => DiceTotal + ModifierTotal;
        public int Difficulty => Request.Difficulty;
        public int Margin => Total - Difficulty;
        public bool IsSuccess => Outcome >= SkillCheckOutcome.Success;
        public bool IsCritical => Outcome == SkillCheckOutcome.CriticalFailure || Outcome == SkillCheckOutcome.CriticalSuccess;
    }

    /// <summary>Anything that contributes situational modifiers: attributes, species, carried items, perks.</summary>
    public interface ISkillModifierSource
    {
        void CollectModifiers(in SkillCheckRequest request, List<SkillModifier> results);
    }
}
