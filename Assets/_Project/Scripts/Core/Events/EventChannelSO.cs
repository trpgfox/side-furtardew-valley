using System;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>
    /// ScriptableObject event channel. Gameplay adapters raise, UI/VFX listeners subscribe in OnEnable
    /// and unsubscribe in OnDisable. Concrete channels close the generic type, one class per file.
    /// </summary>
    public abstract class EventChannelSO<T> : ScriptableObject
    {
        [SerializeField, TextArea] private string _description;

        public event Action<T> Raised;

        public void Raise(T value) => Raised?.Invoke(value);
    }
}
