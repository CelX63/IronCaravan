using System;
using Game.Collections;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class MarketBoardTests
    {
        private static readonly CargoItem Salt = new("Salt", 10, 5f, CargoRarity.Common);
        private static readonly CargoItem Wool = new("Wool", 30, 10f, CargoRarity.Common);
        private static readonly CargoItem Silk = new("Silk", 90, 3f, CargoRarity.Rare);
        private static readonly CargoItem Clock = new("Clock", 90, 8f, CargoRarity.Legendary);

        private MarketBoard _board;

        [SetUp]
        public void SetUp()
        {
            _board = new MarketBoard(1);
            _board.Add(Clock);
            _board.Add(Wool);
            _board.Add(Silk);
            _board.Add(Salt);
        }

        [Test]
        public void Add_OneByOne_KeepsThePriceOrder() => AssertRows("Salt", "Wool", "Clock", "Silk");

        [TestCase(MarketColumn.Price, false, "Salt", "Wool", "Clock", "Silk")]
        [TestCase(MarketColumn.Price, true, "Clock", "Silk", "Wool", "Salt")]
        [TestCase(MarketColumn.Weight, false, "Silk", "Salt", "Clock", "Wool")]
        [TestCase(MarketColumn.Weight, true, "Wool", "Clock", "Salt", "Silk")]
        [TestCase(MarketColumn.Rarity, false, "Salt", "Wool", "Silk", "Clock")]
        [TestCase(MarketColumn.Rarity, true, "Clock", "Silk", "Salt", "Wool")]
        public void SortBy_OrdersTheColumn(MarketColumn column, bool isDescending, params string[] expected)
        {
            _board.SortBy(column, isDescending);
            AssertRows(expected);
        }

        [Test]
        public void SortBy_SecondColumn_KeepsThePreviousOrderForEqualRows()
        {
            _board.SortBy(MarketColumn.Weight, false);
            _board.SortBy(MarketColumn.Price, true);
            AssertRows("Silk", "Clock", "Wool", "Salt");
        }

        [Test]
        public void Add_AfterSortBy_FollowsTheChosenColumn()
        {
            _board.SortBy(MarketColumn.Weight, true);
            _board.Add(new CargoItem("Coal", 1, 9f, CargoRarity.Common));
            AssertRows("Wool", "Coal", "Clock", "Salt", "Silk");
        }

        [TestCase(11f, "Silk", "Clock")]
        [TestCase(16f, "Silk", "Clock", "Salt")]
        [TestCase(100f, "Silk", "Clock", "Wool", "Salt")]
        [TestCase(2f)]
        public void AutoLoad_TakesTheBestValuePerWeightThatFits(float freeWeight, params string[] expected)
        {
            var loaded = new ArrayStack<CargoItem>(4);
            loaded.Push(Wool);
            _board.AutoLoad(freeWeight, loaded);

            Assert.That(loaded.Count, Is.EqualTo(expected.Length));
            for (int i = expected.Length - 1; i >= 0; i--)
            {
                loaded.TryPop(out CargoItem item);
                Assert.That(item.Name, Is.EqualTo(expected[i]));
            }
        }

        [Test]
        public void AutoLoad_LeavesTheTableUntouched()
        {
            _board.AutoLoad(100f, new ArrayStack<CargoItem>(4));
            AssertRows("Salt", "Wool", "Clock", "Silk");
        }

        [Test]
        public void EmptyBoard_SortsAndLoadsNothing()
        {
            var empty = new MarketBoard(1);
            var loaded = new ArrayStack<CargoItem>(1);
            empty.SortBy(MarketColumn.Weight, true);
            empty.AutoLoad(100f, loaded);
            Assert.That(empty.Count, Is.EqualTo(0));
            Assert.That(loaded.Count, Is.EqualTo(0));
        }

        [Test]
        public void InvalidInput_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MarketBoard(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CargoItem("Air", 1, 0f, CargoRarity.Common));
            Assert.Throws<ArgumentOutOfRangeException>(() => ReadRow(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => ReadRow(_board.Count));
        }

        [Test]
        public void RankTraders_TenThousandRows_PutsTheHighestProfitFirst()
        {
            const int traders = 10000;
            var random = new Random(1887);
            var scores = new TraderScore[traders];
            for (int i = 0; i < traders; i++)
                scores[i] = new TraderScore("Trader" + i, random.Next(500));
            MarketBoard.RankTraders(scores, traders);

            for (int i = 1; i < traders; i++)
            {
                Assert.That(scores[i - 1].Profit, Is.GreaterThanOrEqualTo(scores[i].Profit));
                if (scores[i - 1].Profit == scores[i].Profit)
                    Assert.That(string.CompareOrdinal(scores[i - 1].Trader, scores[i].Trader), Is.LessThan(0));
            }
        }

        [Test]
        public void SortAndAutoLoad_DoNotAllocate()
        {
            var loaded = new ArrayStack<CargoItem>(4);
            SortAndLoad(loaded);
            Assert.That(() => SortAndLoad(loaded), Is.Not.AllocatingGCMemory());
        }

        private void SortAndLoad(ArrayStack<CargoItem> loaded)
        {
            _board.SortBy(MarketColumn.Rarity, true);
            _board.SortBy(MarketColumn.Price, false);
            _board.AutoLoad(16f, loaded);
        }

        private CargoItem ReadRow(int row) => _board[row];

        private void AssertRows(params string[] expected)
        {
            Assert.That(_board.Count, Is.EqualTo(expected.Length));
            for (int row = 0; row < expected.Length; row++)
                Assert.That(_board[row].Name, Is.EqualTo(expected[row]));
        }
    }
}
