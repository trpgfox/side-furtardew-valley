using Furtardew.Core;
using Furtardew.Survival;

namespace Furtardew.Factions
{
    /// <summary>Resolves what an NPC is doing this phase, applying species instincts on top of the timetable.</summary>
    public static class NpcAvailability
    {
        public static NpcScheduleEntry Resolve(NpcDataSO npc, DayPhaseType phase, Season season, bool awakenedThisWinter)
        {
            npc.Schedule.TryGetEntry(phase, out NpcScheduleEntry entry);
            SpeciesDataSO species = npc.Species;
            if (species == null)
            {
                return entry;
            }

            if (species.HasTrait(SpeciesTrait.Hibernator) && season == Season.Winter && !awakenedThisWinter)
            {
                entry.Activity = NpcActivity.Sleeping;
                return entry;
            }

            bool isNight = phase == DayPhaseType.Night || phase == DayPhaseType.LightsOut;
            if (species.HasTrait(SpeciesTrait.Nocturnal) && isNight && entry.Activity == NpcActivity.Sleeping)
            {
                entry.Activity = NpcActivity.Trading;
            }
            return entry;
        }
    }
}
