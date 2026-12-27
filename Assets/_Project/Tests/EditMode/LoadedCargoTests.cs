using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class LoadedCargoTests
    {
        private static readonly CargoItem Silk = new("Silk", 90, 3f, CargoRarity.Rare);
        private static readonly CargoItem Wool = new("Wool", 30, 10f, CargoRarity.Common);

        private MarketBoard _board;
        private LoadedCargo _cargo;

        [SetUp]
        public void SetUp()
        {
            _board = new MarketBoard(2);
            _board.Add(Silk);
            _board.Add(Wool);
            _cargo = new LoadedCargo();
        }

        [Test]
        public void Fill_RemembersWhatFits()
        {
            _cargo.Fill(_board, 5f);
            Assert.That(_cargo.Weight, Is.EqualTo(3f));
            Assert.That(_cargo.Contains(Silk), Is.True);
            Assert.That(_cargo.Contains(Wool), Is.False);
        }

        [Test]
        public void Fill_Again_ReplacesThePreviousLoad()
        {
            _cargo.Fill(_board, 13f);
            Assert.That(_cargo.Weight, Is.EqualTo(13f));
            _cargo.Fill(_board, 5f);
            Assert.That(_cargo.Weight, Is.EqualTo(3f));
            Assert.That(_cargo.Contains(Wool), Is.False);
        }

        [Test]
        public void Fill_MoreGoodsThanTheFirstBuffer_LoadsAll()
        {
            var board = new MarketBoard(40);
            for (int i = 0; i < 40; i++)
                board.Add(new CargoItem("Goods" + i, 1, 1f, CargoRarity.Common));
            _cargo.Fill(board, 100f);
            Assert.That(_cargo.Weight, Is.EqualTo(40f));
            Assert.That(_cargo.Contains(board[39]), Is.True);
        }
    }
}
