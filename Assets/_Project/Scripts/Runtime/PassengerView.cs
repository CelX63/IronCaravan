using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class PassengerView : MonoBehaviour
    {
        [SerializeField] private MeshFilter body;
        [SerializeField] private Mesh[] looks;
        [SerializeField, Min(0.1f)] private float walkSpeed = 2.2f;
        [SerializeField, Min(0f)] private float stepHeight = 0.07f;
        [SerializeField, Min(0f)] private float stepsPerMeter = 2f;

        private Transform _transform;
        private Transform _bodyTransform;
        private PlatformView _platform;
        private float _walkedDistance;

        public Passenger Passenger { get; } = new();

        private bool IsBoarding => !Passenger.IsInLine && !Passenger.IsCancelled;

        private void Awake()
        {
            _transform = transform;
            _bodyTransform = body.transform;
        }

        private void Update()
        {
            Vector3 destination = FindDestination();
            if (_transform.position != destination)
                WalkTo(destination);
            else if (Passenger.IsInLine)
                WaitInLine();
            else
                _platform.Release(this);
        }

        public void Enter(PlatformView platform)
        {
            _platform = platform;
            _walkedDistance = 0f;
            _transform.position = platform.EntrancePosition;
            body.sharedMesh = looks[Random.Range(0, looks.Length)];
        }

        private Vector3 FindDestination()
        {
            if (Passenger.IsCancelled)
                return _platform.EntrancePosition;
            return IsBoarding ? _platform.WagonDoorPosition : _platform.PlaceInLine(Passenger.Place);
        }

        private void WalkTo(Vector3 destination)
        {
            Vector3 position = Vector3.MoveTowards(_transform.position, destination, walkSpeed * Time.deltaTime);
            Vector3 step = position - _transform.position;
            _walkedDistance += step.magnitude;
            var heading = new Vector3(step.x, 0f, step.z);
            if (heading != Vector3.zero)
                _transform.rotation = Quaternion.LookRotation(heading);
            _transform.position = position;
            LiftBody(Mathf.Abs(Mathf.Sin(_walkedDistance * stepsPerMeter * Mathf.PI)) * stepHeight);
        }

        private void WaitInLine()
        {
            _transform.rotation = _platform.LineRotation;
            LiftBody(0f);
        }

        private void LiftBody(float height) => _bodyTransform.localPosition = new Vector3(0f, height, 0f);
    }
}
