using System;
using System.Collections.Generic;
using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Factions
{
    public enum NpcActivity
    {
        Idle = 0,
        Working = 1,
        Patrolling = 2,
        Sleeping = 3,
        Trading = 4,      // 장마당 / 거래 가능
        Inspecting = 5,
    }

    [Serializable]
    public struct NpcScheduleEntry
    {
        public DayPhaseType Phase;
        [Tooltip("Scene waypoint id (resolved by the NPC movement layer).")]
        public string LocationId;
        public NpcActivity Activity;
    }

    [CreateAssetMenu(menuName = "Furtardew/Factions/NPC Schedule", fileName = "NPCSCHED_")]
    public sealed class NpcScheduleSO : ScriptableObject
    {
        [SerializeField] private List<NpcScheduleEntry> _entries = new List<NpcScheduleEntry>();

        public IReadOnlyList<NpcScheduleEntry> Entries => _entries;

        public bool TryGetEntry(DayPhaseType phase, out NpcScheduleEntry entry)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].Phase == phase)
                {
                    entry = _entries[i];
                    return true;
                }
            }
            entry = default;
            return false;
        }
    }
}
