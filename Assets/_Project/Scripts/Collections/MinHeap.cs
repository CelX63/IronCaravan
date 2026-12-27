using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public sealed class MinHeap<TItem, TPriority> where TPriority : IComparable<TPriority>
    {
        private const int GrowthFactor = 2;

        private readonly Dictionary<TItem, int> _places;
        private HeapEntry<TItem, TPriority>[] _entries;
        private long _nextArrival;

        public MinHeap(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            _entries = new HeapEntry<TItem, TPriority>[capacity];
            _places = new Dictionary<TItem, int>(capacity);
        }

        public int Count { get; private set; }

        public TItem this[int place]
        {
            get
            {
                CheckPlace(place);
                return _entries[place].Item;
            }
        }

        public void Push(TItem item, TPriority priority)
        {
            _places.Add(item, Count);
            if (Count == _entries.Length)
                Array.Resize(ref _entries, Count * GrowthFactor);
            _entries[Count] = new HeapEntry<TItem, TPriority>(item, priority, _nextArrival++);
            Count++;
            MoveUp(Count - 1);
        }

        public TItem Pop()
        {
            if (Count == 0)
                throw new InvalidOperationException("The heap is empty.");
            TItem item = _entries[0].Item;
            _places.Remove(item);
            Count--;
            HeapEntry<TItem, TPriority> last = _entries[Count];
            _entries[Count] = default;
            if (Count > 0)
            {
                Put(last, 0);
                MoveDown(0);
            }
            return item;
        }

        public bool TryPeek(out TItem item, out TPriority priority)
        {
            item = _entries[0].Item;
            priority = _entries[0].Priority;
            return Count > 0;
        }

        public bool TryUpdatePriority(TItem item, TPriority priority)
        {
            if (!_places.TryGetValue(item, out int place))
                return false;
            _entries[place] = new HeapEntry<TItem, TPriority>(item, priority, _entries[place].Arrival);
            MoveUp(place);
            MoveDown(_places[item]);
            return true;
        }

        public int CountAhead(int place)
        {
            CheckPlace(place);
            int ahead = 0;
            for (int i = 0; i < Count; i++)
                if (_entries[i].IsBefore(_entries[place]))
                    ahead++;
            return ahead;
        }

        public void Clear()
        {
            Array.Clear(_entries, 0, Count);
            _places.Clear();
            Count = 0;
        }

        private void MoveUp(int place)
        {
            HeapEntry<TItem, TPriority> entry = _entries[place];
            while (place > 0 && entry.IsBefore(_entries[(place - 1) / 2]))
            {
                int parent = (place - 1) / 2;
                Put(_entries[parent], place);
                place = parent;
            }
            Put(entry, place);
        }

        private void MoveDown(int place)
        {
            HeapEntry<TItem, TPriority> entry = _entries[place];
            for (int child = FirstChild(place); child < Count; child = FirstChild(place))
            {
                if (!_entries[child].IsBefore(entry))
                    break;
                Put(_entries[child], place);
                place = child;
            }
            Put(entry, place);
        }

        private int FirstChild(int place)
        {
            int left = place * 2 + 1;
            int right = left + 1;
            return right < Count && _entries[right].IsBefore(_entries[left]) ? right : left;
        }

        private void Put(HeapEntry<TItem, TPriority> entry, int place)
        {
            _entries[place] = entry;
            _places[entry.Item] = place;
        }

        private void CheckPlace(int place)
        {
            if (place < 0 || place >= Count)
                throw new ArgumentOutOfRangeException(nameof(place));
        }
    }
}
