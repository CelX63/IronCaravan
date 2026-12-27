using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class WaveSchedule
    {
        private const int InitialLineCapacity = 8;

        private readonly BanditWave[] _waves;
        private readonly EventScheduler<int> _arrivals;
        private readonly RingQueue<int> _line = new(InitialLineCapacity);
        private float _time;
        private float _untilNextBandit;

        public WaveSchedule(params BanditWave[] waves)
        {
            if (waves.Length == 0)
                throw new ArgumentException("At least one wave is needed.", nameof(waves));
            _waves = waves;
            _arrivals = new EventScheduler<int>(waves.Length);
            for (int i = 0; i < waves.Length; i++)
                _arrivals.Schedule(i, waves[i].FirstArrival);
        }

        public int WaitingCount => _line.Count;

        public void Tick(float deltaTime)
        {
            _time += deltaTime;
            _untilNextBandit -= deltaTime;
            while (_arrivals.TryTakeDue(_time, out int wave))
            {
                for (int i = 0; i < _waves[wave].BanditCount; i++)
                    _line.Enqueue(wave);
                _arrivals.Schedule(wave, _time + _waves[wave].RepeatInterval);
            }
        }

        public bool TryTakeBandit(out int wave)
        {
            wave = 0;
            if (_line.Count == 0 || _untilNextBandit > 0f)
                return false;
            wave = _line.Dequeue();
            _untilNextBandit = _waves[wave].SpawnInterval;
            return true;
        }
    }
}
