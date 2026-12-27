using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class Caravan
    {
        private readonly float _trackLength;
        private readonly float _spacing;
        private readonly float _friction;

        public Caravan(float trackLength, float spacing, float friction, int longestTrain = int.MaxValue)
        {
            if (!(spacing > 0f))
                throw new ArgumentOutOfRangeException(nameof(spacing));
            _trackLength = trackLength;
            _spacing = spacing;
            _friction = friction;
            Capacity = Math.Min((int)(trackLength / spacing), longestTrain);
        }

        public TrainChain Train { get; } = new();
        public TrainChain Detached { get; } = new();
        public float Speed { get; internal set; }
        public float DetachedSpeed { get; internal set; }
        public bool IsBlocked { get; private set; }
        public bool IsBroken => Detached.Count > 0;
        public int Capacity { get; }
        public bool HasRoom => Train.Count + Detached.Count < Capacity;

        public bool TryCut(int wagonsKept)
        {
            if (IsBroken || wagonsKept < 0 || wagonsKept >= Train.Count - 1)
                return false;
            Train.MoveCoupling(Detached, wagonsKept + 1);
            DetachedSpeed = Speed;
            return true;
        }

        public void Advance(float locomotiveDistance, float speed, float deltaTime)
        {
            Speed = speed;
            Train.Head.Value.Distance = locomotiveDistance;
            Train.Follow(_spacing);
            IsBlocked = false;
            if (!IsBroken)
                return;
            RollDetached(deltaTime);
            if (IsTouchingFromBehind())
                Recouple();
            else if (IsTouchingFromAhead())
                StopBehindDetached();
        }

        private void RollDetached(float deltaTime)
        {
            float slowdown = _friction * deltaTime;
            DetachedSpeed = Math.Abs(DetachedSpeed) <= slowdown ? 0f : DetachedSpeed - Math.Sign(DetachedSpeed) * slowdown;
            ref WagonState first = ref Detached.Head.Value;
            first.Distance = Wrap(first.Distance + DetachedSpeed * deltaTime);
            Detached.Follow(_spacing);
        }

        private bool IsTouchingFromBehind() =>
            Speed < DetachedSpeed && Wrap(Train.Tail.Value.Distance - Detached.Head.Value.Distance) <= _spacing;

        private bool IsTouchingFromAhead() =>
            Speed > DetachedSpeed && Wrap(Detached.Tail.Value.Distance - Train.Head.Value.Distance) <= _spacing;

        private void Recouple()
        {
            Train.Couple(Detached);
            Train.Follow(_spacing);
            DetachedSpeed = 0f;
        }

        private void StopBehindDetached()
        {
            Train.Head.Value.Distance = Wrap(Detached.Tail.Value.Distance - _spacing);
            Train.Follow(_spacing);
            Speed = 0f;
            DetachedSpeed = 0f;
            IsBlocked = true;
        }

        private float Wrap(float distance) => distance - MathF.Floor(distance / _trackLength) * _trackLength;
    }
}
