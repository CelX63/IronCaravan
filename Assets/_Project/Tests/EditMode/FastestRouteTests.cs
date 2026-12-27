using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class FastestRouteTests
    {
        private RouteMap _map;
        private Weather _weather;
        private FastestRoute _route;

        [SetUp]
        public void SetUp()
        {
            _map = new RouteMap(4, 4);
            _map.Connect(new StationId(0), new StationId(1), 2f);
            _map.Connect(new StationId(1), new StationId(3), 3f);
            _map.Connect(new StationId(0), new StationId(2), 4f);
            _map.Connect(new StationId(2), new StationId(3), 4f);
            _weather = new Weather(_map.LineCount);
            _route = new FastestRoute(_map, _weather);
        }

        [Test]
        public void Find_ListsStopsInTravelOrderWithTimes()
        {
            _route.Find(new StationId(0), new StationId(3));
            AssertStops(0, 1, 3);
            Assert.That(_route.TimeAt(0), Is.Zero);
            Assert.That(_route.TimeAt(1), Is.EqualTo(2f));
            Assert.That(_route.TimeAt(2), Is.EqualTo(5f));
            Assert.That(_route.Duration, Is.EqualTo(5f));
        }

        [Test]
        public void ClosedLine_MovesTheMarksToTheOtherSide()
        {
            _route.Find(new StationId(0), new StationId(3));
            _weather.Close(1);
            _route.Find(new StationId(0), new StationId(3));
            AssertStops(0, 2, 3);
            Assert.That(_route.HasStation(1), Is.False);
            Assert.That(_route.HasLine(0), Is.False);
            Assert.That(_route.HasLine(2), Is.True);
            Assert.That(_route.HasLine(3), Is.True);
        }

        [Test]
        public void EveryWayClosed_LeavesNoRoute()
        {
            _weather.Close(1);
            _weather.Close(3);
            _route.Find(new StationId(0), new StationId(3));
            Assert.That(_route.Exists, Is.False);
            Assert.That(_route.HasStation(0), Is.False);
        }

        [Test]
        public void ParallelLines_MarkTheFasterOne()
        {
            var map = new RouteMap(2, 2);
            map.Connect(new StationId(0), new StationId(1), 3f);
            map.Connect(new StationId(0), new StationId(1), 5f);
            var weather = new Weather(map.LineCount);
            var route = new FastestRoute(map, weather);
            weather.Slow(0, 2f);
            route.Find(new StationId(0), new StationId(1));
            Assert.That(route.HasLine(0), Is.False);
            Assert.That(route.HasLine(1), Is.True);
        }

        private void AssertStops(params int[] stations)
        {
            Assert.That(_route.StopCount, Is.EqualTo(stations.Length));
            for (int i = 0; i < stations.Length; i++)
                Assert.That(_route.StopAt(i).Index, Is.EqualTo(stations[i]));
        }
    }
}
