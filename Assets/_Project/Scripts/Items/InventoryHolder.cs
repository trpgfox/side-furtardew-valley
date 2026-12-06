using System.Collections.Generic;
using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Items
{
    /// <summary>Scene component that owns one <see cref="Inventory"/> (player pockets, locker, stash).</summary>
    public sealed class InventoryHolder : MonoBehaviour, ISaveable
    {
        [Tooltip("Unique, stable save key, e.g. 'items.pockets', 'items.locker'.")]
        [SerializeField] private string _saveKey = "items.pockets";
        [SerializeField] private string _displayName = "주머니";
        [SerializeField, Min(1)] private int _slotCount = 12;
        [SerializeField] private ItemDatabaseSO _database;
        [SerializeField] private List<ItemStack> _startingItems = new List<ItemStack>();

        private Inventory _inventory;

        public Inventory Inventory => _inventory ??= CreateInventory();
        public string DisplayName => _displayName;
        public ItemDatabaseSO Database => _database;
        public string SaveKey => _saveKey;

        private void Awake() => _ = Inventory;

        public string CaptureState() => JsonUtility.ToJson(Inventory.Capture());

        public void RestoreState(string json) => Inventory.Restore(JsonUtility.FromJson<InventorySaveData>(json), _database);

        private Inventory CreateInventory()
        {
            var inventory = new Inventory(_slotCount);
            for (int i = 0; i < _startingItems.Count; i++)
            {
                if (!_startingItems[i].IsEmpty)
                {
                    inventory.Add(_startingItems[i].Item, _startingItems[i].Count);
                }
            }
            return inventory;
        }
    }
}
