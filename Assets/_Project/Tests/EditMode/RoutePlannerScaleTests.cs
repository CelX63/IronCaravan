using System;
using System.Diagnostics;
using Game.Collections;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class RoutePlannerScaleTests
    {
        private const int StationCount = 200;
        private const int LineCount = 600;
        private const int SearchCount = 200;

        private RouteMap _map;
        private Weather _weather;
        private RoutePlanner _planner;
        private ArrayStack<StationId> _route;
        private float[,] _shortest;

        [SetUp]
        public void SetUp()
        {
            var random = new Random(1887);
            _map = new RouteMap(StationCount, LineCount);
            _weather = new Weather(LineCount);
            _shortest = new float[StationCount, StationCount];
            for (int i = 0; i < StationCount; i++)
                for (int j = 0; j < StationCount; j++)
                    _shortest[i, j] = i == j ? 0f : float.PositiveInfinity;
            for (int i = 0; i < LineCount; i++)
            {
                int from = i < StationCount - 1 ? i + 1 : random.Next(StationCount);
                int to = i < StationCount - 1 ? random.Next(from) : random.Next(StationCount);
                AddLine(from, to, random.Next(1, 100), random.Next(1, 4));
            }
            _planner = new RoutePlanner(_map, _weather);
            _route = new ArrayStack<StationId>(StationCount);
        }

        [Test]
        public void Fastest_MatchesFloydWarshallForEveryPair()
        {
            for (int middle = 0; middle < StationCount; middle++)
                for (int i = 0; i < StationCount; i++)
                    for (int j = 0; j < StationCount; j++)
                        _shortest[i, j] = Math.Min(_shortest[i, j], _shortest[i, middle] + _shortest[middle, j]);

            for (int i = 0; i < StationCount; i++)
                for (int j = 0; j < StationCount; j++)
                {
                    _planner.TryFindFastest(new StationId(i), new StationId(j), _route, out float length);
                    if (length != _shortest[i, j])
                        Assert.Fail($"{i} to {j}: {length} instead of {_shortest[i, j]}");
                }
        }

        [Test]
        public void Search_OnTheFullMap_TakesLessThanAMillisecond()
        {
            FindLongRoutes();
            var stopwatch = Stopwatch.StartNew();
            FindLongRoutes();
            double milliseconds = stopwatch.Elapsed.TotalMilliseconds / SearchCount;
            TestContext.WriteLine($"{milliseconds:0.000} ms per search");
            Assert.That(milliseconds, Is.LessThan(1.0));
        }

        [Test]
        public void Searches_DoNotAllocate()
        {
            var offers = new ArrayStack<RouteOffer>(5);
            var rewards = new float[StationCount];
            FindLongRoutes();
            Assert.That(() =>
            {
                _planner.TryFindFastest(new StationId(0), new StationId(199), _route, out _);
                _planner.TryFindFewestStops(new StationId(0), new StationId(199), _route);
                _planner.FindMostProfitable(new StationId(0), rewards, 1f, 5, offers);
            }, Is.Not.AllocatingGCMemory());
        }

        private void AddLine(int from, int to, float length, float stormFactor)
        {
            int line = _map.Connect(new StationId(from), new StationId(to), length);
            _weather.Slow(line, stormFactor);
            float shortest = Math.Min(_shortest[from, to], length * stormFactor);
            _shortest[from, to] = shortest;
            _shortest[to, from] = shortest;
        }

        private void FindLongRoutes()
        {
            for (int i = 0; i < SearchCount; i++)
                _planner.TryFindFastest(new StationId(i), new StationId(StationCount - 1 - i), _route, out _);
        }
    }
}
