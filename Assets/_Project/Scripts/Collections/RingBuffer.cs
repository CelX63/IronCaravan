using System;

namespace Game.Collections
{
    public sealed class RingBuffer<T>
    {
        private readonly T[] _items;
        private int _end;

        public RingBuffer(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
        }

        public int Capacity => _items.Length;
        public int Count { get; private set; }

        public void PushBack(in T item)
        {
            _items[_end] = item;
            _end = (_end + 1) % _items.Length;
            if (Count < _items.Length)
                Count++;
        }

        public bool TryPopBack(out T item)
        {
            if (Count == 0)
            {
                item = default;
                return false;
            }
            _end = (_end - 1 + _items.Length) % _items.Length;
            item = _items[_end];
            _items[_end] = default;
            Count--;
            return true;
        }

        public void Clear()
        {
            Array.Clear(_items, 0, _items.Length);
            _end = 0;
            Count = 0;
        }
    }
}
