using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    [DefaultExecutionOrder(1)]
    [RequireComponent(typeof(LocomotiveController), typeof(TrainFollowView))]
    public sealed class TimeCompassRecorder : MonoBehaviour
    {
        [SerializeField] private InputActionReference rewindAction;
        [SerializeField, Min(1f)] private float seconds = 10f;

        private LocomotiveController _locomotive;
        private TrainFollowView _train;
        private TimeCompass _compass;

        public float RecordedSeconds => _compass.Count * Time.fixedDeltaTime;

        private void Awake()
        {
            _locomotive = GetComponent<LocomotiveController>();
            _train = GetComponent<TrainFollowView>();
        }

        private void OnEnable()
        {
            rewindAction.action.Enable();
            _train.Rebuilt += ForgetJourney;
        }

        private void Start()
        {
            int recordCount = Mathf.RoundToInt(seconds / Time.fixedDeltaTime);
            _compass = new TimeCompass(recordCount, _train.Caravan.Capacity);
        }

        private void FixedUpdate()
        {
            _locomotive.IsHeld = rewindAction.action.IsPressed();
            if (_locomotive.IsHeld)
                Rewind();
            else
                _compass.Record(_train.Caravan);
        }

        private void OnDisable()
        {
            rewindAction.action.Disable();
            _train.Rebuilt -= ForgetJourney;
            _locomotive.IsHeld = false;
        }

        private void Rewind()
        {
            Caravan caravan = _train.Caravan;
            if (_compass.TryRewind(caravan))
                _locomotive.Restore(caravan.Train.Head.Value.Distance, caravan.Speed);
        }

        private void ForgetJourney() => _compass.Clear();
    }
}
