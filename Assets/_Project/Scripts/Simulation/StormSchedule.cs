using System;

namespace Game.Simulation
{
    public sealed class StormSchedule
    {
        private readonly Weather _weather;
        private readonly Storm[] _storms;
        private readonly bool[] _isBlowing;
        private readonly float[] _nextChange;
        private readonly EventScheduler<int> _changes;
        private float _time;

        public StormSchedule(Weather weather, params Storm[] storms)
        {
            _weather = weather;
            _storms = storms;
            _isBlowing = new bool[storms.Length];
            _nextChange = new float[storms.Length];
            _changes = new EventScheduler<int>(Math.Max(storms.Length, 1));
            for (int i = 0; i < storms.Length; i++)
                ScheduleChange(i, storms[i].FirstStart);
        }

        public bool Tick(float deltaTime)
        {
            _time += deltaTime;
            bool hasChanged = false;
            while (_changes.TryTakeDue(_time, out int storm))
            {
                Change(storm);
                hasChanged = true;
            }
            return hasChanged;
        }

        private void Change(int index)
        {
            Storm storm = _storms[index];
            _isBlowing[index] = !_isBlowing[index];
            float untilNext = _isBlowing[index] ? storm.Duration : storm.RepeatInterval - storm.Duration;
            ScheduleChange(index, _nextChange[index] + untilNext);
            _weather.Slow(storm.Line, StrongestFactorOn(storm.Line));
        }

        private float StrongestFactorOn(int line)
        {
            float strongest = 1f;
            for (int i = 0; i < _storms.Length; i++)
                if (_isBlowing[i] && _storms[i].Line == line)
                    strongest = Math.Max(strongest, _storms[i].Factor);
            return strongest;
        }

        private void ScheduleChange(int storm, float time)
        {
            _nextChange[storm] = time;
            _changes.Schedule(storm, time);
        }
    }
}
