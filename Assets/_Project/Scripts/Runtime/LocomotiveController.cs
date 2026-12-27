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

        private void Awake() => _splineAnimate = GetComponent<SplineAnimate>();

        private void OnEnable() => moveAction.action.Enable();

        private void Start() => _trackLength = _splineAnimate.Container.CalculateLength();

        private void Update()
        {
            UpdateSpeed();
            MoveAlongTrack();
        }

        private void OnDisable() => moveAction.action.Disable();

        private void UpdateSpeed()
        {
            float throttle = moveAction.action.ReadValue<Vector2>().y;
            _speed = Mathf.MoveTowards(_speed, throttle * maxSpeed, acceleration * Time.deltaTime);
        }

        private void MoveAlongTrack()
        {
            _state.Distance = Mathf.Repeat(_state.Distance + _speed * Time.deltaTime, _trackLength);
            _splineAnimate.NormalizedTime = _state.Distance / _trackLength;
        }
    }
}
