using System;
using UnityEngine;

namespace Furtardew.Items
{
    [Serializable]
    public struct ItemStack
    {
        [SerializeField] private ItemDataSO _item;
        [SerializeField] private int _count;

        public ItemStack(ItemDataSO item, int count)
        {
            _item = item;
            _count = count;
        }

        public static ItemStack Empty => default;

        public ItemDataSO Item => _item;
        public int Count => _count;
        public bool IsEmpty => _item == null || _count <= 0;

        public ItemStack WithCount(int count) => count <= 0 ? Empty : new ItemStack(_item, count);

        public override string ToString() => IsEmpty ? "(empty)" : $"{_item.DisplayName} x{_count}";
    }
}
