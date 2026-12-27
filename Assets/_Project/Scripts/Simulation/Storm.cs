using System;

namespace Game.Simulation
{
    public readonly struct Storm
    {
        public Storm(int line, float firstStart, float duration, float repeatInterval, float factor)
        {
            if (!(duration > 0f))
                throw new ArgumentOutOfRangeException(nameof(duration));
            if (!(repeatInterval > duration))
                throw new ArgumentOutOfRangeException(nameof(repeatInterval));
            Line = line;
            FirstStart = firstStart;
            Duration = duration;
            RepeatInterval = repeatInterval;
            Factor = factor;
        }

        public int Line { get; }
        public float FirstStart { get; }
        public float Duration { get; }
        public float RepeatInterval { get; }
        public float Factor { get; }
    }
}
