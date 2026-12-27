using System;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class PriceBookTests
    {
        private static readonly StationId Home = new(0);
        private static readonly StationId Away = new(1);

        private PriceBook _prices;

        [SetUp]
        public void SetUp()
        {
            _prices = new PriceBook(new[]
            {
                new CargoItem("Silk", 90, 3f, CargoRarity.Rare),
                new CargoItem("Salt", 10, 5f, CargoRarity.Common)
            }, 2, 70, 140);
            _prices.SetLevel(Home, 0, PriceLevel.Low);
            _prices.SetLevel(Away, 0, PriceLevel.High);
        }

        [Test]
        public void Prices_FollowTheLevelOfEachCity()
        {
            Assert.That(_prices.ItemIn(Home, 0).Price, Is.EqualTo(63));
            Assert.That(_prices.ItemIn(Away, 0).Price, Is.EqualTo(126));
            Assert.That(_prices.ItemIn(Away, 1).Price, Is.EqualTo(10));
            Assert.That(_prices.LevelIn(Home, 1), Is.EqualTo(PriceLevel.Normal));
        }

        [Test]
        public void Items_KeepTheirWeightAndGetTheirId()
        {
            CargoItem salt = _prices.ItemIn(Home, 1);
            Assert.That(salt.Id, Is.EqualTo(1));
            Assert.That(salt.Weight, Is.EqualTo(5f));
        }

        [Test]
        public void Cheapest_IsTheLowestPriceInTheCity()
        {
            _prices.SetLevel(Home, 1, PriceLevel.Low);
            Assert.That(_prices.CheapestIn(Home), Is.EqualTo(7));
            Assert.That(_prices.CheapestIn(Away), Is.EqualTo(10));
        }

        [Test]
        public void MoreGoodsThanASetHolds_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new PriceBook(new CargoItem[CargoSet.Capacity + 1], 1, 70, 140));
    }
}
