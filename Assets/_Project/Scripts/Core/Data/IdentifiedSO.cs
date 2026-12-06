using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>
    /// Base class for data assets that need a stable string id (save files, registries, lookups).
    /// The id defaults to the asset name and must never change after content ships.
    /// </summary>
    public abstract class IdentifiedSO : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;

        public string Id => _id;
        public string DisplayName => string.IsNullOrEmpty(_displayName) ? name : _displayName;

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_id))
            {
                _id = name;
            }
        }
#endif
    }
}
