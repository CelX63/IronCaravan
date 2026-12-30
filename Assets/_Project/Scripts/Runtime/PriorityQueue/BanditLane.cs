using UnityEngine;

namespace Game.Runtime
{
    public sealed class BanditLane
    {
        private readonly float _width;
        private TrainFollowView _train;
        private float _offset;
        private float _distance;

        public BanditLane(float width) => _width = width;

        public Vector3 Position => _train.PlaceBeside(_distance, _offset);

        public void RunBeside(TrainFollowView train, bool isOnRight)
        {
            _train = train;
            _offset = isOnRight ? _width : -_width;
        }

        public void Enter(float distance) => _distance = distance;

        public void Follow(float targetDistance, float maxStep) =>
            _distance += Mathf.Clamp(targetDistance - _distance, -maxStep, maxStep);

        public Vector3 HideoutFrom(Vector3 position, float hideoutDistance)
        {
            Vector3 outward = Position - _train.PlaceBeside(_distance, 0f);
            return position + outward.normalized * hideoutDistance;
        }
    }
}
