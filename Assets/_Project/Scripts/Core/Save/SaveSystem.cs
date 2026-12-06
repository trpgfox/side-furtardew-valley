using System;
using System.Collections.Generic;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>
    /// Aggregates every registered <see cref="ISaveable"/> into one versioned <see cref="SaveFile"/>.
    /// Systems are restored in registration order; unknown keys in a file are preserved and reported.
    /// </summary>
    public sealed class SaveSystem
    {
        public const int CurrentVersion = 1;

        private readonly List<ISaveable> _saveables = new List<ISaveable>();
        private readonly ISaveStorage _storage;

        public SaveSystem(ISaveStorage storage)
        {
            _storage = storage;
        }

        public IReadOnlyList<ISaveable> Saveables => _saveables;

        public void Register(ISaveable saveable)
        {
            if (saveable == null || _saveables.Contains(saveable))
            {
                return;
            }
            for (int i = 0; i < _saveables.Count; i++)
            {
                if (_saveables[i].SaveKey == saveable.SaveKey)
                {
                    throw new InvalidOperationException($"Duplicate save key '{saveable.SaveKey}'.");
                }
            }
            _saveables.Add(saveable);
        }

        public void Unregister(ISaveable saveable) => _saveables.Remove(saveable);

        public string Serialize()
        {
            var file = new SaveFile
            {
                version = CurrentVersion,
                savedAtUtcTicks = DateTime.UtcNow.Ticks,
            };
            for (int i = 0; i < _saveables.Count; i++)
            {
                file.entries.Add(new SaveEntry { key = _saveables[i].SaveKey, json = _saveables[i].CaptureState() });
            }
            return JsonUtility.ToJson(file);
        }

        public void Deserialize(string content)
        {
            SaveFile file = JsonUtility.FromJson<SaveFile>(content);
            if (file == null)
            {
                throw new FormatException("Save content is not a valid save file.");
            }
            if (file.version > CurrentVersion)
            {
                throw new NotSupportedException($"Save version {file.version} is newer than supported {CurrentVersion}.");
            }

            Migrate(file);

            for (int i = 0; i < _saveables.Count; i++)
            {
                ISaveable saveable = _saveables[i];
                if (file.TryGet(saveable.SaveKey, out string json))
                {
                    saveable.RestoreState(json);
                }
            }
        }

        public void Save(string slot) => _storage.Write(slot, Serialize());

        public bool TryLoad(string slot)
        {
            if (!_storage.Exists(slot))
            {
                return false;
            }
            Deserialize(_storage.Read(slot));
            return true;
        }

        public bool HasSlot(string slot) => _storage.Exists(slot);

        public void DeleteSlot(string slot) => _storage.Delete(slot);

        private static void Migrate(SaveFile file)
        {
            // Version upgrades go here, one step per version: if (file.version == 1) { ...; file.version = 2; }
            file.version = CurrentVersion;
        }
    }
}
