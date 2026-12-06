using System;
using Furtardew.Items;
using UnityEngine;

namespace Furtardew.Factions
{
    /// <summary>Privileges unlocked by faction affinity tiers.</summary>
    [Flags]
    public enum FactionPerk
    {
        None = 0,
        ExtortionImmunity = 1 << 0,     // 붉은 엄니: 내무반 갈취 면역
        PrimeFarmPlot = 1 << 1,         // 붉은 엄니: 우량 부업밭 독점권
        BlackMarketAccess = 1 << 2,     // 밤안개: 남한산 밀수품 구매
        InspectionForewarning = 1 << 3, // 밤안개: 검열 일정 사전 스포일러
        RecordErasure = 1 << 4,         // 잿빛 펜촉: 영창 기록 말소
        NightPass = 1 << 5,             // 잿빛 펜촉: 야간 통행증
        TransferOrderForgery = 1 << 6,  // 잿빛 펜촉: 파견 명령서 위조
        CoupSupport = 1 << 7,           // 엔딩 루트 해금 플래그들
        SmugglerBoat = 1 << 8,
        CentralPartyTransfer = 1 << 9,
    }

    [Serializable]
    public struct FactionTier
    {
        [Tooltip("Minimum affinity to reach this tier.")]
        public int Threshold;
        public string Title;
        public FactionPerk Perks;
    }

    [Serializable]
    public struct GiftPreference
    {
        public ItemDataSO Item;
        [Tooltip("Affinity per item. Negative = insult.")]
        public int Affinity;
    }

    public enum TributeFailure
    {
        None = 0,
        NotHeld = 1,
        PhaseForbidden = 2,
        Refused = 3,
    }

    [Serializable]
    public struct AffinityChange
    {
        public string FactionId;
        public int Previous;
        public int Current;
        public int TierIndex;

        public AffinityChange(string factionId, int previous, int current, int tierIndex)
        {
            FactionId = factionId;
            Previous = previous;
            Current = current;
            TierIndex = tierIndex;
        }
    }
}
