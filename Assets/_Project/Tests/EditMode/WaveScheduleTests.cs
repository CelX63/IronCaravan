using System;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class WaveScheduleTests
    {
        private WaveSchedule _schedule;

        [SetUp]
        public void SetUp() => _schedule = new WaveSchedule(
            new BanditWave(2, firstArrival: 10f, repeatInterval: 30f, spawnInterval: 1f),
            new BanditWave(1, firstArrival: 10f, repeatInterval: 50f, spawnInterval: 0f));

        [Test]
        public void Wave_ArrivesAtItsTime()
        {
            _schedule.Tick(9f);
            Assert.That(_schedule.TryTakeBandit(out _), Is.False);
            _schedule.Tick(1f);
            Assert.That(_schedule.WaitingCount, Is.EqualTo(3));
            Assert.That(_schedule.TryTakeBandit(out int wave), Is.True);
            Assert.That(wave, Is.EqualTo(0));
        }

        [Test]
        public void Bandits_ComeOneByOneInWaveOrder()
        {
            _schedule.Tick(10f);
            _schedule.TryTakeBandit(out _);
            Assert.That(_schedule.TryTakeBandit(out _), Is.False);
            _schedule.Tick(1f);
            _schedule.TryTakeBandit(out int second);
            _schedule.Tick(1f);
            _schedule.TryTakeBandit(out int third);
            Assert.That((second, third), Is.EqualTo((0, 1)));
        }

        [Test]
        public void Wave_ComesBackAfterItsInterval()
        {
            _schedule.Tick(10f);
            Assert.That(CountBandits(), Is.EqualTo(3));
            _schedule.Tick(20f);
            Assert.That(CountBandits(), Is.EqualTo(0));
            _schedule.Tick(8f);
            Assert.That(CountBandits(), Is.EqualTo(2));
        }

        [Test]
        public void InvalidWaves_Throw()
        {
            Assert.Throws<ArgumentException>(() => new WaveSchedule());
            Assert.Throws<ArgumentOutOfRangeException>(() => new BanditWave(0, 0f, 1f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new BanditWave(1, 0f, 0f, 0f));
        }

        [Test]
        public void TickAndTake_DoNotAllocate()
        {
            _schedule.Tick(10f);
            Assert.That(() =>
            {
                _schedule.Tick(1f);
                _schedule.TryTakeBandit(out _);
            }, Is.Not.AllocatingGCMemory());
        }

        private int CountBandits()
        {
            int count = 0;
            while (_schedule.WaitingCount > 0)
            {
                _schedule.Tick(0.5f);
                if (_schedule.TryTakeBandit(out _))
                    count++;
            }
            return count;
        }
    }
}
