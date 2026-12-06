using Furtardew.Core;
using Furtardew.Survival;
using UnityEngine;

namespace Furtardew.Factions
{
    [CreateAssetMenu(menuName = "Furtardew/Factions/NPC", fileName = "NPC_")]
    public sealed class NpcDataSO : IdentifiedSO
    {
        [SerializeField] private SpeciesDataSO _species;
        [SerializeField] private FactionDataSO _faction;
        [SerializeField] private NpcScheduleSO _schedule;
        [SerializeField] private Sprite _portrait;
        [SerializeField] private bool _isOfficer;
        [SerializeField, TextArea] private string _bio;

        public SpeciesDataSO Species => _species;
        public FactionDataSO Faction => _faction;
        public NpcScheduleSO Schedule => _schedule;
        public Sprite Portrait => _portrait;
        public bool IsOfficer => _isOfficer;
        public string Bio => _bio;
    }
}
