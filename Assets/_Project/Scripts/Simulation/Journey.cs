using System;

namespace Game.Simulation
{
    public sealed class Journey
    {
        private readonly StationId[] _stops;
        private readonly int[] _lines;
        private readonly float[] _minutes;

        public Journey(FastestRoute route, RouteMap map)
        {
            if (route.StopCount < 2)
                throw new ArgumentException("A journey needs a destination.", nameof(route));
            _stops = new StationId[route.StopCount];
            _minutes = new float[route.StopCount];
            _lines = new int[route.StopCount - 1];
            _stops[0] = route.StopAt(0);
            for (int i = 0; i < _lines.Length; i++)
            {
                _lines[i] = route.LineAt(i);
                _stops[i + 1] = route.StopAt(i + 1);
                _minutes[i + 1] = _minutes[i] + map.LengthOf(_lines[i]);
            }
        }

        public int StopCount => _stops.Length;
        public int LegCount => _lines.Length;
        public int Leg { get; private set; }
        public float Elapsed { get; private set; }
        public float Duration => _minutes[^1];
        public bool HasArrived => Elapsed >= Duration;
        public StationId Start => _stops[0];
        public StationId Destination => _stops[^1];
        public StationId NextStop => _stops[Leg + 1];
        public int CurrentLine => _lines[Leg];
        public float MinutesToNextStop => _minutes[Leg + 1] - Elapsed;

        public StationId StopAt(int index) => _stops[index];

        public float MinuteAt(int index) => _minutes[index];

        public int LineAt(int leg) => _lines[leg];

        public void MoveTo(float minute)
        {
            Elapsed = Math.Clamp(minute, 0f, Duration);
            while (Leg > 0 && Elapsed < _minutes[Leg])
                Leg--;
            while (Leg < _lines.Length - 1 && Elapsed >= _minutes[Leg + 1])
                Leg++;
        }
    }
}
