namespace Game.Simulation
{
    public readonly struct TrainSnapshot
    {
        public TrainSnapshot(float speed, float detachedSpeed, int attachedCount, int wagonCount)
        {
            Speed = speed;
            DetachedSpeed = detachedSpeed;
            AttachedCount = attachedCount;
            WagonCount = wagonCount;
        }

        public float Speed { get; }
        public float DetachedSpeed { get; }
        public int AttachedCount { get; }
        public int WagonCount { get; }
    }
}
