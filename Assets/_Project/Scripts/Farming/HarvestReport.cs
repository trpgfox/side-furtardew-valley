using Furtardew.Survival;

namespace Furtardew.Farming
{
    public readonly struct HarvestReport
    {
        public readonly FarmActionResult Result;
        public readonly CropDataSO Crop;
        public readonly int Yield;
        public readonly int SubmittedToQuota;
        public readonly int Pocketed;
        public readonly int Overflow;
        public readonly SkillCheckResult SkimCheck;

        public HarvestReport(FarmActionResult result, CropDataSO crop, int yield, int submittedToQuota, int pocketed, int overflow, SkillCheckResult skimCheck)
        {
            Result = result;
            Crop = crop;
            Yield = yield;
            SubmittedToQuota = submittedToQuota;
            Pocketed = pocketed;
            Overflow = overflow;
            SkimCheck = skimCheck;
        }

        public static HarvestReport Failed(FarmActionResult result) => new HarvestReport(result, null, 0, 0, 0, 0, null);
    }
}
