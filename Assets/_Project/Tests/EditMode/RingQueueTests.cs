using System;
using Game.Collections;
using NUnit.Framework;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace Game.Tests
{
    public sealed class RingQueueTests
    {
        [Test]
        public void Indexer_AfterWrap_ReadsFromTheHead()
        {
            var queue = new RingQueue<int>(3);
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Dequeue();
            queue.Enqueue(4);
            Assert.That(new[] { queue[0], queue[1], queue[2] }, Is.EqualTo(new[] { 2, 3, 4 }));
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void Indexer_OutOfRange_Throws(int index)
        {
            var queue = new RingQueue<int>(4);
            queue.Enqueue(1);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = queue[index]);
        }

        [Test]
        public void Dequeue_ReturnsOldestFirst()
        {
            var queue = new RingQueue<int>(capacity: 4);
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            Assert.That(Drain(queue), Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Enqueue_AfterWrap_GrowKeepsOrder()
        {
            var queue = new RingQueue<int>(capacity: 4);
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Dequeue();
            queue.Dequeue();
            for (int i = 4; i <= 7; i++)
                queue.Enqueue(i);

            Assert.That(Drain(queue), Is.EqualTo(new[] { 3, 4, 5, 6, 7 }));
        }

        [Test]
        public void Enqueue_AfterWrap_WithoutGrow_KeepsOrder()
        {
            var queue = new RingQueue<int>(capacity: 3);
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Dequeue();
            queue.Enqueue(4);

            Assert.That(Drain(queue), Is.EqualTo(new[] { 2, 3, 4 }));
        }

        [Test]
        public void Dequeue_WhenEmpty_ThrowsAndStaysUsable()
        {
            var queue = new RingQueue<int>(capacity: 1);
            Assert.Throws<InvalidOperationException>(() => queue.Dequeue());

            queue.Enqueue(9);
            Assert.That(queue.Count, Is.EqualTo(1));
            Assert.That(queue.Dequeue(), Is.EqualTo(9));
        }

        [Test]
        public void Constructor_WithoutCapacity_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new RingQueue<int>(0));

        [Test]
        public void EnqueueAndDequeue_WithinCapacity_DoNotAllocate()
        {
            var queue = new RingQueue<int>(capacity: 4);
            EnqueueThenDequeue(queue);

            Assert.That(() => EnqueueThenDequeue(queue), Is.Not.AllocatingGCMemory());
        }

        private static void EnqueueThenDequeue(RingQueue<int> queue)
        {
            queue.Enqueue(1);
            queue.Dequeue();
        }

        private static T[] Drain<T>(RingQueue<T> queue)
        {
            var items = new T[queue.Count];
            for (int i = 0; queue.Count > 0; i++)
                items[i] = queue.Dequeue();
            return items;
        }
    }
}
