using System;
using UnityEngine;

namespace Furtardew.Core
{
    [CreateAssetMenu(menuName = "Furtardew/Events/Void Event Channel", fileName = "EVT_")]
    public sealed class VoidEventChannelSO : ScriptableObject
    {
        [SerializeField, TextArea] private string _description;

        public event Action Raised;

        public void Raise() => Raised?.Invoke();
    }
}
