using System;
using Game.Collections;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class TimeCompassTests
    {
        private const int Records = 500;
        private const long FourMegabytes = 4 * 1024 * 1024;

        private TimeCompass _compass;
        private Caravan _caravan;

        private TrainChain Train => _caravan.Train;
        private TrainChain Detached => _caravan.Detached;

        [SetUp]
        public void SetUp()
        {
            _compass = new TimeCompass(Records, 8);
            _caravan = new Caravan(1000f, 1f, 1f);
            for (int i = 0; i < 4; i++)
                Train.Attach(new WagonState { Id = i, Mass = i });
        }

        [Test]
        public void Rewind_WholeWindow_ReturnsToTheOldestRecord()
        {
            for (int step = 0; step < Records + 100; step++)
                RecordAt(step);
            Assert.That(_compass.Count, Is.EqualTo(Records));
            for (int step = Records + 99; step >= 100; step--)
            {
                Assert.That(_compass.TryRewind(_caravan), Is.True);
                Assert.That(_caravan.Speed, Is.EqualTo(step));
                Assert.That(Train.Head.Value.Distance, Is.EqualTo(step));
            }
            Assert.That(_compass.TryRewind(_caravan), Is.False);
            Assert.That(Train.Head.Value.Distance, Is.EqualTo(100f));
        }

        [Test]
        public void Rewind_AfterABreakaway_CouplesTheWagonsAgain()
        {
            RecordAt(1);
            BreakAwayAfterSecond();
            RecordAt(2);
            Detached.Head.Value.Distance = -50f;

            _compass.TryRewind(_caravan);
            Assert.That(Ids(Train) + "|" + Ids(Detached), Is.EqualTo("01|23"));
            _compass.TryRewind(_caravan);
            Assert.That(Ids(Train) + "|" + Ids(Detached), Is.EqualTo("0123|"));
            Assert.That(Train.Head.Next.Next.Value.Distance, Is.EqualTo(-1f));
        }

        [Test]
        public void Rewind_AfterRecoupling_DetachesTheSameWagons()
        {
            BreakAwayAfterSecond();
            RecordAt(1);
            Detached.Reverse();
            Train.Couple(Detached);
            RecordAt(2);

            _compass.TryRewind(_caravan);
            Assert.That(Ids(Train), Is.EqualTo("0132"));
            _compass.TryRewind(_caravan);
            Assert.That(Ids(Train) + "|" + Ids(Detached), Is.EqualTo("01|23"));
        }

        [Test]
        public void Record_AfterRewinding_ContinuesFromThatMoment()
        {
            for (int step = 0; step < 10; step++)
                RecordAt(step);
            for (int i = 0; i < 5; i++)
                _compass.TryRewind(_caravan);
            RecordAt(77);

            _compass.TryRewind(_caravan);
            Assert.That(_caravan.Speed, Is.EqualTo(77f));
            _compass.TryRewind(_caravan);
            Assert.That(_caravan.Speed, Is.EqualTo(4f));
        }

        [Test]
        public void InvalidTrain_Throws()
        {
            RecordAt(1);
            Train.Attach(default);
            Assert.Throws<InvalidOperationException>(() => _compass.TryRewind(_caravan));
            for (int i = 0; i < 4; i++)
                Train.Attach(default);
            Assert.Throws<ArgumentException>(() => RecordAt(2));
        }

        [Test]
        public void Clear_ForgetsTheJourney()
        {
            RecordAt(1);
            _compass.Clear();
            Assert.That(_compass.TryRewind(_caravan), Is.False);
        }

        [Test]
        public void RecordAndRewind_DoNotAllocate() => Assert.That(() =>
        {
            RecordAt(1);
            _compass.TryRewind(_caravan);
        }, Is.Not.AllocatingGCMemory());

        [Test]
        public void FiveHundredRecords_OfALongTrain_StayUnderFourMegabytes()
        {
            long before = GC.GetTotalMemory(true);
            var compass = new TimeCompass(Records, 64);
            long used = GC.GetTotalMemory(true) - before;
            GC.KeepAlive(compass);
            TestContext.WriteLine($"{used / 1024} KB");
            Assert.That(used, Is.LessThan(FourMegabytes));
        }

        private void RecordAt(int step)
        {
            _caravan.Advance(step, step, 0f);
            _compass.Record(_caravan);
        }

        private void BreakAwayAfterSecond() => _caravan.TryCut(wagonsKept: 1);

        private static string Ids(TrainChain chain)
        {
            string ids = "";
            for (DLNode<WagonState> node = chain.Head; node != null; node = node.Next)
                ids += node.Value.Id;
            return ids;
        }
    }
}
