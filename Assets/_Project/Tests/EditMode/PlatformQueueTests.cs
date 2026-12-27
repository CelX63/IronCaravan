using System;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class PlatformQueueTests
    {
        private const float Patient = 100f;
        private const float Impatient = 1f;

        [Test]
        public void TryBoard_TakesPassengersInArrivalOrder()
        {
            var queue = new PlatformQueue(2);
            Passenger[] passengers = Arrive(queue, Patient, Patient, Patient);
            foreach (Passenger expected in passengers)
            {
                Assert.That(queue.TryBoard(out Passenger boarded), Is.True);
                Assert.That(boarded, Is.SameAs(expected));
                Assert.That(boarded.IsInLine, Is.False);
            }
            Assert.That(queue.WaitingCount, Is.EqualTo(0));
        }

        [Test]
        public void TryBoard_EmptyLine_ReturnsFalse()
        {
            var queue = new PlatformQueue(2);
            Assert.That(queue.TryBoard(out Passenger boarded), Is.False);
            Assert.That(boarded, Is.Null);
        }

        [Test]
        public void TryBoard_SkipsCancelledPassengers()
        {
            var queue = new PlatformQueue(4);
            Passenger[] passengers = Arrive(queue, Patient, Impatient, Impatient, Patient);
            queue.Tick(Impatient);

            Assert.That(queue.WaitingCount, Is.EqualTo(2));
            queue.TryBoard(out Passenger first);
            queue.TryBoard(out Passenger second);
            Assert.That(first, Is.SameAs(passengers[0]));
            Assert.That(second, Is.SameAs(passengers[3]));
            Assert.That(queue.TryBoard(out _), Is.False);
        }

        [Test]
        public void Tick_CancelsAndClosesTheGap()
        {
            var queue = new PlatformQueue(4);
            Passenger[] passengers = Arrive(queue, Patient, Impatient, Patient);
            queue.Tick(Impatient);

            Assert.That(passengers[1].IsCancelled, Is.True);
            Assert.That(passengers[0].Place, Is.EqualTo(0));
            Assert.That(passengers[2].Place, Is.EqualTo(1));
        }

        [Test]
        public void Tick_AfterBoarding_MovesEveryoneForward()
        {
            var queue = new PlatformQueue(4);
            Passenger[] passengers = Arrive(queue, Patient, Patient, Patient);
            queue.TryBoard(out _);
            queue.Tick(0f);

            Assert.That(passengers[1].Place, Is.EqualTo(0));
            Assert.That(passengers[2].Place, Is.EqualTo(1));
        }

        [Test]
        public void Tick_CancelledAtTheFront_LeavesTheLine()
        {
            var queue = new PlatformQueue(4);
            Passenger[] passengers = Arrive(queue, Impatient, Patient);
            queue.Tick(Impatient);

            Assert.That(passengers[0].IsInLine, Is.False);
            Assert.That(passengers[1].IsInLine, Is.True);
        }

        [Test]
        public void Arrive_CancelledPassengerStillInLine_Throws()
        {
            var queue = new PlatformQueue(4);
            Passenger[] passengers = Arrive(queue, Patient, Impatient);
            queue.Tick(Impatient);

            Assert.Throws<InvalidOperationException>(() => queue.Arrive(passengers[1], Patient));
        }

        [Test]
        public void Arrive_AfterLeaving_StartsOver()
        {
            var queue = new PlatformQueue(4);
            Passenger passenger = Arrive(queue, Impatient)[0];
            queue.Tick(Impatient);
            queue.Arrive(passenger, Patient);

            Assert.That(passenger.IsCancelled, Is.False);
            Assert.That(queue.TryBoard(out Passenger boarded), Is.True);
            Assert.That(boarded, Is.SameAs(passenger));
        }

        [Test]
        public void Tick_DoesNotAllocate()
        {
            var queue = new PlatformQueue(4);
            Arrive(queue, Patient, Impatient, Patient);
            Assert.That(() => queue.Tick(Impatient), Is.Not.AllocatingGCMemory());
        }

        private static Passenger[] Arrive(PlatformQueue queue, params float[] patience)
        {
            var passengers = new Passenger[patience.Length];
            for (int i = 0; i < patience.Length; i++)
            {
                passengers[i] = new Passenger();
                queue.Arrive(passengers[i], patience[i]);
            }
            return passengers;
        }
    }
}
