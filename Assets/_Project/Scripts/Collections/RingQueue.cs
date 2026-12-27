using System;

namespace Game.Collections
{
    public sealed class RingQueue<T>
    {
        private const int GrowthFactor = 2;

        private T[] _buffer;
        private int _head;
        private int _tail;
        private int _count;

        public RingQueue(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            _buffer = new T[capacity];
        }

        public int Count => _count;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _buffer[(_head + index) % _buffer.Length];
            }
        }

        public void Enqueue(T item)
        {
            if (_count == _buffer.Length)
                Grow();
            _buffer[_tail] = item;
            _tail = (_tail + 1) % _buffer.Length;
            _count++;
        }

        public T Dequeue()
        {
            if (_count == 0)
                throw new InvalidOperationException("The queue is empty.");
            T item = _buffer[_head];
            _buffer[_head] = default;
            _head = (_head + 1) % _buffer.Length;
            _count--;
            return item;
        }

        private void Grow()
        {
            T[] larger = new T[_buffer.Length * GrowthFactor];
            int itemsBeforeWrap = _buffer.Length - _head;
            Array.Copy(_buffer, _head, larger, 0, itemsBeforeWrap);
            Array.Copy(_buffer, 0, larger, itemsBeforeWrap, _head);
            _buffer = larger;
            _head = 0;
            _tail = _count;
        }
    }
}
