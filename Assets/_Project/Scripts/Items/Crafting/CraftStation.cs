namespace Furtardew.Items
{
    public enum CraftStation
    {
        Anywhere = 0,
        Workshop = 1,   // 공방
        Kitchen = 2,    // 취사장
        Locker = 3,     // 관물대 (몰래)
    }

    public enum CraftFailureReason
    {
        None = 0,
        MissingIngredients = 1,
        WrongStation = 2,
        NoSpace = 3,
        CheckFailed = 4,
    }
}
