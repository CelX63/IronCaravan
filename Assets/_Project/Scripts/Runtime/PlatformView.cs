using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class PlatformView : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private StationDefinition station;
        [SerializeField] private WagonDefinition wagon;
        [SerializeField] private PassengerView passengerPrefab;
        [SerializeField] private InputActionReference boardAction;

        [Header("Places")]
        [SerializeField] private Transform entrance;
        [SerializeField] private Transform frontOfLine;
        [SerializeField] private Transform wagonDoor;
        [SerializeField, Min(0.1f)] private float placeSpacing = 0.7f;

        private PlatformQueue _queue;
        private ObjectPool<PassengerView> _passengers;
        private float _untilNextArrival;

        public int WaitingCount => _queue.WaitingCount;
        public int BoardedCount { get; private set; }
        public Vector3 EntrancePosition => entrance.position;
        public Vector3 WagonDoorPosition => wagonDoor.position;
        public Quaternion LineRotation => frontOfLine.rotation;

        private bool HasFreeSeat => BoardedCount < wagon.Capacity;
        private bool HasFreePlace => _queue.WaitingCount < station.PlatformCapacity;

        private void Awake()
        {
            int capacity = station.PlatformCapacity * 2;
            _queue = new PlatformQueue(capacity);
            _passengers = new ObjectPool<PassengerView>(passengerPrefab, transform, capacity);
        }

        private void OnEnable()
        {
            boardAction.action.performed += BoardNextPassenger;
            boardAction.action.Enable();
        }

        private void Update()
        {
            _queue.Tick(Time.deltaTime);
            UpdateArrivals();
        }

        private void OnDisable()
        {
            boardAction.action.performed -= BoardNextPassenger;
            boardAction.action.Disable();
        }

        public Vector3 PlaceInLine(int place) =>
            frontOfLine.position - frontOfLine.forward * (place * placeSpacing);

        public void Release(PassengerView passenger) => _passengers.Return(passenger);

        private void UpdateArrivals()
        {
            _untilNextArrival -= Time.deltaTime;
            if (_untilNextArrival > 0f)
                return;
            _untilNextArrival = station.ArrivalInterval;
            if (HasFreePlace)
                WelcomePassenger();
        }

        private void WelcomePassenger()
        {
            PassengerView passenger = _passengers.Get();
            _queue.Arrive(passenger.Passenger, Random.Range(station.ShortestPatience, station.LongestPatience));
            passenger.Enter(this);
        }

        private void BoardNextPassenger(InputAction.CallbackContext _)
        {
            if (HasFreeSeat && _queue.TryBoard(out Passenger _))
                BoardedCount++;
        }
    }
}
