using System;
using Furtardew.Core;
using Furtardew.Items;
using UnityEngine;

namespace Furtardew.Factions
{
    /// <summary>Scene adapter for <see cref="FactionStandings"/>: tribute flow, day reset, save, UI events.</summary>
    public sealed class FactionManager : MonoBehaviour, IDayCycleListener, ISaveable, IPerkQuery
    {
        private const string SaveKeyValue = "factions.standings";

        [SerializeField] private TimeScheduleManager _time;
        [SerializeField] private FactionDatabaseSO _factions;
        [SerializeField] private FactionConfigSO _config;

        [Header("Event Channels (optional)")]
        [SerializeField] private FactionAffinityEventChannelSO _affinityChanged;
        [SerializeField] private StringEventChannelSO _perkUnlocked;

        private FactionStandings _standings;

        public event Action<TributeResult> TributeGiven;

        public FactionStandings Standings => _standings ??= new FactionStandings(_factions.Entries, _config);
        public int DayCycleOrder => DayCycleOrders.Factions;
        public string SaveKey => SaveKeyValue;

        private void OnEnable()
        {
            Standings.AffinityChanged += ForwardAffinity;
            Standings.PerksUnlocked += ForwardPerks;
            if (_time != null) _time.Register(this);
        }

        private void OnDisable()
        {
            Standings.AffinityChanged -= ForwardAffinity;
            Standings.PerksUnlocked -= ForwardPerks;
            if (_time != null) _time.Unregister(this);
        }

        public bool HasPerk(FactionPerk perk) => Standings.HasPerk(perk);

        /// <summary>Hands one item from <paramref name="source"/> to a faction officer.</summary>
        public TributeFailure TryGiveTribute(FactionDataSO faction, Inventory source, ItemDataSO item, out TributeResult result)
        {
            result = default;
            if (_time != null && !_time.CurrentPhase.Allows(ActivityFlags.Tribute))
            {
                return TributeFailure.PhaseForbidden;
            }
            if (faction.GetGiftAffinity(item) < 0)
            {
                return TributeFailure.Refused;
            }
            if (!source.TryRemove(item, 1))
            {
                return TributeFailure.NotHeld;
            }

            result = Standings.ApplyTribute(faction, item);
            if (_time != null) _time.Spend(_config.TributeMinutes);
            TributeGiven?.Invoke(result);
            return TributeFailure.None;
        }

        public void OnDayEnding(in DayEndContext context)
        {
        }

        public void OnDayStarted(GameTime now) => Standings.ResetDailyTributes();

        public string CaptureState() => JsonUtility.ToJson(Standings.Capture());

        public void RestoreState(string json) => Standings.Restore(JsonUtility.FromJson<FactionSaveData>(json));

        private void ForwardAffinity(FactionDataSO faction, AffinityChange change)
        {
            if (_affinityChanged != null) _affinityChanged.Raise(change);
        }

        private void ForwardPerks(FactionDataSO faction, FactionPerk perks)
        {
            if (_perkUnlocked != null) _perkUnlocked.Raise($"{faction.Id}:{perks}");
        }
    }
}
