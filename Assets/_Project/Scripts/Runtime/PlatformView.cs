using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class PlatformView : MonoBehaviour
    {
        private const int VipPoolCapacity = 2;

        [Header("Data")]
        [SerializeField] private StationDefinition station;
        [SerializeField] private PassengerView passengerPrefab;
        [SerializeField] private PassengerView vipPrefab;

        [Header("Places")]
        [SerializeField] private Transform entrance;
        [SerializeField] private Transform frontOfLine;
        [SerializeField] private Transform wagonDoor;
        [SerializeField, Min(0.1f)] private float placeSpacing = 0.7f;

        private PlatformQueue _queue;
        private ObjectPool<PassengerView> _passengers;
        private ObjectPool<PassengerView> _vips;
        private float _untilNextArrival;
        private float _untilNextVip;

        public int WaitingCount => _queue.WaitingCount;
        public Vector3 EntrancePosition => entrance.position;
        public Vector3 WagonDoorPosition => wagonDoor.position;
        public Quaternion LineRotation => frontOfLine.rotation;

        private bool HasFreePlace => _queue.WaitingCount < station.PlatformCapacity;

        private void Awake()
        {
            int capacity = station.PlatformCapacity * 2;
            _queue = new PlatformQueue(capacity);
            _passengers = new ObjectPool<PassengerView>(passengerPrefab, transform, capacity);
            _vips = new ObjectPool<PassengerView>(vipPrefab, transform, VipPoolCapacity);
            _untilNextVip = station.FirstVipArrival;
        }

        private void Update()
        {
            _queue.Tick(Time.deltaTime);
            UpdateArrivals();
            UpdateVipArrivals();
        }

        public bool TryBoard(out Passenger passenger) => _queue.TryBoard(out passenger);

        public Vector3 PlaceInLine(int place) =>
            frontOfLine.position - frontOfLine.forward * (place * placeSpacing);

        public void Release(PassengerView passenger)
        {
            ObjectPool<PassengerView> pool = passenger.Passenger.IsVip ? _vips : _passengers;
            pool.Return(passenger);
        }

        private void UpdateArrivals()
        {
            _untilNextArrival -= Time.deltaTime;
            if (_untilNextArrival > 0f)
                return;
            _untilNextArrival = station.ArrivalInterval;
            if (HasFreePlace)
                WelcomePassenger();
        }

        private void UpdateVipArrivals()
        {
            _untilNextVip -= Time.deltaTime;
            if (_untilNextVip > 0f)
                return;
            _untilNextVip = station.VipInterval;
            PassengerView vip = _vips.Get();
            _queue.ArriveVip(vip.Passenger, station.VipPatience);
            vip.Enter(this);
        }

        private void WelcomePassenger()
        {
            PassengerView passenger = _passengers.Get();
            _queue.Arrive(passenger.Passenger, Random.Range(station.ShortestPatience, station.LongestPatience));
            passenger.Enter(this);
        }
    }
}
