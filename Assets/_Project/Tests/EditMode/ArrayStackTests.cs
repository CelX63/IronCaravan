using System;
using Game.Collections;
using NUnit.Framework;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace Game.Tests
{
    public sealed class ArrayStackTests
    {
        [Test]
        public void TryPop_ReturnsNewestFirst()
        {
            var stack = new ArrayStack<int>(4);
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Assert.That(Drain(stack), Is.EqualTo(new[] { 3, 2, 1 }));
        }

        [Test]
        public void TryPop_WhenEmpty_ReturnsFalse()
        {
            var stack = new ArrayStack<int>(1);

            Assert.That(stack.TryPop(out int item), Is.False);
            Assert.That(item, Is.EqualTo(0));
            Assert.That(stack.Count, Is.EqualTo(0));
        }

        [Test]
        public void Push_BeyondCapacity_GrowKeepsOrder()
        {
            var stack = new ArrayStack<int>(1);
            for (int i = 1; i <= 5; i++)
                stack.Push(i);

            Assert.That(stack.Count, Is.EqualTo(5));
            Assert.That(Drain(stack), Is.EqualTo(new[] { 5, 4, 3, 2, 1 }));
        }

        [Test]
        public void Clear_EmptiesAndAllowsReuse()
        {
            var stack = new ArrayStack<string>(2);
            stack.Push("old");
            stack.Clear();
            Assert.That(stack.Count, Is.EqualTo(0));

            stack.Push("new");
            Assert.That(Drain(stack), Is.EqualTo(new[] { "new" }));
        }

        [Test]
        public void Constructor_WithoutCapacity_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new ArrayStack<int>(0));

        [Test]
        public void PushAndPop_WithinCapacity_DoNotAllocate()
        {
            var stack = new ArrayStack<int>(4);
            PushThenPop(stack);

            Assert.That(() => PushThenPop(stack), Is.Not.AllocatingGCMemory());
        }

        private static void PushThenPop(ArrayStack<int> stack)
        {
            stack.Push(1);
            stack.TryPop(out _);
            stack.Clear();
        }

        private static T[] Drain<T>(ArrayStack<T> stack)
        {
            var items = new T[stack.Count];
            for (int i = 0; stack.TryPop(out T item); i++)
                items[i] = item;
            return items;
        }
    }
}
