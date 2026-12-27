using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class RoutePlanner
    {
        private const int NoStation = -1;

        private readonly RouteMap _map;
        private readonly Weather _weather;
        private readonly float[] _distances;
        private readonly int[] _previous;
        private readonly MinHeap<StationId, float> _open;
        private readonly MinHeap<StationId, float> _bestOffers;
        private readonly RingQueue<StationId> _line;

        public RoutePlanner(RouteMap map, Weather weather)
        {
            _map = map;
            _weather = weather;
            _distances = new float[map.StationCount];
            _previous = new int[map.StationCount];
            _open = new MinHeap<StationId, float>(map.StationCount);
            _bestOffers = new MinHeap<StationId, float>(map.StationCount);
            _line = new RingQueue<StationId>(map.StationCount);
        }

        public bool TryFindFastest(StationId start, StationId goal, ArrayStack<StationId> route, out float length)
        {
            MeasureFrom(start, goal);
            length = _distances[goal.Index];
            return TryTraceBack(goal, route);
        }

        public float DistanceTo(StationId station) => _distances[station.Index];

        public bool TryFindFewestStops(StationId start, StationId goal, ArrayStack<StationId> route)
        {
            Restart(start);
            _line.Enqueue(start);
            while (_line.Count > 0)
            {
                StationId station = _line.Dequeue();
                foreach (RouteEdge edge in _map.Edges(station))
                {
                    if (_weather.IsClosed(edge) || !float.IsPositiveInfinity(_distances[edge.To.Index]))
                        continue;
                    Reach(edge.To, station, _distances[station.Index] + 1f);
                    _line.Enqueue(edge.To);
                }
            }
            return TryTraceBack(goal, route);
        }

        public void FindMostProfitable(
            StationId start, float[] rewards, float costPerLength, int offerCount, ArrayStack<RouteOffer> offers)
        {
            offers.Clear();
            if (offerCount < 1)
                return;
            MeasureFrom(start, null);
            for (int i = 0; i < _distances.Length; i++)
                if (i != start.Index && !float.IsPositiveInfinity(_distances[i]))
                    KeepIfBetter(new StationId(i), rewards[i] - _distances[i] * costPerLength, offerCount);
            while (_bestOffers.TryPeek(out StationId destination, out float profit))
            {
                _bestOffers.Pop();
                offers.Push(new RouteOffer(destination, profit));
            }
        }

        private void KeepIfBetter(StationId destination, float profit, int offerCount)
        {
            if (_bestOffers.Count == offerCount)
            {
                _bestOffers.TryPeek(out _, out float worstKept);
                if (profit <= worstKept)
                    return;
                _bestOffers.Pop();
            }
            _bestOffers.Push(destination, profit);
        }

        private void MeasureFrom(StationId start, StationId? goal)
        {
            Restart(start);
            _open.Clear();
            _open.Push(start, 0f);
            while (_open.Count > 0)
            {
                StationId station = _open.Pop();
                if (goal.HasValue && station.Equals(goal.Value))
                    return;
                foreach (RouteEdge edge in _map.Edges(station))
                {
                    float length = _distances[station.Index] + edge.Length * _weather.Factor(edge);
                    if (length >= _distances[edge.To.Index])
                        continue;
                    Reach(edge.To, station, length);
                    if (!_open.TryUpdatePriority(edge.To, length))
                        _open.Push(edge.To, length);
                }
            }
        }

        private void Restart(StationId start)
        {
            Array.Fill(_distances, float.PositiveInfinity);
            _distances[start.Index] = 0f;
            _previous[start.Index] = NoStation;
        }

        private void Reach(StationId station, StationId from, float distance)
        {
            _distances[station.Index] = distance;
            _previous[station.Index] = from.Index;
        }

        private bool TryTraceBack(StationId goal, ArrayStack<StationId> route)
        {
            route.Clear();
            if (float.IsPositiveInfinity(_distances[goal.Index]))
                return false;
            for (int i = goal.Index; i != NoStation; i = _previous[i])
                route.Push(new StationId(i));
            return true;
        }
    }
}
