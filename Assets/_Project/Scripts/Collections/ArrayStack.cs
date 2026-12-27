using System;

namespace Game.Collections
{
    public sealed class ArrayStack<T>
    {
        private const int GrowthFactor = 2;

        private T[] _items;
        private int _count;

        public ArrayStack(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
        }

        public int Count => _count;

        public void Push(T item)
        {
            if (_count == _items.Length)
                Grow();
            _items[_count] = item;
            _count++;
        }

        public bool TryPop(out T item)
        {
            if (_count == 0)
            {
                item = default;
                return false;
            }
            _count--;
            item = _items[_count];
            _items[_count] = default;
            return true;
        }

        public void Clear()
        {
            Array.Clear(_items, 0, _count);
            _count = 0;
        }

        private void Grow()
        {
            T[] larger = new T[_items.Length * GrowthFactor];
            Array.Copy(_items, larger, _count);
            _items = larger;
        }
    }
}
