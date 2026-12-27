using Game.Collections;

namespace Game.Simulation
{
    public sealed class EventScheduler<T>
    {
        private readonly MinHeap<T, float> _events;

        public EventScheduler(int capacity) => _events = new MinHeap<T, float>(capacity);

        public int Count => _events.Count;

        public T this[int index] => _events[index];

        public void Schedule(T item, float dueTime) => _events.Push(item, dueTime);

        public int CountAhead(int index) => _events.CountAhead(index);

        public bool TryTakeDue(float now, out T item)
        {
            bool isDue = _events.TryPeek(out item, out float dueTime) && dueTime <= now;
            if (isDue)
                _events.Pop();
            else
                item = default;
            return isDue;
        }

        public bool TryTakeNext(out T item) => TryTakeDue(float.PositiveInfinity, out item);
    }
}
