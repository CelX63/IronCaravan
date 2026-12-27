using System;
using Game.Collections;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class MinHeapTests
    {
        [Test]
        public void Pop_RandomPriorities_ReturnsThemInOrder()
        {
            var random = new Random(7);
            var heap = new MinHeap<int, int>(4);
            for (int i = 0; i < 500; i++)
                heap.Push(i, random.Next(50));
            int previousPriority = int.MinValue;
            int previousItem = -1;
            while (heap.TryPeek(out int item, out int priority))
            {
                bool isInOrder = priority > previousPriority || (priority == previousPriority && item > previousItem);
                Assert.That(isInOrder, Is.True);
                Assert.That(heap.Pop(), Is.EqualTo(item));
                previousPriority = priority;
                previousItem = item;
            }
        }

        [Test]
        public void Pop_EqualPriorities_KeepArrivalOrder()
        {
            var heap = new MinHeap<string, int>(2);
            foreach (string name in new[] { "a", "b", "c", "d", "e" })
                heap.Push(name, 1);
            Assert.That(Drain(heap), Is.EqualTo(new[] { "a", "b", "c", "d", "e" }));
        }

        [TestCase("c", 0, new[] { "c", "a", "b", "d" })]
        [TestCase("a", 9, new[] { "b", "c", "d", "a" })]
        [TestCase("d", 1, new[] { "a", "d", "b", "c" })]
        public void TryUpdatePriority_MovesTheItem(string item, int priority, string[] expected)
        {
            MinHeap<string, int> heap = CreateHeap();
            Assert.That(heap.TryUpdatePriority(item, priority), Is.True);
            Assert.That(Drain(heap), Is.EqualTo(expected));
        }

        [Test]
        public void TryUpdatePriority_PoppedItem_ReturnsFalse()
        {
            MinHeap<string, int> heap = CreateHeap();
            heap.Pop();
            Assert.That(heap.TryUpdatePriority("a", 5), Is.False);
            Assert.That(heap.Count, Is.EqualTo(3));
        }

        [Test]
        public void CountAhead_MatchesThePopOrder()
        {
            var heap = new MinHeap<int, int>(8);
            foreach (int priority in new[] { 5, 3, 8, 1, 9, 2 })
                heap.Push(priority, priority);
            var expected = new int[heap.Count];
            for (int i = 0; i < heap.Count; i++)
                expected[heap.CountAhead(i)] = heap[i];
            Assert.That(expected, Is.EqualTo(new[] { 1, 2, 3, 5, 8, 9 }));
        }

        [Test]
        public void InvalidUse_ThrowsAndLeavesTheHeapUsable()
        {
            var heap = new MinHeap<string, int>(1);
            Assert.Throws<InvalidOperationException>(() => heap.Pop());
            Assert.That(heap.TryPeek(out _, out _), Is.False);
            heap.Push("a", 1);
            Assert.Throws<ArgumentException>(() => heap.Push("a", 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = heap[1]);
            Assert.Throws<ArgumentOutOfRangeException>(() => new MinHeap<int, int>(0));
            Assert.That(heap.Count, Is.EqualTo(1));
            heap.Clear();
            heap.Push("a", 3);
            Assert.That(heap.Pop(), Is.EqualTo("a"));
        }

        [Test]
        public void PushUpdateAndPop_WithinCapacity_DoNotAllocate()
        {
            var heap = new MinHeap<int, float>(8);
            UseHeap(heap);
            Assert.That(() => UseHeap(heap), Is.Not.AllocatingGCMemory());
        }

        private static void UseHeap(MinHeap<int, float> heap)
        {
            for (int i = 0; i < 8; i++)
                heap.Push(i, i);
            heap.TryUpdatePriority(6, 0f);
            while (heap.Count > 0)
                heap.Pop();
        }

        private static MinHeap<string, int> CreateHeap()
        {
            var heap = new MinHeap<string, int>(4);
            heap.Push("a", 1);
            heap.Push("b", 2);
            heap.Push("c", 3);
            heap.Push("d", 4);
            return heap;
        }

        private static string[] Drain(MinHeap<string, int> heap)
        {
            var items = new string[heap.Count];
            for (int i = 0; i < items.Length; i++)
                items[i] = heap.Pop();
            return items;
        }
    }
}
