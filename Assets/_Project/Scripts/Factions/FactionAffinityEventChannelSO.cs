using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Factions
{
    [CreateAssetMenu(menuName = "Furtardew/Events/Faction Affinity Event Channel", fileName = "EVT_")]
    public sealed class FactionAffinityEventChannelSO : EventChannelSO<AffinityChange>
    {
    }
}
