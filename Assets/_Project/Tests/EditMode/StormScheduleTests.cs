using System;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class StormScheduleTests
    {
        private Weather _weather;

        [SetUp]
        public void SetUp() => _weather = new Weather(lineCount: 2);

        [Test]
        public void Storm_StartsAndEndsRightOnTime()
        {
            var schedule = new StormSchedule(_weather, new Storm(1, 10f, 5f, 30f, 2f));
            Assert.That(schedule.Tick(9.5f), Is.False);
            Assert.That(_weather.FactorOn(1), Is.EqualTo(1f));
            Assert.That(schedule.Tick(0.5f), Is.True);
            Assert.That(_weather.FactorOn(1), Is.EqualTo(2f));
            Assert.That(_weather.FactorOn(0), Is.EqualTo(1f));
            schedule.Tick(4.5f);
            Assert.That(_weather.FactorOn(1), Is.EqualTo(2f));
            schedule.Tick(0.5f);
            Assert.That(_weather.FactorOn(1), Is.EqualTo(1f));
        }

        [Test]
        public void Storm_ComesBackWithoutDrifting()
        {
            var schedule = new StormSchedule(_weather, new Storm(0, 10f, 5f, 30f, 2f));
            for (int i = 0; i < 13; i++)
                schedule.Tick(3f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(1f));
            schedule.Tick(1f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(2f));
        }

        [Test]
        public void LongTick_PlaysEveryChangeInOrder()
        {
            var schedule = new StormSchedule(_weather, new Storm(0, 10f, 5f, 30f, 2f));
            schedule.Tick(42f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(2f));
            schedule.Tick(4f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(1f));
        }

        [Test]
        public void OverlappingStorms_KeepTheStrongestFactor()
        {
            var schedule = new StormSchedule(_weather,
                new Storm(0, 10f, 10f, 100f, 2f), new Storm(0, 15f, 10f, 100f, 3f));
            schedule.Tick(16f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(3f));
            schedule.Tick(5f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(3f));
            schedule.Tick(5f);
            Assert.That(_weather.FactorOn(0), Is.EqualTo(1f));
        }

        [Test]
        public void InvalidStorms_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Storm(0, 0f, 0f, 10f, 2f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Storm(0, 0f, 10f, 10f, 2f));
        }

        [Test]
        public void Tick_DoesNotAllocate()
        {
            var schedule = new StormSchedule(_weather, new Storm(0, 1f, 1f, 2f, 2f));
            schedule.Tick(1f);
            Assert.That(() => { schedule.Tick(1f); }, Is.Not.AllocatingGCMemory());
        }
    }
}
