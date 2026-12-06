namespace Furtardew.Farming
{
    public enum FarmZone
    {
        Official = 0,   // 부업밭: 감시 하, 할당량 대상
        Hidden = 1,     // 비밀 경작지: 특용 작물 밀경작
    }

    public enum FarmActionResult
    {
        Ok = 0,
        NotArable = 1,
        NotTilled = 2,
        AlreadyTilled = 3,
        Occupied = 4,
        Empty = 5,
        WrongSeason = 6,
        NotReady = 7,
        Withered = 8,
        AlreadyWatered = 9,
        NotASeed = 10,
        MissingSeed = 11,
        ActivityForbidden = 12,
    }
}
