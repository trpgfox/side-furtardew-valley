using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Furtardew.Core
{
    /// <summary>
    /// Thin wrapper over <see cref="ObjectPool{T}"/> for prefab components (drops, popups, particles).
    /// Notifies every <see cref="IPoolable"/> on the instance when it is taken or returned.
    /// </summary>
    public sealed class ComponentPool<T> where T : Component
    {
        private const int DefaultCapacity = 16;
        private const int DefaultMaxSize = 256;

        private static readonly List<IPoolable> PoolableBuffer = new List<IPoolable>();

        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly ObjectPool<T> _pool;

        public ComponentPool(T prefab, Transform parent, int defaultCapacity = DefaultCapacity, int maxSize = DefaultMaxSize)
        {
            _prefab = prefab;
            _parent = parent;
            _pool = new ObjectPool<T>(Create, OnGet, OnRelease, OnDestroyItem, true, defaultCapacity, maxSize);
        }

        public int CountActive => _pool.CountActive;
        public int CountInactive => _pool.CountInactive;

        public T Get(Vector3 position)
        {
            T item = _pool.Get();
            item.transform.position = position;
            return item;
        }

        public void Release(T item) => _pool.Release(item);

        public void Clear() => _pool.Clear();

        private T Create()
        {
            T instance = Object.Instantiate(_prefab, _parent);
            instance.gameObject.SetActive(false);
            return instance;
        }

        private static void OnGet(T item)
        {
            item.gameObject.SetActive(true);
            item.GetComponents(PoolableBuffer);
            for (int i = 0; i < PoolableBuffer.Count; i++)
            {
                PoolableBuffer[i].OnTakenFromPool();
            }
        }

        private static void OnRelease(T item)
        {
            item.GetComponents(PoolableBuffer);
            for (int i = 0; i < PoolableBuffer.Count; i++)
            {
                PoolableBuffer[i].OnReturnedToPool();
            }
            item.gameObject.SetActive(false);
        }

        private static void OnDestroyItem(T item)
        {
            if (item != null)
            {
                Object.Destroy(item.gameObject);
            }
        }
    }
}
