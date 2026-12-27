using System;
using Game.Collections;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class ExpeditionTests
    {
        private const int StartGold = 100;
        private const int VipMultiplier = 5;
        private const int NearLine = 0;
        private const int FarLine = 1;

        private static readonly StationId Home = new(0);
        private static readonly StationId Near = new(1);
        private static readonly StationId Far = new(2);

        private Expedition _expedition;

        [SetUp]
        public void SetUp()
        {
            var map = new RouteMap(3, 2);
            map.Connect(Home, Near, 9f);
            map.Connect(Near, Far, 5f);
            _expedition = new Expedition(map, new FareBook(map, 1f, VipMultiplier), Home, StartGold);
            _expedition.Train.AddWagon(WagonKind.Armored, 2);
            _expedition.Train.AddWagon(WagonKind.Cargo, 20);
        }

        [Test]
        public void Boarding_FillsThePassengerWagonsOnly()
        {
            Assert.That(_expedition.Train.SeatCount, Is.EqualTo(2));
            Assert.That(_expedition.Train.LoadCapacity, Is.EqualTo(20f));
            Assert.That(_expedition.Train.TryBoard(isVip: false), Is.True);
            Assert.That(_expedition.Train.TryBoard(isVip: true), Is.True);
            Assert.That(_expedition.Train.HasFreeSeat, Is.False);
            Assert.That(_expedition.Train.TryBoard(isVip: false), Is.False);
            Assert.That(_expedition.Train.TravellerCount, Is.EqualTo(2));
        }

        [Test]
        public void Arriving_PaysTheFaresAndEmptiesTheSeats()
        {
            _expedition.Train.TryBoard(isVip: false);
            _expedition.Train.TryBoard(isVip: true);
            TravelTo(Far, 0, 1);

            ArrivalReport report = _expedition.LastArrival;
            Assert.That(report.Passengers, Is.EqualTo(1));
            Assert.That(report.FareIncome, Is.EqualTo(14));
            Assert.That(report.Vips, Is.EqualTo(1));
            Assert.That(report.VipIncome, Is.EqualTo(70));
            Assert.That(report.WagonsLost, Is.EqualTo(0));
            Assert.That(_expedition.Gold, Is.EqualTo(StartGold + 84));
            Assert.That(_expedition.City, Is.EqualTo(Far));
            Assert.That(_expedition.Train.TravellerCount, Is.EqualTo(0));
            Assert.That(_expedition.HasArrived, Is.True);
        }

        [Test]
        public void LostWagons_TakeTheirPassengersWithThem()
        {
            _expedition.Train.AddWagon(WagonKind.Armored, 2);
            for (int i = 0; i < 4; i++)
                _expedition.Train.TryBoard(isVip: false);
            TravelTo(Near, 0, 1);

            Assert.That(_expedition.LastArrival.WagonsLost, Is.EqualTo(1));
            Assert.That(_expedition.LastArrival.FareIncome, Is.EqualTo(18));
            Assert.That(_expedition.Train.WagonCount, Is.EqualTo(2));
            Assert.That(_expedition.Train.SeatCount, Is.EqualTo(2));
        }

        [Test]
        public void ConnectingTheCanyon_OpensItsLinesOnce()
        {
            var canyon = new TrackMap(new[] { ".." }, 0, 0);
            _expedition.CloseLinesUntilBuilt(canyon, new[] { FarLine });
            _expedition.PlanRouteTo(Far);
            Assert.That(_expedition.CanDepart, Is.False);
            Assert.That(_expedition.TryOpenCanyon(), Is.False);

            canyon.SetTrack(new GridCell(0, 0), TrackSides.EastWest);
            Assert.That(_expedition.TryOpenCanyon(), Is.False);
            canyon.SetTrack(new GridCell(1, 0), TrackSides.EastWest);
            Assert.That(_expedition.TryOpenCanyon(), Is.True);
            Assert.That(_expedition.TryOpenCanyon(), Is.False);
            _expedition.PlanRouteTo(Far);
            Assert.That(_expedition.IsCanyonOpen, Is.True);
            Assert.That(_expedition.CanDepart, Is.True);
            Assert.That(_expedition.FareTo(Far), Is.EqualTo(14));
        }

        [Test]
        public void ArrivingWithOnlyTheLocomotive_PaysNothing()
        {
            _expedition.Train.TryBoard(isVip: false);
            TravelTo(Near);
            Assert.That(_expedition.Gold, Is.EqualTo(StartGold));
            Assert.That(_expedition.LastArrival.WagonsLost, Is.EqualTo(2));
            Assert.That(_expedition.Train.HasFreeSeat, Is.False);
        }

        [Test]
        public void KeptWagons_StayInTheOrderTheyArrived()
        {
            TravelTo(Near, 1, 0);
            Assert.That(_expedition.Train.WagonAt(0).Kind, Is.EqualTo(WagonKind.Cargo));
            Assert.That(_expedition.Train.WagonAt(1).Kind, Is.EqualTo(WagonKind.Armored));
        }

        [Test]
        public void Storms_SlowTheRouteButDoNotRaiseTheFare()
        {
            _expedition.Weather.Slow(NearLine, 2f);
            _expedition.PlanRouteTo(Near);
            Assert.That(_expedition.Route.Duration, Is.EqualTo(18f));
            Assert.That(_expedition.FareTo(Near), Is.EqualTo(9));
        }

        [Test]
        public void MissingTrack_KeepsACityOutOfReachUntilItIsBuilt()
        {
            _expedition.RemoveTrack(FarLine);
            _expedition.PlanRouteTo(Far);
            Assert.That(_expedition.CanDepart, Is.False);
            Assert.That(_expedition.FareTo(Far), Is.EqualTo(0));

            _expedition.BuildTrack(FarLine);
            _expedition.PlanRouteTo(Far);
            Assert.That(_expedition.CanDepart, Is.True);
            Assert.That(_expedition.FareTo(Far), Is.EqualTo(14));
        }

        [Test]
        public void TheCurrentCity_IsNotADestination()
        {
            _expedition.PlanRouteTo(Home);
            Assert.That(_expedition.CanDepart, Is.False);
        }

        [Test]
        public void ArrivingBeforeDeparting_Throws() =>
            Assert.Throws<InvalidOperationException>(() => _expedition.Arrive(new RingQueue<int>(1)));

        private void TravelTo(StationId destination, params int[] keptWagons)
        {
            _expedition.PlanRouteTo(destination);
            _expedition.Depart();
            var kept = new RingQueue<int>(4);
            foreach (int wagon in keptWagons)
                kept.Enqueue(wagon);
            _expedition.Arrive(kept);
        }
    }
}
