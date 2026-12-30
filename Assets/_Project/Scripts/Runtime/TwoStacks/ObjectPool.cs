using Game.Collections;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class ObjectPool<T> where T : Component
    {
        private readonly ArrayStack<T> _idle;
        private readonly T _prefab;
        private readonly Transform _parent;

        public ObjectPool(T prefab, Transform parent, int capacity)
        {
            _prefab = prefab;
            _parent = parent;
            _idle = new ArrayStack<T>(capacity);
            for (int i = 0; i < capacity; i++)
                Return(Create());
        }

        public T Get()
        {
            if (!_idle.TryPop(out T item))
                item = Create();
            item.gameObject.SetActive(true);
            return item;
        }

        public void Return(T item)
        {
            item.gameObject.SetActive(false);
            _idle.Push(item);
        }

        private T Create() => Object.Instantiate(_prefab, _parent);
    }
}
