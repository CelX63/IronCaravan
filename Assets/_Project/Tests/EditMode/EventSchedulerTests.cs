using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class EventSchedulerTests
    {
        [Test]
        public void TryTakeDue_WaitsForTheExactTime()
        {
            EventScheduler<string> scheduler = CreateSchedule();
            Assert.That(scheduler.TryTakeDue(9.9f, out string early), Is.False);
            Assert.That(early, Is.Null);
            Assert.That(scheduler.TryTakeDue(10f, out string storm), Is.True);
            Assert.That(storm, Is.EqualTo("storm"));
            Assert.That(scheduler.TryTakeDue(10f, out _), Is.False);
        }

        [Test]
        public void TryTakeDue_LongFrame_ReturnsEveryDueEventInOrder()
        {
            EventScheduler<string> scheduler = CreateSchedule();
            string taken = "";
            while (scheduler.TryTakeDue(25f, out string next))
                taken += next + " ";
            Assert.That(taken, Is.EqualTo("storm bandits telegraph "));
            Assert.That(scheduler.Count, Is.EqualTo(1));
        }

        [Test]
        public void TryTakeNext_EmptySchedule_ReturnsFalse() =>
            Assert.That(new EventScheduler<string>(1).TryTakeNext(out _), Is.False);

        private static EventScheduler<string> CreateSchedule()
        {
            var scheduler = new EventScheduler<string>(2);
            scheduler.Schedule("calm", 30f);
            scheduler.Schedule("bandits", 20f);
            scheduler.Schedule("telegraph", 20f);
            scheduler.Schedule("storm", 10f);
            return scheduler;
        }
    }
}
