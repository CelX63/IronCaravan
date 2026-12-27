using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class FastestRoute
    {
        private readonly RouteMap _map;
        private readonly Weather _weather;
        private readonly RoutePlanner _planner;
        private readonly ArrayStack<StationId> _found;
        private readonly StationId[] _stops;
        private readonly int[] _lines;
        private readonly bool[] _hasStation;
        private readonly bool[] _hasLine;

        public FastestRoute(RouteMap map, Weather weather)
        {
            _map = map;
            _weather = weather;
            _planner = new RoutePlanner(map, weather);
            _found = new ArrayStack<StationId>(map.StationCount);
            _stops = new StationId[map.StationCount];
            _lines = new int[map.StationCount];
            _hasStation = new bool[map.StationCount];
            _hasLine = new bool[map.LineCount];
        }

        public bool Exists => StopCount > 0;
        public int StopCount { get; private set; }
        public float Duration { get; private set; }

        public StationId StopAt(int index) => _stops[index];

        public float TimeAt(int index) => _planner.DistanceTo(_stops[index]);

        public int LineAt(int leg) => _lines[leg];

        public bool HasStation(int station) => _hasStation[station];

        public bool HasLine(int line) => _hasLine[line];

        public void Find(StationId start, StationId goal)
        {
            Array.Clear(_hasStation, 0, _hasStation.Length);
            Array.Clear(_hasLine, 0, _hasLine.Length);
            StopCount = 0;
            _planner.TryFindFastest(start, goal, _found, out float duration);
            Duration = duration;
            while (_found.TryPop(out StationId stop))
                AddStop(stop);
        }

        private void AddStop(StationId stop)
        {
            if (StopCount > 0)
            {
                int line = FastestLineBetween(_stops[StopCount - 1], stop);
                _lines[StopCount - 1] = line;
                _hasLine[line] = true;
            }
            _hasStation[stop.Index] = true;
            _stops[StopCount++] = stop;
        }

        private int FastestLineBetween(StationId from, StationId to)
        {
            int line = 0;
            float shortest = float.PositiveInfinity;
            foreach (RouteEdge edge in _map.Edges(from))
            {
                float time = edge.Length * _weather.Factor(edge);
                if (!edge.To.Equals(to) || time >= shortest)
                    continue;
                shortest = time;
                line = edge.Line;
            }
            return line;
        }
    }
}
