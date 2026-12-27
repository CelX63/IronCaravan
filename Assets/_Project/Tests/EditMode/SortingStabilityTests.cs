using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class SortingStabilityTests
    {
        private const int Rows = 500;
        private const int PriceStep = 1000;
        private const int PriceRange = 8;

        private static readonly IComparer<int> ByPrice =
            Comparer<int>.Create((a, b) => (a / PriceStep).CompareTo(b / PriceStep));

        private int[] _rows;

        [SetUp]
        public void SetUp()
        {
            var random = new Random(1887);
            _rows = new int[Rows];
            for (int arrival = 0; arrival < Rows; arrival++)
                _rows[arrival] = random.Next(PriceRange) * PriceStep + arrival;
        }

        [Test]
        public void InsertionSort_EqualPrices_KeepThePreviousOrder()
        {
            Sorting.InsertionSort(_rows, Rows, ByPrice);
            Assert.That(_rows, Is.Ordered);
        }

        [Test]
        public void MergeSort_EqualPrices_KeepThePreviousOrder()
        {
            Sorting.MergeSort(_rows, Rows, new int[Rows / 2], ByPrice);
            Assert.That(_rows, Is.Ordered);
        }

        [Test]
        public void LinkedMergeSort_EqualPrices_KeepThePreviousOrder()
        {
            var list = new DoublyLinkedList<int>();
            foreach (int row in _rows)
                list.AddLast(row);
            list.MergeSort(ByPrice);
            for (DLNode<int> node = list.Head; node.Next != null; node = node.Next)
                Assert.That(node.Value, Is.LessThan(node.Next.Value));
        }
    }
}
