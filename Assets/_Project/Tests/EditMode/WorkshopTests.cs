using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class WorkshopTests
    {
        private const int LongestTrain = 3;
        private const int CheapestGood = 7;

        private static readonly WorkshopOffer[] Offers =
        {
            new(150, LongestTrain, 20, 12f),
            new(200, LongestTrain, 8, 20f),
            new(15, 2),
            new(250, 1)
        };

        private Expedition _expedition;
        private Workshop _workshop;

        [Test]
        public void Buying_TakesGoldAndAddsTheWagonAtTheEnd()
        {
            Open(360, WagonKind.Cargo);
            Assert.That(_workshop.TryBuy(WorkshopPart.ArmoredWagon), Is.True);
            Assert.That(_expedition.Gold, Is.EqualTo(160));
            Assert.That(_expedition.Profit, Is.EqualTo(0));
            Assert.That(_expedition.Train.WagonAt(1).Seats, Is.EqualTo(8));
            Assert.That(_expedition.Train.WagonAt(1).Weight, Is.EqualTo(20f));
            Assert.That(_workshop.OwnedOf(WorkshopPart.ArmoredWagon), Is.EqualTo(1));
        }

        [Test]
        public void TrackAndBoiler_AreCountedUpToTheirLimit()
        {
            Open(1000, WagonKind.Armored);
            Assert.That(_workshop.TryBuy(WorkshopPart.Track), Is.True);
            Assert.That(_workshop.TryBuy(WorkshopPart.Track), Is.True);
            Assert.That(_workshop.TryBuy(WorkshopPart.Track), Is.False);
            Assert.That(_workshop.TryBuy(WorkshopPart.Boiler), Is.True);
            Assert.That(_workshop.StateOf(WorkshopPart.Boiler), Is.EqualTo(PartState.Full));
            Assert.That(_expedition.TrackTiles, Is.EqualTo(2));
            _expedition.CloseLinesUntilBuilt(new TrackMap(new[] { "..." }, 0, 0), new int[0]);
            _expedition.EnterCanyon();
            Assert.That(_expedition.Canyon.TrackLeft, Is.EqualTo(2));
            Assert.That(_expedition.Boilers, Is.EqualTo(1));
            Assert.That(_expedition.Gold, Is.EqualTo(720));
        }

        [Test]
        public void WithoutEnoughGold_NothingIsSold()
        {
            Open(100, WagonKind.Armored);
            Assert.That(_workshop.StateOf(WorkshopPart.CargoWagon), Is.EqualTo(PartState.NoGold));
            Assert.That(_workshop.TryBuy(WorkshopPart.CargoWagon), Is.False);
            Assert.That(_expedition.Gold, Is.EqualTo(100));
        }

        [Test]
        public void TheLongestTrain_TakesNoMoreWagons()
        {
            Open(1000, WagonKind.Armored, WagonKind.Cargo, WagonKind.Cargo);
            Assert.That(_workshop.StateOf(WorkshopPart.CargoWagon), Is.EqualTo(PartState.Full));
            Assert.That(_workshop.StateOf(WorkshopPart.ArmoredWagon), Is.EqualTo(PartState.Full));
        }

        [TestCase(0)]
        [TestCase(149)]
        public void OutOfWagonsAndGold_TheFirstWagonIsFree(int gold)
        {
            Open(gold);
            Assert.That(_workshop.PriceOf(WorkshopPart.ArmoredWagon), Is.EqualTo(0));
            Assert.That(_workshop.TryBuy(WorkshopPart.ArmoredWagon), Is.True);
            Assert.That(_expedition.Gold, Is.EqualTo(gold));
            Assert.That(_workshop.PriceOf(WorkshopPart.ArmoredWagon), Is.EqualTo(200));
        }

        [Test]
        public void WhoCanStillEarn_PaysTheFullPrice()
        {
            Open(150);
            Assert.That(_workshop.PriceOf(WorkshopPart.ArmoredWagon), Is.EqualTo(200));
            Open(CheapestGood, WagonKind.Cargo);
            Assert.That(_workshop.PriceOf(WorkshopPart.ArmoredWagon), Is.EqualTo(200));
            Open(0, WagonKind.Armored);
            Assert.That(_workshop.PriceOf(WorkshopPart.ArmoredWagon), Is.EqualTo(200));
        }

        [Test]
        public void AnEmptyCargoWagonWithoutGold_IsNotADeadEnd()
        {
            Open(CheapestGood - 1, WagonKind.Cargo);
            Assert.That(_workshop.PriceOf(WorkshopPart.ArmoredWagon), Is.EqualTo(0));
        }

        private void Open(int gold, params WagonKind[] wagons)
        {
            var map = new RouteMap(2, 1);
            map.Connect(new StationId(0), new StationId(1), 9f);
            _expedition = new Expedition(map, new FareBook(map, 1f, 5), new StationId(0), gold);
            foreach (WagonKind kind in wagons)
                _expedition.Train.AddWagon(kind, kind == WagonKind.Armored ? 8 : 20);
            _workshop = new Workshop(_expedition, Offers, CheapestGood);
        }
    }
}
