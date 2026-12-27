namespace Game.Simulation
{
    public readonly struct TrainSnapshot
    {
        public TrainSnapshot(float speed, int attachedCount, int wagonCount)
        {
            Speed = speed;
            AttachedCount = attachedCount;
            WagonCount = wagonCount;
        }

        public float Speed { get; }
        public int AttachedCount { get; }
        public int WagonCount { get; }
    }
}
