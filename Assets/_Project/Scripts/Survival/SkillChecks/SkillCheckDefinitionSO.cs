using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Survival
{
    /// <summary>Designer-authored check (e.g. 빼돌리기, 냄새 은폐, 자물쇠 따기).</summary>
    [CreateAssetMenu(menuName = "Furtardew/Survival/Skill Check", fileName = "CHECK_")]
    public sealed class SkillCheckDefinitionSO : IdentifiedSO
    {
        [SerializeField] private AttributeType _attribute;
        [SerializeField, Range(2, 18)] private int _difficulty = 8;
        [SerializeField, TextArea] private string _successText;
        [SerializeField, TextArea] private string _failureText;

        public AttributeType Attribute => _attribute;
        public int Difficulty => _difficulty;
        public string SuccessText => _successText;
        public string FailureText => _failureText;

        public SkillCheckRequest ToRequest(int difficultyAdjustment = 0) =>
            new SkillCheckRequest(Id, DisplayName, _attribute, _difficulty + difficultyAdjustment);
    }
}
