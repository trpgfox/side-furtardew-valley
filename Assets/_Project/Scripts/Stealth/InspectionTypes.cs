using System.Collections.Generic;
using Furtardew.Items;
using Furtardew.Survival;

namespace Furtardew.Stealth
{
    public enum InspectionOutcome
    {
        Clean = 0,       // 금제품 없음
        Concealed = 1,   // 냄새 완전 은폐 → 판정 없이 통과
        Bluffed = 2,     // 판정 성공
        Caught = 3,      // 판정 실패 → 압수 + 영창
        CaughtRedHanded = 4, // 대실패 → 장기 영창
    }

    public readonly struct ScentProfile
    {
        public readonly int RawScent;
        public readonly int Concealment;
        public readonly int ContrabandCount;

        public ScentProfile(int rawScent, int concealment, int contrabandCount)
        {
            RawScent = rawScent;
            Concealment = concealment;
            ContrabandCount = contrabandCount;
        }

        public int NetScent => RawScent > Concealment ? RawScent - Concealment : 0;
        public bool HasContraband => ContrabandCount > 0;
    }

    public sealed class InspectionReport
    {
        public InspectionReport(InspectionOutcome outcome, ScentProfile scent, SkillCheckResult check, List<ItemStack> confiscated, int brigDays)
        {
            Outcome = outcome;
            Scent = scent;
            Check = check;
            Confiscated = confiscated;
            BrigDays = brigDays;
        }

        public InspectionOutcome Outcome { get; }
        public ScentProfile Scent { get; }
        public SkillCheckResult Check { get; }
        public IReadOnlyList<ItemStack> Confiscated { get; }
        public int BrigDays { get; }
        public bool IsCaught => Outcome >= InspectionOutcome.Caught;
    }
}
