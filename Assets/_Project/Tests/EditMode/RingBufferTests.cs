using System;
using Game.Collections;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class RingBufferTests
    {
        [Test]
        public void PushBack_WhenFull_DropsTheOldest()
        {
            RingBuffer<int> buffer = Record(3, 5);
            Assert.That(buffer.Count, Is.EqualTo(3));
            Assert.That(PopAll(buffer), Is.EqualTo(new[] { 5, 4, 3 }));
        }

        [Test]
        public void PushBack_AfterRewinding_ContinuesFromThere()
        {
            RingBuffer<int> buffer = Record(3, 5);
            buffer.TryPopBack(out _);
            buffer.TryPopBack(out _);
            buffer.PushBack(9);
            Assert.That(PopAll(buffer), Is.EqualTo(new[] { 9, 3 }));
        }

        [Test]
        public void Empty_PopsNothingAndStaysUsable()
        {
            var buffer = new RingBuffer<int>(1);
            Assert.That(buffer.TryPopBack(out _), Is.False);
            buffer.PushBack(1);
            buffer.PushBack(2);
            Assert.That(PopAll(buffer), Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void Clear_ForgetsEverything()
        {
            RingBuffer<int> buffer = Record(3, 4);
            buffer.Clear();
            buffer.PushBack(7);
            Assert.That(PopAll(buffer), Is.EqualTo(new[] { 7 }));
        }

        [Test]
        public void Constructor_WithoutCapacity_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new RingBuffer<int>(0));

        [Test]
        public void PushAndPop_DoNotAllocate()
        {
            RingBuffer<int> buffer = Record(3, 3);
            Assert.That(() =>
            {
                buffer.PushBack(1);
                buffer.TryPopBack(out _);
            }, Is.Not.AllocatingGCMemory());
        }

        private static RingBuffer<int> Record(int capacity, int last)
        {
            var buffer = new RingBuffer<int>(capacity);
            for (int i = 1; i <= last; i++)
                buffer.PushBack(i);
            return buffer;
        }

        private static int[] PopAll(RingBuffer<int> buffer)
        {
            var items = new int[buffer.Count];
            for (int i = 0; buffer.TryPopBack(out int item); i++)
                items[i] = item;
            return items;
        }
    }
}
