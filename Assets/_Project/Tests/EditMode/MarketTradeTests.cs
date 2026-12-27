using Game.Collections;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class MarketTradeTests
    {
        private const int StartGold = 200;
        private const int Silk = 0;
        private const int Clock = 1;
        private const int Wool = 2;
        private const int Salt = 3;

        private static readonly StationId Home = new(0);
        private static readonly StationId Away = new(1);

        private RouteMap _map;
        private PriceBook _prices;
        private Expedition _expedition;
        private Market _market;

        [SetUp]
        public void SetUp()
        {
            _map = new RouteMap(2, 1);
            _map.Connect(Home, Away, 9f);
            _prices = new PriceBook(new[]
            {
                new CargoItem("Silk", 90, 3f, CargoRarity.Rare),
                new CargoItem("Clock", 90, 8f, CargoRarity.Legendary),
                new CargoItem("Wool", 30, 10f, CargoRarity.Common),
                new CargoItem("Salt", 10, 5f, CargoRarity.Common)
            }, 2, 70, 140);
            _prices.SetLevel(Away, Silk, PriceLevel.High);
            OpenMarket(StartGold, 20);
        }

        [Test]
        public void Buying_TakesGoldAndLoadsTheWagon()
        {
            Assert.That(_market.TryTrade(Good(Silk)), Is.True);
            Assert.That(_expedition.Gold, Is.EqualTo(110));
            Assert.That(_expedition.Train.LoadWeight, Is.EqualTo(3f));
            Assert.That(_market.StateOf(Good(Silk)), Is.EqualTo(TradeState.CanSell));
        }

        [Test]
        public void SellingInTheSameCity_ReturnsTheGold()
        {
            _market.TryTrade(Good(Silk));
            _market.TryTrade(Good(Silk));
            Assert.That(_expedition.Gold, Is.EqualTo(StartGold));
            Assert.That(_expedition.Train.LoadWeight, Is.EqualTo(0f));
            Assert.That(_expedition.Profit, Is.EqualTo(0));
        }

        [Test]
        public void SellingWhereItIsDear_EarnsTheDifference()
        {
            _market.TryTrade(Good(Silk));
            TravelWith(0);
            var away = new Market(_expedition, _prices);
            away.SellAll();
            Assert.That(_expedition.Gold, Is.EqualTo(StartGold + 36));
            Assert.That(_expedition.Profit, Is.EqualTo(36));
        }

        [Test]
        public void Goods_WithoutGoldOrRoom_CannotBeBought()
        {
            OpenMarket(95, 9);
            _market.TryTrade(Good(Silk));
            Assert.That(_market.StateOf(Good(Clock)), Is.EqualTo(TradeState.NoGold));
            Assert.That(_market.TryTrade(Good(Clock)), Is.False);

            OpenMarket(StartGold, 9);
            _market.TryTrade(Good(Clock));
            Assert.That(_market.StateOf(Good(Silk)), Is.EqualTo(TradeState.NoRoom));
            Assert.That(_market.TryTrade(Good(Silk)), Is.False);
            Assert.That(_expedition.Gold, Is.EqualTo(110));
        }

        [Test]
        public void AGood_MustFitIntoOneWagon()
        {
            OpenMarket(StartGold, 6);
            _expedition.Train.AddWagon(WagonKind.Cargo, 6);
            Assert.That(_expedition.Train.LoadCapacity, Is.EqualTo(12f));
            Assert.That(_market.StateOf(Good(Wool)), Is.EqualTo(TradeState.NoRoom));
        }

        [Test]
        public void AutoLoad_BuysTheBestValueThatFitsAndIsAffordable()
        {
            _market.AutoLoad();
            Assert.That(_expedition.Train.Carries(Good(Silk)), Is.True);
            Assert.That(_expedition.Train.Carries(Good(Clock)), Is.True);
            Assert.That(_expedition.Train.Carries(Good(Wool)), Is.False);
            Assert.That(_expedition.Train.Carries(Good(Salt)), Is.True);
            Assert.That(_expedition.Gold, Is.EqualTo(10));
            Assert.That(_market.CanAutoLoad, Is.False);
        }

        [Test]
        public void AutoLoad_SkipsTheGoodsThatAreDearHere()
        {
            TravelWith(0);
            var away = new Market(_expedition, _prices);
            away.AutoLoad();
            Assert.That(_expedition.Train.Carries(Good(Silk)), Is.False);
            Assert.That(_expedition.Train.Carries(Good(Clock)), Is.True);
        }

        [Test]
        public void LostWagons_TakeTheirGoodsWithThem()
        {
            _expedition.Train.AddWagon(WagonKind.Cargo, 20);
            _market.AutoLoad();
            TravelWith(1);
            Assert.That(_expedition.Train.Carries(Good(Silk)), Is.False);
            Assert.That(_expedition.Train.LoadWeight, Is.EqualTo(0f));
            Assert.That(new Market(_expedition, _prices).StateOf(Good(Salt)), Is.EqualTo(TradeState.CanBuy));
        }

        [Test]
        public void AutoArrange_PutsTheHeaviestWagonFirstWithItsLoadAndTravellers()
        {
            _expedition.Train.AddWagon(WagonKind.Armored, 8, 20f);
            _expedition.Train.TryBoard(isVip: false);
            TrainArranger.PutHeavyWagonsFirst(_expedition.Train);
            Assert.That(_expedition.Train.WagonAt(0).Travellers, Is.EqualTo(1));

            _market.TryTrade(Good(Clock));
            _market.TryTrade(Good(Silk));
            TrainArranger.PutHeavyWagonsFirst(_expedition.Train);
            Assert.That(_expedition.Train.WagonAt(0).Kind, Is.EqualTo(WagonKind.Cargo));
            Assert.That(_expedition.Train.WagonAt(0).Weight, Is.EqualTo(23f));
            Assert.That(_expedition.Train.TravellerCount, Is.EqualTo(1));
            Assert.That(_expedition.Train.Carries(Good(Silk)), Is.True);
        }

        [Test]
        public void AutoArrange_WithoutWagons_ChangesNothing()
        {
            var train = new ExpeditionTrain();
            TrainArranger.PutHeavyWagonsFirst(train);
            Assert.That(train.WagonCount, Is.EqualTo(0));
        }

        private CargoItem Good(int id) => _prices.ItemIn(_expedition.City, id);

        private void OpenMarket(int gold, int capacity)
        {
            _expedition = new Expedition(_map, new FareBook(_map, 1f, 5), Home, gold);
            _expedition.Train.AddWagon(WagonKind.Cargo, capacity, 12f);
            _market = new Market(_expedition, _prices);
        }

        private void TravelWith(params int[] keptWagons)
        {
            _expedition.PlanRouteTo(Away);
            _expedition.Depart();
            var kept = new RingQueue<int>(4);
            foreach (int wagon in keptWagons)
                kept.Enqueue(wagon);
            _expedition.Arrive(kept);
        }
    }
}
