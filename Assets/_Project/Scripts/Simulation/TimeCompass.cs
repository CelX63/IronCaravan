using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class TimeCompass
    {
        private readonly RingBuffer<TrainSnapshot> _snapshots;
        private readonly WagonState[] _wagons;
        private readonly int _wagonCapacity;
        private int _nextSlot;

        public TimeCompass(int recordCount, int wagonCapacity)
        {
            if (wagonCapacity < 1)
                throw new ArgumentOutOfRangeException(nameof(wagonCapacity));
            _snapshots = new RingBuffer<TrainSnapshot>(recordCount);
            _wagons = new WagonState[recordCount * wagonCapacity];
            _wagonCapacity = wagonCapacity;
        }

        public int Count => _snapshots.Count;

        public void Record(TrainChain train, TrainChain detached, float speed)
        {
            int wagonCount = train.Count + detached.Count;
            if (wagonCount > _wagonCapacity)
                throw new ArgumentException("The train is longer than the compass can record.", nameof(train));
            int slot = _nextSlot * _wagonCapacity;
            slot = Save(train, slot);
            Save(detached, slot);
            _snapshots.PushBack(new TrainSnapshot(speed, train.Count, wagonCount));
            _nextSlot = (_nextSlot + 1) % _snapshots.Capacity;
        }

        public bool TryRewind(TrainChain train, TrainChain detached, out float speed)
        {
            speed = 0f;
            if (!_snapshots.TryPopBack(out TrainSnapshot snapshot))
                return false;
            if (snapshot.WagonCount != train.Count + detached.Count)
                throw new InvalidOperationException("Wagons were added or removed after the recording.");
            _nextSlot = (_nextSlot - 1 + _snapshots.Capacity) % _snapshots.Capacity;
            if (snapshot.AttachedCount != train.Count)
                train.MoveCoupling(detached, snapshot.AttachedCount);
            int slot = _nextSlot * _wagonCapacity;
            slot = Load(train, slot);
            Load(detached, slot);
            speed = snapshot.Speed;
            return true;
        }

        public void Clear()
        {
            _snapshots.Clear();
            _nextSlot = 0;
        }

        private int Save(TrainChain chain, int slot)
        {
            for (DLNode<WagonState> node = chain.Head; node != null; node = node.Next)
                _wagons[slot++] = node.Value;
            return slot;
        }

        private int Load(TrainChain chain, int slot)
        {
            for (DLNode<WagonState> node = chain.Head; node != null; node = node.Next)
                node.Value = _wagons[slot++];
            return slot;
        }
    }
}
