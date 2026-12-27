using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class SortingUsageTests
    {
        private const int LeaderboardRows = 10000;

        private static readonly IComparer<int> Ascending = Comparer<int>.Default;

        [Test]
        public void ArraySorts_TouchOnlyTheGivenCount()
        {
            int[] inserted = { 3, 2, 1, 0 };
            int[] merged = { 3, 2, 1, 0 };
            int[] quick = { 3, 2, 1, 0 };
            Sorting.InsertionSort(inserted, 3, Ascending);
            Sorting.MergeSort(merged, 3, new int[1], Ascending);
            Sorting.QuickSort(quick, 3, Ascending);

            int[] expected = { 1, 2, 3, 0 };
            Assert.That(inserted, Is.EqualTo(expected));
            Assert.That(merged, Is.EqualTo(expected));
            Assert.That(quick, Is.EqualTo(expected));
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void ArraySorts_CountOutsideTheArray_Throws(int count)
        {
            var items = new int[2];
            Assert.Throws<ArgumentOutOfRangeException>(() => Sorting.InsertionSort(items, count, Ascending));
            Assert.Throws<ArgumentOutOfRangeException>(() => Sorting.MergeSort(items, count, items, Ascending));
            Assert.Throws<ArgumentOutOfRangeException>(() => Sorting.QuickSort(items, count, Ascending));
        }

        [Test]
        public void MergeSort_BufferTooSmall_Throws() =>
            Assert.Throws<ArgumentException>(() => Sorting.MergeSort(new int[4], 4, new int[1], Ascending));

        [Test]
        public void InsertionSort_OneNewItemAtTheEnd_ShiftsItIntoPlace()
        {
            int[] prices = { 10, 20, 30, 40, 25 };
            Sorting.InsertionSort(prices, prices.Length, Ascending);
            Assert.That(prices, Is.EqualTo(new[] { 10, 20, 25, 30, 40 }));
        }

        [TestCase(1, 0)]
        [TestCase(-1, LeaderboardRows)]
        [TestCase(0, 7)]
        public void QuickSort_OrderedLeaderboard_StaysFast(int step, int firstScore)
        {
            var scores = new int[LeaderboardRows];
            for (int i = 0; i < scores.Length; i++)
                scores[i] = firstScore + i * step;
            var counter = new CountingComparer();
            Sorting.QuickSort(scores, scores.Length, counter);

            Assert.That(scores, Is.Ordered);
            Assert.That(counter.Comparisons, Is.LessThan(LeaderboardRows * 30));
        }

        [Test]
        public void LinkedMergeSort_RelinksTheSameNodes()
        {
            var list = new DoublyLinkedList<int>();
            DLNode<int> three = list.AddLast(3);
            DLNode<int> one = list.AddLast(1);
            DLNode<int> two = list.AddLast(2);
            list.MergeSort(Ascending);

            Assert.That(list.Head, Is.SameAs(one));
            Assert.That(one.Next, Is.SameAs(two));
            Assert.That(two.Next, Is.SameAs(three));
            Assert.That(list.Tail, Is.SameAs(three));
            Assert.That(three.Prev, Is.SameAs(two));
            Assert.That(two.Prev, Is.SameAs(one));
            Assert.That(one.Prev, Is.Null);
            Assert.That(three.Next, Is.Null);
            Assert.That(list.Count, Is.EqualTo(3));
        }

        [Test]
        public void Sorts_DoNotAllocate()
        {
            int[] items = CreateDescending();
            int[] buffer = new int[items.Length / 2];
            var list = new DoublyLinkedList<int>();
            foreach (int item in items)
                list.AddLast(item);
            SortEverything(CreateDescending(), buffer, new DoublyLinkedList<int>());

            Assert.That(() => SortEverything(items, buffer, list), Is.Not.AllocatingGCMemory());
        }

        private static void SortEverything(int[] items, int[] buffer, DoublyLinkedList<int> list)
        {
            Sorting.MergeSort(items, items.Length, buffer, Ascending);
            Sorting.QuickSort(items, items.Length, Ascending);
            Sorting.InsertionSort(items, items.Length, Ascending);
            list.MergeSort(Ascending);
        }

        private static int[] CreateDescending()
        {
            var items = new int[100];
            for (int i = 0; i < items.Length; i++)
                items[i] = items.Length - i;
            return items;
        }

        private sealed class CountingComparer : IComparer<int>
        {
            public int Comparisons { get; private set; }

            public int Compare(int a, int b)
            {
                Comparisons++;
                return a.CompareTo(b);
            }
        }
    }
}
