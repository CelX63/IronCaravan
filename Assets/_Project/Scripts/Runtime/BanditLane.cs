using UnityEngine;

namespace Game.Runtime
{
    public sealed class BanditLane
    {
        private readonly float _offset;
        private TrainFollowView _train;
        private Vector3 _trackCenter;
        private float _distance;

        public BanditLane(float offset) => _offset = offset;

        public Vector3 Position => _train.PlaceBeside(_distance, _trackCenter, _offset);

        public void RunBeside(TrainFollowView train, Vector3 trackCenter)
        {
            _train = train;
            _trackCenter = trackCenter;
        }

        public void Enter(float distance) => _distance = distance;

        public void Follow(float targetDistance, float maxStep) =>
            _distance += Mathf.Clamp(GapBetween(_distance, targetDistance), -maxStep, maxStep);

        public Vector3 HideoutFrom(Vector3 position, float hideoutDistance)
        {
            Vector3 outward = position - _trackCenter;
            outward.y = 0f;
            return position + outward.normalized * hideoutDistance;
        }

        private float GapBetween(float from, float to)
        {
            float halfTrack = _train.TrackLength / 2f;
            return Mathf.Repeat(to - from + halfTrack, _train.TrackLength) - halfTrack;
        }
    }
}
