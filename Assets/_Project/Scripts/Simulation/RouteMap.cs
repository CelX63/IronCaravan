using System;

namespace Game.Simulation
{
    public sealed class RouteMap
    {
        internal const int NoEdge = -1;

        private readonly int[] _firstEdge;
        private readonly RouteEdge[] _edges;
        private readonly int[] _nextEdge;
        private int _edgeCount;

        public RouteMap(int stationCount, int lineCapacity)
        {
            if (stationCount < 1)
                throw new ArgumentOutOfRangeException(nameof(stationCount));
            if (lineCapacity < 0)
                throw new ArgumentOutOfRangeException(nameof(lineCapacity));
            _firstEdge = new int[stationCount];
            Array.Fill(_firstEdge, NoEdge);
            _edges = new RouteEdge[lineCapacity * 2];
            _nextEdge = new int[lineCapacity * 2];
        }

        public int StationCount => _firstEdge.Length;
        public int LineCount => _edgeCount / 2;

        public int Connect(StationId a, StationId b, float length)
        {
            if (!(length > 0f))
                throw new ArgumentOutOfRangeException(nameof(length));
            if (_edgeCount == _edges.Length)
                throw new InvalidOperationException("The map has no room for another line.");
            CheckStation(a);
            CheckStation(b);
            int line = LineCount;
            AddEdge(a, new RouteEdge(b, length, line));
            AddEdge(b, new RouteEdge(a, length, line));
            return line;
        }

        public float LengthOf(int line)
        {
            if (line < 0 || line >= LineCount)
                throw new ArgumentOutOfRangeException(nameof(line));
            return _edges[line * 2].Length;
        }

        public RouteEdges Edges(StationId station) => new(_edges, _nextEdge, _firstEdge[station.Index]);

        private void AddEdge(StationId from, RouteEdge edge)
        {
            _edges[_edgeCount] = edge;
            _nextEdge[_edgeCount] = _firstEdge[from.Index];
            _firstEdge[from.Index] = _edgeCount;
            _edgeCount++;
        }

        private void CheckStation(StationId station)
        {
            if (station.Index < 0 || station.Index >= StationCount)
                throw new ArgumentOutOfRangeException(nameof(station));
        }
    }
}
