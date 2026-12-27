using System;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class JourneyTests
    {
        private static readonly StationId Start = new(0);
        private static readonly StationId Middle = new(1);
        private static readonly StationId End = new(2);

        [Test]
        public void MoveTo_WalksThroughTheStops()
        {
            Journey journey = CreateJourney();
            Assert.That(journey.Duration, Is.EqualTo(10f));
            Assert.That(journey.NextStop, Is.EqualTo(Middle));
            Assert.That(journey.MinutesToNextStop, Is.EqualTo(4f));
            Assert.That(journey.CurrentLine, Is.EqualTo(0));

            journey.MoveTo(4f);
            Assert.That(journey.NextStop, Is.EqualTo(End));
            Assert.That(journey.CurrentLine, Is.EqualTo(1));
            journey.MoveTo(9.9f);
            Assert.That(journey.HasArrived, Is.False);
            journey.MoveTo(12f);
            Assert.That(journey.HasArrived, Is.True);
            Assert.That(journey.Elapsed, Is.EqualTo(10f));
            Assert.That(journey.NextStop, Is.EqualTo(End));
        }

        [Test]
        public void MoveTo_GoesBackToAnEarlierLeg()
        {
            Journey journey = CreateJourney();
            journey.MoveTo(10f);
            journey.MoveTo(1f);
            Assert.That(journey.Leg, Is.EqualTo(0));
            Assert.That(journey.HasArrived, Is.False);
            journey.MoveTo(-3f);
            Assert.That(journey.Elapsed, Is.EqualTo(0f));
        }

        [Test]
        public void Storms_DoNotMakeTheTrackLonger()
        {
            RouteMap map = CreateMap();
            var weather = new Weather(map.LineCount);
            weather.Slow(0, 3f);
            var route = new FastestRoute(map, weather);
            route.Find(Start, End);
            Assert.That(route.Duration, Is.EqualTo(18f));
            Assert.That(new Journey(route, map).Duration, Is.EqualTo(10f));
        }

        [Test]
        public void ARouteWithoutADestination_IsRefused()
        {
            RouteMap map = CreateMap();
            var route = new FastestRoute(map, new Weather(map.LineCount));
            route.Find(Start, Start);
            Assert.Throws<ArgumentException>(() => new Journey(route, map));
        }

        private static Journey CreateJourney()
        {
            RouteMap map = CreateMap();
            var route = new FastestRoute(map, new Weather(map.LineCount));
            route.Find(Start, End);
            return new Journey(route, map);
        }

        private static RouteMap CreateMap()
        {
            var map = new RouteMap(3, 2);
            map.Connect(Start, Middle, 4f);
            map.Connect(Middle, End, 6f);
            return map;
        }
    }
}
