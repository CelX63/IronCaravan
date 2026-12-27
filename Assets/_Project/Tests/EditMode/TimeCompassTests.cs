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
        private TrainChain _train;
        private TrainChain _detached;

        [SetUp]
        public void SetUp()
        {
            _compass = new TimeCompass(Records, 8);
            _train = new TrainChain();
            _detached = new TrainChain();
            for (int i = 0; i < 4; i++)
                _train.Attach(new WagonState { Id = i, Mass = i });
        }

        [Test]
        public void Rewind_WholeWindow_ReturnsToTheOldestRecord()
        {
            for (int step = 0; step < Records + 100; step++)
                RecordAt(step);
            Assert.That(_compass.Count, Is.EqualTo(Records));
            for (int step = Records + 99; step >= 100; step--)
            {
                Assert.That(_compass.TryRewind(_train, _detached, out float speed), Is.True);
                Assert.That(speed, Is.EqualTo(step));
                Assert.That(_train.Head.Value.Distance, Is.EqualTo(step));
            }
            Assert.That(_compass.TryRewind(_train, _detached, out _), Is.False);
            Assert.That(_train.Head.Value.Distance, Is.EqualTo(100f));
        }

        [Test]
        public void Rewind_AfterABreakaway_CouplesTheWagonsAgain()
        {
            RecordAt(1);
            BreakAwayAfterSecond();
            RecordAt(2);
            _detached.Head.Value.Distance = -50f;

            _compass.TryRewind(_train, _detached, out _);
            Assert.That(Ids(_train) + "|" + Ids(_detached), Is.EqualTo("01|23"));
            _compass.TryRewind(_train, _detached, out _);
            Assert.That(Ids(_train) + "|" + Ids(_detached), Is.EqualTo("0123|"));
            Assert.That(_train.Head.Next.Next.Value.Distance, Is.EqualTo(0f));
        }

        [Test]
        public void Rewind_AfterRecoupling_DetachesTheSameWagons()
        {
            BreakAwayAfterSecond();
            RecordAt(1);
            _detached.Reverse();
            _train.Couple(_detached);
            RecordAt(2);

            _compass.TryRewind(_train, _detached, out _);
            Assert.That(Ids(_train), Is.EqualTo("0132"));
            _compass.TryRewind(_train, _detached, out _);
            Assert.That(Ids(_train) + "|" + Ids(_detached), Is.EqualTo("01|23"));
        }

        [Test]
        public void Record_AfterRewinding_ContinuesFromThatMoment()
        {
            for (int step = 0; step < 10; step++)
                RecordAt(step);
            for (int i = 0; i < 5; i++)
                _compass.TryRewind(_train, _detached, out _);
            RecordAt(77);

            _compass.TryRewind(_train, _detached, out float newest);
            _compass.TryRewind(_train, _detached, out float before);
            Assert.That((newest, before), Is.EqualTo((77f, 4f)));
        }

        [Test]
        public void InvalidTrain_Throws()
        {
            RecordAt(1);
            _train.Attach(default);
            Assert.Throws<InvalidOperationException>(() => _compass.TryRewind(_train, _detached, out _));
            for (int i = 0; i < 4; i++)
                _train.Attach(default);
            Assert.Throws<ArgumentException>(() => RecordAt(2));
        }

        [Test]
        public void Clear_ForgetsTheJourney()
        {
            RecordAt(1);
            _compass.Clear();
            Assert.That(_compass.TryRewind(_train, _detached, out _), Is.False);
        }

        [Test]
        public void RecordAndRewind_DoNotAllocate() => Assert.That(() =>
        {
            RecordAt(1);
            _compass.TryRewind(_train, _detached, out _);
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
            _train.Head.Value.Distance = step;
            _compass.Record(_train, _detached, step);
        }

        private void BreakAwayAfterSecond() => _detached = _train.Split(_train.Head.Next);

        private static string Ids(TrainChain chain)
        {
            string ids = "";
            for (DLNode<WagonState> node = chain.Head; node != null; node = node.Next)
                ids += node.Value.Id;
            return ids;
        }
    }
}
