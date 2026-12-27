using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

namespace Game.Runtime
{
    [RequireComponent(typeof(Rigidbody), typeof(SplineAnimate))]
    public sealed class LocomotiveController : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField, Min(0f)] private float maxSpeed = 4f;
        [SerializeField, Min(0f)] private float acceleration = 2f;

        private SplineAnimate _splineAnimate;
        private WagonState _state;
        private float _trackLength;
        private float _speed;

        public float Distance => _state.Distance;
        public float Speed => _speed;
        public bool IsHeld { get; set; }
        public float TravelTimeFactor { get; set; } = 1f;

        private void Awake() => _splineAnimate = GetComponent<SplineAnimate>();

        private void OnEnable() => moveAction.action.Enable();

        private void Start() => _trackLength = _splineAnimate.Container.CalculateLength();

        private void Update()
        {
            if (IsHeld)
                return;
            UpdateSpeed();
            Place(_state.Distance + _speed * Time.deltaTime);
        }

        private void OnDisable() => moveAction.action.Disable();

        public void Restore(float distance, float speed)
        {
            _speed = speed;
            Place(distance);
        }

        private void UpdateSpeed()
        {
            float throttle = moveAction.action.ReadValue<Vector2>().y;
            float targetSpeed = throttle * maxSpeed / TravelTimeFactor;
            _speed = Mathf.MoveTowards(_speed, targetSpeed, acceleration * Time.deltaTime);
        }

        private void Place(float distance)
        {
            _state.Distance = Mathf.Repeat(distance, _trackLength);
            _splineAnimate.NormalizedTime = _state.Distance / _trackLength;
        }
    }
}
