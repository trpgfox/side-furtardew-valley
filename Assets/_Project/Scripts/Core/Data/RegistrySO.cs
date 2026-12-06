using System.Collections.Generic;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>
    /// Id → asset lookup table. Concrete registries close the generic type (e.g. ItemDatabaseSO).
    /// Used by save/load to resolve ids back into ScriptableObject references.
    /// </summary>
    public abstract class RegistrySO<T> : ScriptableObject where T : IdentifiedSO
    {
        [SerializeField] private List<T> _entries = new List<T>();

        private Dictionary<string, T> _lookup;

        public IReadOnlyList<T> Entries => _entries;

        public bool TryGet(string id, out T entry)
        {
            EnsureLookup();
            if (string.IsNullOrEmpty(id))
            {
                entry = null;
                return false;
            }
            return _lookup.TryGetValue(id, out entry);
        }

        public T Get(string id)
        {
            if (TryGet(id, out T entry))
            {
                return entry;
            }
            throw new KeyNotFoundException($"{name}: no entry with id '{id}'.");
        }

        public void InvalidateLookup() => _lookup = null;

        private void EnsureLookup()
        {
            if (_lookup != null)
            {
                return;
            }

            _lookup = new Dictionary<string, T>(_entries.Count);
            for (int i = 0; i < _entries.Count; i++)
            {
                T entry = _entries[i];
                if (entry == null)
                {
                    continue;
                }
                if (!_lookup.TryAdd(entry.Id, entry))
                {
                    Debug.LogError($"{name}: duplicate id '{entry.Id}' ({entry.name}).", this);
                }
            }
        }

        protected virtual void OnEnable() => _lookup = null;

#if UNITY_EDITOR
        protected virtual void OnValidate() => _lookup = null;

        /// <summary>Editor/test authoring only.</summary>
        public void EditorSetEntries(IEnumerable<T> entries)
        {
            _entries = new List<T>(entries);
            _lookup = null;
        }
#endif
    }
}
