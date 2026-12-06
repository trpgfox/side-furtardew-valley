namespace Furtardew.Factions
{
    /// <summary>Read-only perk lookup so other systems depend on the question, not on FactionManager.</summary>
    public interface IPerkQuery
    {
        bool HasPerk(FactionPerk perk);
    }
}
