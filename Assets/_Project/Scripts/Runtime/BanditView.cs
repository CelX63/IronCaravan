using UnityEngine;

namespace Game.Runtime
{
    [RequireComponent(typeof(BanditAim), typeof(HorseView))]
    public sealed class BanditView : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float rideDistance = 1.8f;
        [SerializeField, Min(0f)] private float aimRange = 2.3f;
        [SerializeField, Min(0f)] private float hideoutDistance = 16f;
        [SerializeField, Min(0f)] private float laneTolerance = 0.3f;
        [SerializeField, Min(0f)] private float turnSpeed = 360f;

        private Transform _transform;
        private BanditAim _aim;
        private HorseView _horse;
        private TrainFollowView _train;
        private BanditLane _lane;
        private WaveDefinition _wave;
        private Vector3 _hideout;
        private int _couplingIndex;
        private float _aimedTime;
        private bool _isFleeing;

        public bool HasLeft => _isFleeing && _transform.position == _hideout;

        private void Awake()
        {
            _transform = transform;
            _aim = GetComponent<BanditAim>();
            _horse = GetComponent<HorseView>();
            _lane = new BanditLane(rideDistance);
        }

        public void Enlist(TrainFollowView train, Vector3 trackCenter)
        {
            _train = train;
            _lane.RunBeside(train, trackCenter);
        }

        public void Attack(WaveDefinition wave, int couplingIndex)
        {
            _wave = wave;
            _couplingIndex = couplingIndex;
            _aimedTime = 0f;
            _isFleeing = false;
            _lane.Enter(_train.CouplingAt(couplingIndex).Distance);
            _hideout = _lane.HideoutFrom(_lane.Position, hideoutDistance);
            _transform.position = _hideout;
            _transform.LookAt(_lane.Position);
            _aim.Lower();
        }

        public void Ride(float deltaTime)
        {
            if (!_isFleeing && (_train.Caravan.IsBroken || _couplingIndex >= _train.WagonCount))
                Flee();
            if (_isFleeing)
                RideTo(_hideout, deltaTime);
            else
                Chase(deltaTime);
        }

        private void Chase(float deltaTime)
        {
            Coupling coupling = _train.CouplingAt(_couplingIndex);
            if (Vector3.Distance(_transform.position, _lane.Position) <= laneTolerance)
                _lane.Follow(coupling.Distance, _wave.RideSpeed * deltaTime);
            RideTo(_lane.Position, deltaTime);
            bool isInRange = Vector3.Distance(_transform.position, coupling.Position) <= aimRange;
            if (!isInRange || !_aim.HasClearShot(coupling))
            {
                _aimedTime = 0f;
                _aim.Lower();
                return;
            }
            _aim.PointAt(coupling);
            _aimedTime += deltaTime;
            if (_aimedTime >= _wave.AimTime)
                _train.TryCut(_couplingIndex);
        }

        private void Flee()
        {
            _isFleeing = true;
            _hideout = _lane.HideoutFrom(_transform.position, hideoutDistance);
            _aim.Lower();
        }

        private void RideTo(Vector3 destination, float deltaTime)
        {
            Vector3 position = Vector3.MoveTowards(_transform.position, destination, _wave.RideSpeed * deltaTime);
            Vector3 step = position - _transform.position;
            _transform.position = position;
            _horse.Gallop(step.magnitude);
            if (step != Vector3.zero)
                _transform.rotation = Quaternion.RotateTowards(
                    _transform.rotation, Quaternion.LookRotation(step), turnSpeed * deltaTime);
        }
    }
}
