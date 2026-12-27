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

        public void Record(Caravan caravan)
        {
            int attachedCount = caravan.Train.Count;
            int wagonCount = attachedCount + caravan.Detached.Count;
            if (wagonCount > _wagonCapacity)
                throw new ArgumentException("The train is longer than the compass can record.", nameof(caravan));
            int slot = _nextSlot * _wagonCapacity;
            slot = Save(caravan.Train, slot);
            Save(caravan.Detached, slot);
            _snapshots.PushBack(new TrainSnapshot(caravan.Speed, caravan.DetachedSpeed, attachedCount, wagonCount));
            _nextSlot = (_nextSlot + 1) % _snapshots.Capacity;
        }

        public bool TryRewind(Caravan caravan)
        {
            if (!_snapshots.TryPopBack(out TrainSnapshot snapshot))
                return false;
            TrainChain train = caravan.Train;
            TrainChain detached = caravan.Detached;
            if (snapshot.WagonCount != train.Count + detached.Count)
                throw new InvalidOperationException("Wagons were added or removed after the recording.");
            _nextSlot = (_nextSlot - 1 + _snapshots.Capacity) % _snapshots.Capacity;
            if (snapshot.AttachedCount != train.Count)
                train.MoveCoupling(detached, snapshot.AttachedCount);
            int slot = _nextSlot * _wagonCapacity;
            slot = Load(train, slot);
            Load(detached, slot);
            caravan.Speed = snapshot.Speed;
            caravan.DetachedSpeed = snapshot.DetachedSpeed;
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
