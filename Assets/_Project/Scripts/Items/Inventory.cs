using System;
using System.Collections.Generic;
using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Items
{
    /// <summary>
    /// Fixed-size slot container used for pockets (주머니), the locker (관물대) and hidden stashes.
    /// </summary>
    public sealed class Inventory
    {
        private readonly ItemStack[] _slots;

        public Inventory(int slotCount)
        {
            if (slotCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(slotCount));
            }
            _slots = new ItemStack[slotCount];
        }

        public event Action Changed;

        public int SlotCount => _slots.Length;
        public ItemStack this[int index] => _slots[index];

        public bool IsEmpty
        {
            get
            {
                for (int i = 0; i < _slots.Length; i++)
                {
                    if (!_slots[i].IsEmpty) return false;
                }
                return true;
            }
        }

        public int Count(ItemDataSO item)
        {
            int total = 0;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].Item == item && !_slots[i].IsEmpty)
                {
                    total += _slots[i].Count;
                }
            }
            return total;
        }

        public bool Contains(ItemDataSO item, int count = 1) => Count(item) >= count;

        /// <summary>How many of <paramref name="item"/> could still fit.</summary>
        public int GetSpaceFor(ItemDataSO item)
        {
            int space = 0;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].IsEmpty)
                {
                    space += item.MaxStack;
                }
                else if (_slots[i].Item == item)
                {
                    space += item.MaxStack - _slots[i].Count;
                }
            }
            return space;
        }

        public bool CanAdd(ItemDataSO item, int count) => GetSpaceFor(item) >= count;

        /// <summary>Adds as many as fit; existing stacks first, then empty slots.</summary>
        /// <returns>The amount that did not fit.</returns>
        public int Add(ItemDataSO item, int count)
        {
            if (item == null || count <= 0)
            {
                return count;
            }

            int remaining = count;
            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (_slots[i].IsEmpty || _slots[i].Item != item)
                {
                    continue;
                }
                int moved = Mathf.Min(item.MaxStack - _slots[i].Count, remaining);
                if (moved > 0)
                {
                    _slots[i] = new ItemStack(item, _slots[i].Count + moved);
                    remaining -= moved;
                }
            }
            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (!_slots[i].IsEmpty)
                {
                    continue;
                }
                int moved = Mathf.Min(item.MaxStack, remaining);
                _slots[i] = new ItemStack(item, moved);
                remaining -= moved;
            }

            if (remaining != count)
            {
                Changed?.Invoke();
            }
            return remaining;
        }

        /// <summary>Removes exactly <paramref name="count"/> items, or nothing if not enough are held.</summary>
        public bool TryRemove(ItemDataSO item, int count)
        {
            if (item == null || count <= 0 || Count(item) < count)
            {
                return false;
            }

            int remaining = count;
            for (int i = _slots.Length - 1; i >= 0 && remaining > 0; i--)
            {
                if (_slots[i].IsEmpty || _slots[i].Item != item)
                {
                    continue;
                }
                int taken = Mathf.Min(_slots[i].Count, remaining);
                _slots[i] = _slots[i].WithCount(_slots[i].Count - taken);
                remaining -= taken;
            }
            Changed?.Invoke();
            return true;
        }

        /// <summary>Removes every stack matching <paramref name="predicate"/> (confiscation) and reports what was taken.</summary>
        public int RemoveWhere(Predicate<ItemDataSO> predicate, List<ItemStack> removed)
        {
            int total = 0;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].IsEmpty || !predicate(_slots[i].Item))
                {
                    continue;
                }
                removed?.Add(_slots[i]);
                total += _slots[i].Count;
                _slots[i] = ItemStack.Empty;
            }
            if (total > 0)
            {
                Changed?.Invoke();
            }
            return total;
        }

        public void Clear()
        {
            Array.Clear(_slots, 0, _slots.Length);
            Changed?.Invoke();
        }

        public InventorySaveData Capture()
        {
            var data = new InventorySaveData();
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].IsEmpty)
                {
                    continue;
                }
                data.slots.Add(new InventorySlotSaveData { index = i, itemId = _slots[i].Item.Id, count = _slots[i].Count });
            }
            return data;
        }

        public void Restore(InventorySaveData data, RegistrySO<ItemDataSO> database)
        {
            Array.Clear(_slots, 0, _slots.Length);
            for (int i = 0; i < data.slots.Count; i++)
            {
                InventorySlotSaveData slot = data.slots[i];
                if (slot.index < 0 || slot.index >= _slots.Length)
                {
                    Debug.LogWarning($"Inventory restore: slot {slot.index} out of range, dropped.");
                    continue;
                }
                if (!database.TryGet(slot.itemId, out ItemDataSO item))
                {
                    Debug.LogWarning($"Inventory restore: unknown item '{slot.itemId}', dropped.");
                    continue;
                }
                _slots[slot.index] = new ItemStack(item, slot.count);
            }
            Changed?.Invoke();
        }
    }

    [Serializable]
    public sealed class InventorySlotSaveData
    {
        public int index;
        public string itemId;
        public int count;
    }

    [Serializable]
    public sealed class InventorySaveData
    {
        public List<InventorySlotSaveData> slots = new List<InventorySlotSaveData>();
    }
}
