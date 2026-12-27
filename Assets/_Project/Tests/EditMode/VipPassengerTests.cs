using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class VipPassengerTests
    {
        private PlatformQueue _queue;
        private Passenger _farmer;
        private Passenger _governor;

        [SetUp]
        public void SetUp()
        {
            _queue = new PlatformQueue(4);
            _farmer = new Passenger();
            _governor = new Passenger();
            _queue.Arrive(_farmer, 100f);
            _queue.ArriveVip(_governor, 10f);
        }

        [Test]
        public void Vip_JumpsTheLine()
        {
            _queue.Tick(0f);
            Assert.That(_governor.Place, Is.EqualTo(0));
            Assert.That(_farmer.Place, Is.EqualTo(1));
            Assert.That(Board(), Is.SameAs(_governor));
            Assert.That(Board(), Is.SameAs(_farmer));
            Assert.That(_queue.TryBoard(out _), Is.False);
            Assert.That(_queue.WaitingCount, Is.EqualTo(0));
        }

        [Test]
        public void Vips_WithEqualTime_KeepArrivalOrder()
        {
            var ambassador = new Passenger();
            _queue.ArriveVip(ambassador, 10f);
            Assert.That(ambassador.Place, Is.EqualTo(1));
            Assert.That(Board(), Is.SameAs(_governor));
            Assert.That(Board(), Is.SameAs(ambassador));
        }

        [Test]
        public void Vip_InAHurry_BoardsBeforeAnotherVip()
        {
            var doctor = new Passenger();
            _queue.Tick(2f);
            _queue.ArriveVip(doctor, 5f);
            Assert.That(doctor.Place, Is.EqualTo(0));
            Assert.That(_governor.Place, Is.EqualTo(1));
            Assert.That(Board(), Is.SameAs(doctor));
        }

        [Test]
        public void Vip_OutOfPatience_LeavesTheLine()
        {
            _queue.Tick(4f);
            Assert.That(_governor.Patience, Is.EqualTo(6f));
            _queue.Tick(6f);
            Assert.That(_governor.IsCancelled, Is.True);
            Assert.That(_governor.IsInLine, Is.False);
            Assert.That(_queue.WaitingCount, Is.EqualTo(1));
            Assert.That(_farmer.Place, Is.EqualTo(0));
            Assert.That(Board(), Is.SameAs(_farmer));
        }

        [Test]
        public void FormerVip_ArrivesAgainAsARegularPassenger()
        {
            Board();
            _queue.Arrive(_governor, 10f);
            Assert.That(_governor.IsVip, Is.False);
            Assert.That(Board(), Is.SameAs(_farmer));
        }

        private Passenger Board()
        {
            _queue.TryBoard(out Passenger passenger);
            return passenger;
        }
    }
}
