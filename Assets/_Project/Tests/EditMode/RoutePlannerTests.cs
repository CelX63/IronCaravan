using System;
using Game.Collections;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class RoutePlannerTests
    {
        private RouteMap _map;
        private Weather _weather;
        private RoutePlanner _planner;
        private ArrayStack<StationId> _route;

        [SetUp]
        public void SetUp()
        {
            _map = new RouteMap(5, 4);
            _map.Connect(Station(0), Station(1), 2f);
            _map.Connect(Station(1), Station(2), 2f);
            _map.Connect(Station(2), Station(3), 2f);
            _map.Connect(Station(0), Station(3), 10f);
            _weather = new Weather(_map.LineCount);
            _planner = new RoutePlanner(_map, _weather);
            _route = new ArrayStack<StationId>(5);
        }

        [Test]
        public void Fastest_PrefersTheShorterLengthOverFewerStops()
        {
            Assert.That(FindFastest(0, 3, out float length), Is.EqualTo("0 1 2 3"));
            Assert.That(length, Is.EqualTo(6f));
        }

        [Test]
        public void FewestStops_TakesTheDirectLine()
        {
            Assert.That(_planner.TryFindFewestStops(Station(0), Station(3), _route), Is.True);
            Assert.That(ReadRoute(), Is.EqualTo("0 3"));
        }

        [Test]
        public void Storm_SendsTheRouteAround()
        {
            _weather.Slow(1, 5f);
            Assert.That(FindFastest(0, 3, out float length), Is.EqualTo("0 3"));
            Assert.That(length, Is.EqualTo(10f));
            _weather.CalmDown(1);
            Assert.That(FindFastest(3, 0, out _), Is.EqualTo("3 2 1 0"));
        }

        [Test]
        public void ClosedLine_IsNeverUsed()
        {
            _weather.Close(3);
            _planner.TryFindFewestStops(Station(0), Station(3), _route);
            Assert.That(ReadRoute(), Is.EqualTo("0 1 2 3"));
            _weather.Close(0);
            Assert.That(_planner.TryFindFastest(Station(0), Station(3), _route, out _), Is.False);
            Assert.That(_route.Count, Is.EqualTo(0));
        }

        [Test]
        public void StartAndUnreachableStation_AreHandled()
        {
            Assert.That(FindFastest(2, 2, out float length), Is.EqualTo("2"));
            Assert.That(length, Is.EqualTo(0f));
            Assert.That(_planner.TryFindFastest(Station(0), Station(4), _route, out _), Is.False);
            Assert.That(_planner.TryFindFewestStops(Station(0), Station(4), _route), Is.False);
        }

        [Test]
        public void MostProfitable_ReturnsTheBestOffersFirst()
        {
            var offers = new ArrayStack<RouteOffer>(5);
            float[] rewards = { 99f, 5f, 20f, 21f, 500f };
            _planner.FindMostProfitable(Station(0), rewards, 1f, 2, offers);
            Assert.That(offers.Count, Is.EqualTo(2));
            offers.TryPop(out RouteOffer best);
            offers.TryPop(out RouteOffer second);
            Assert.That((best.Destination.Index, best.Profit), Is.EqualTo((2, 16f)));
            Assert.That((second.Destination.Index, second.Profit), Is.EqualTo((3, 15f)));
        }

        [Test]
        public void InvalidLines_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RouteMap(2, 1).Connect(Station(0), Station(2), 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new RouteMap(2, 1).Connect(Station(0), Station(1), 0f));
            Assert.Throws<InvalidOperationException>(() => _map.Connect(Station(0), Station(4), 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => _weather.Slow(0, 0.5f));
        }

        private string FindFastest(int start, int goal, out float length)
        {
            Assert.That(_planner.TryFindFastest(Station(start), Station(goal), _route, out length), Is.True);
            return ReadRoute();
        }

        private string ReadRoute()
        {
            string stations = "";
            while (_route.TryPop(out StationId station))
                stations += station.Index + " ";
            return stations.Trim();
        }

        private static StationId Station(int index) => new(index);
    }
}
