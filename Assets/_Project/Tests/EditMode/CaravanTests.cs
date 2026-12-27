using System;
using Game.Collections;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class CaravanTests
    {
        private const float TrackLength = 40f;
        private const float Spacing = 2f;
        private const float Step = 0.02f;

        private Caravan _caravan;
        private float _distance;

        [SetUp]
        public void SetUp()
        {
            _distance = 0f;
            _caravan = new Caravan(TrackLength, Spacing, friction: 3f);
            for (int i = 0; i < 4; i++)
                _caravan.Train.Attach(new WagonState { Id = i });
            _caravan.Advance(0f, 0f, 0f);
        }

        [TestCase(0, "0|123")]
        [TestCase(1, "01|23")]
        [TestCase(2, "012|3")]
        public void TryCut_KeepsTheGivenWagons(int kept, string expected)
        {
            Assert.That(_caravan.TryCut(kept), Is.True);
            Assert.That(Order(), Is.EqualTo(expected));
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void TryCut_WithoutWagonsBehind_ReturnsFalse(int kept)
        {
            Assert.That(_caravan.TryCut(kept), Is.False);
            Assert.That(_caravan.IsBroken, Is.False);
        }

        [Test]
        public void TryCut_AlreadyBroken_ReturnsFalse()
        {
            _caravan.TryCut(1);
            Assert.That(_caravan.TryCut(0), Is.False);
            Assert.That(Order(), Is.EqualTo("01|23"));
        }

        [Test]
        public void DetachedWagons_RollToAStop()
        {
            Drive(3f, 1f);
            _caravan.TryCut(1);
            float cutAt = _caravan.Detached.Head.Value.Distance;
            Drive(3f, 2f);
            Assert.That(_caravan.DetachedSpeed, Is.EqualTo(0f));
            float rolled = Wrapped(_caravan.Detached.Head.Value.Distance - cutAt);
            Assert.That(rolled, Is.InRange(1.3f, 1.6f));
            Assert.That(_caravan.IsBroken, Is.True);
        }

        [Test]
        public void Reversing_RecouplesTheWagons()
        {
            _caravan.TryCut(1);
            Drive(3f, 1f);
            Drive(-3f, 0.9f);
            Assert.That(_caravan.IsBroken, Is.True);
            Drive(-3f, 0.2f);
            Assert.That(Order(), Is.EqualTo("0123|"));
            Assert.That(Gap(_caravan.Train.Tail.Prev, _caravan.Train.Tail), Is.EqualTo(Spacing).Within(0.001f));
        }

        [Test]
        public void DrivingAroundTheLoop_StopsBehindTheDetachedWagons()
        {
            _caravan.TryCut(1);
            Drive(4f, 20f);
            Assert.That(_caravan.IsBlocked, Is.True);
            Assert.That(_caravan.Speed, Is.EqualTo(0f));
            Assert.That(Gap(_caravan.Detached.Tail, _caravan.Train.Head), Is.EqualTo(Spacing).Within(0.001f));
            Assert.That(Order(), Is.EqualTo("01|23"));
        }

        [Test]
        public void HasRoom_CountsTheDetachedWagons()
        {
            Assert.That(_caravan.Capacity, Is.EqualTo(20));
            _caravan.TryCut(1);
            for (int i = 4; i < 20; i++)
                _caravan.Train.Attach(default);
            Assert.That(_caravan.HasRoom, Is.False);
        }

        [Test]
        public void Constructor_WithoutSpacing_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Caravan(10f, 0f, 1f));

        private void Drive(float speed, float seconds)
        {
            int steps = (int)Math.Round(seconds / Step);
            for (int i = 0; i < steps; i++)
            {
                _distance = Wrapped(_distance + speed * Step);
                _caravan.Advance(_distance, speed, Step);
                _distance = _caravan.Train.Head.Value.Distance;
            }
        }

        private string Order() => Ids(_caravan.Train) + "|" + Ids(_caravan.Detached);

        private static float Gap(DLNode<WagonState> ahead, DLNode<WagonState> behind) =>
            Wrapped(ahead.Value.Distance - behind.Value.Distance);

        private static float Wrapped(float distance) =>
            distance - MathF.Floor(distance / TrackLength) * TrackLength;

        private static string Ids(TrainChain chain)
        {
            string ids = "";
            for (DLNode<WagonState> node = chain.Head; node != null; node = node.Next)
                ids += node.Value.Id;
            return ids;
        }
    }
}
