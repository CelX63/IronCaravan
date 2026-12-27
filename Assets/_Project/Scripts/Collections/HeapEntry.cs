using System;

namespace Game.Collections
{
    internal readonly struct HeapEntry<TItem, TPriority> where TPriority : IComparable<TPriority>
    {
        public HeapEntry(TItem item, TPriority priority, long arrival)
        {
            Item = item;
            Priority = priority;
            Arrival = arrival;
        }

        public TItem Item { get; }
        public TPriority Priority { get; }
        public long Arrival { get; }

        public bool IsBefore(in HeapEntry<TItem, TPriority> other)
        {
            int byPriority = Priority.CompareTo(other.Priority);
            return byPriority != 0 ? byPriority < 0 : Arrival < other.Arrival;
        }
    }
}
