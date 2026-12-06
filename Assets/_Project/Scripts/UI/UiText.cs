using System.Text;
using Furtardew.Core;
using Furtardew.Survival;

namespace Furtardew.UI
{
    /// <summary>Shared Korean display strings for HUD widgets, so formatting stays consistent across views.</summary>
    public static class UiText
    {
        private static readonly StringBuilder Builder = new StringBuilder(128);

        public static string SeasonName(Season season)
        {
            switch (season)
            {
                case Season.Spring: return "봄";
                case Season.Summer: return "여름";
                case Season.Autumn: return "가을";
                case Season.Winter: return "겨울";
                default: return season.ToString();
            }
        }

        /// <summary>"1년차 봄 3일 07:40"</summary>
        public static string Clock(GameTime time) =>
            $"{time.Year}년차 {SeasonName(time.Season)} {time.DayOfSeason}일 {time.ClockHour:00}:{time.ClockMinute:00}";

        public static string Attribute(AttributeType attribute)
        {
            switch (attribute)
            {
                case AttributeType.Dexterity: return "손재주";
                case AttributeType.Stealth: return "은신";
                case AttributeType.Persuasion: return "언변";
                case AttributeType.Might: return "완력";
                case AttributeType.Senses: return "감각";
                default: return attribute.ToString();
            }
        }

        public static string Outcome(SkillCheckOutcome outcome)
        {
            switch (outcome)
            {
                case SkillCheckOutcome.CriticalSuccess: return "대성공!";
                case SkillCheckOutcome.Success: return "성공";
                case SkillCheckOutcome.Failure: return "실패";
                case SkillCheckOutcome.CriticalFailure: return "대실패!";
                default: return outcome.ToString();
            }
        }

        /// <summary>"[3] + [4] + 기본 +1 + 너구리 +2 = 10 vs DC 8 → 성공"</summary>
        public static string SkillCheckBreakdown(SkillCheckResult result)
        {
            Builder.Clear();
            Builder.Append('[').Append(result.Die1).Append("] + [").Append(result.Die2).Append(']');
            for (int i = 0; i < result.Modifiers.Count; i++)
            {
                Builder.Append(" + ").Append(result.Modifiers[i].ToString());
            }
            Builder.Append(" = ").Append(result.Total)
                .Append(" vs DC ").Append(result.Difficulty)
                .Append(" → ").Append(Outcome(result.Outcome));
            return Builder.ToString();
        }
    }
}
