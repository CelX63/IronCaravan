using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class ExpeditionTrain
    {
        private const int InitialCapacity = 8;

        private ExpeditionWagon[] _wagons = new ExpeditionWagon[InitialCapacity];

        public int WagonCount { get; private set; }
        public int SeatCount { get; private set; }
        public int TravellerCount { get; private set; }
        public float LoadWeight { get; private set; }
        public float LoadCapacity { get; private set; }
        public bool HasFreeSeat => TravellerCount < SeatCount;

        public ExpeditionWagon WagonAt(int index)
        {
            if (index < 0 || index >= WagonCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _wagons[index];
        }

        public void AddWagon(WagonKind kind, int capacity, float mass = 0f)
        {
            if (WagonCount == _wagons.Length)
                Array.Resize(ref _wagons, WagonCount * 2);
            _wagons[WagonCount++] = new ExpeditionWagon { Kind = kind, Capacity = capacity, Mass = mass };
            CountTrain();
        }

        public bool TryBoard(bool isVip)
        {
            if (!TryFindFreeSeat(out int index))
                return false;
            if (isVip)
                _wagons[index].Vips++;
            else
                _wagons[index].Passengers++;
            CountTrain();
            return true;
        }

        public bool TryFindFreeSeat(out int wagon)
        {
            for (wagon = 0; wagon < WagonCount; wagon++)
                if (_wagons[wagon].Travellers < _wagons[wagon].Seats)
                    return true;
            return false;
        }

        public int CountOf(WagonKind kind)
        {
            int count = 0;
            for (int i = 0; i < WagonCount; i++)
                if (_wagons[i].Kind == kind)
                    count++;
            return count;
        }

        public bool Carries(CargoItem item) => FindWagonWith(item) >= 0;

        public bool HasRoomFor(CargoItem item) => FindRoomFor(item) >= 0;

        internal void Load(CargoItem item)
        {
            ref ExpeditionWagon wagon = ref _wagons[FindRoomFor(item)];
            wagon.Goods = wagon.Goods.With(item.Id);
            wagon.Load += item.Weight;
            CountTrain();
        }

        internal void Unload(CargoItem item)
        {
            ref ExpeditionWagon wagon = ref _wagons[FindWagonWith(item)];
            wagon.Goods = wagon.Goods.Without(item.Id);
            wagon.Load -= item.Weight;
            CountTrain();
        }

        public void Keep(RingQueue<int> kept)
        {
            var wagons = new ExpeditionWagon[_wagons.Length];
            int count = 0;
            while (kept.Count > 0)
                wagons[count++] = WagonAt(kept.Dequeue());
            _wagons = wagons;
            WagonCount = count;
            CountTrain();
        }

        public ArrivalReport LetTravellersOff(int fare, int vipMultiplier, int wagonsLost)
        {
            int passengers = 0;
            int vips = 0;
            for (int i = 0; i < WagonCount; i++)
            {
                passengers += _wagons[i].Passengers;
                vips += _wagons[i].Vips;
                _wagons[i].Passengers = 0;
                _wagons[i].Vips = 0;
            }
            CountTrain();
            return new ArrivalReport(passengers, passengers * fare, vips, vips * fare * vipMultiplier, wagonsLost);
        }

        private int FindWagonWith(CargoItem item)
        {
            for (int i = 0; i < WagonCount; i++)
                if (_wagons[i].Goods.Contains(item.Id))
                    return i;
            return -1;
        }

        private int FindRoomFor(CargoItem item)
        {
            for (int i = 0; i < WagonCount; i++)
                if (_wagons[i].LoadCapacity - _wagons[i].Load >= item.Weight)
                    return i;
            return -1;
        }

        private void CountTrain()
        {
            SeatCount = TravellerCount = 0;
            LoadWeight = LoadCapacity = 0f;
            for (int i = 0; i < WagonCount; i++)
            {
                SeatCount += _wagons[i].Seats;
                TravellerCount += _wagons[i].Travellers;
                LoadWeight += _wagons[i].Load;
                LoadCapacity += _wagons[i].LoadCapacity;
            }
        }
    }
}
