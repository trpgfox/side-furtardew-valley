using System;
using System.Collections.Generic;

namespace Furtardew.Core
{
    [Serializable]
    public sealed class SaveEntry
    {
        public string key;
        public string json;
    }

    [Serializable]
    public sealed class SaveFile
    {
        public int version;
        public long savedAtUtcTicks;
        public List<SaveEntry> entries = new List<SaveEntry>();

        public bool TryGet(string key, out string json)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].key == key)
                {
                    json = entries[i].json;
                    return true;
                }
            }
            json = null;
            return false;
        }
    }
}
