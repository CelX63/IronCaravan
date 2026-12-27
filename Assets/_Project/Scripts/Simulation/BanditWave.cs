using System;

namespace Game.Simulation
{
    public readonly struct BanditWave
    {
        public BanditWave(int banditCount, float firstArrival, float repeatInterval, float spawnInterval)
        {
            if (banditCount < 1)
                throw new ArgumentOutOfRangeException(nameof(banditCount));
            if (!(repeatInterval > 0f))
                throw new ArgumentOutOfRangeException(nameof(repeatInterval));
            BanditCount = banditCount;
            FirstArrival = firstArrival;
            RepeatInterval = repeatInterval;
            SpawnInterval = spawnInterval;
        }

        public int BanditCount { get; }
        public float FirstArrival { get; }
        public float RepeatInterval { get; }
        public float SpawnInterval { get; }
    }
}
