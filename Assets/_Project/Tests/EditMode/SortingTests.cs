using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture(Algorithm.Insertion)]
    [TestFixture(Algorithm.Merge)]
    [TestFixture(Algorithm.Quick)]
    [TestFixture(Algorithm.LinkedMerge)]
    public sealed class SortingTests
    {
        public enum Algorithm { Insertion, Merge, Quick, LinkedMerge }

        private const int Seed = 1887;

        private readonly Algorithm _algorithm;
        private readonly PriceComparer _byPrice = new();

        public SortingTests(Algorithm algorithm) => _algorithm = algorithm;

        [TestCase(new int[0])]
        [TestCase(new[] { 5 })]
        [TestCase(new[] { 2, 1 })]
        [TestCase(new[] { 1, 2, 3, 4, 5 })]
        [TestCase(new[] { 5, 4, 3, 2, 1 })]
        [TestCase(new[] { 7, 7, 7, 7 })]
        [TestCase(new[] { 3, -1, 3, 0, -1, int.MaxValue, int.MinValue })]
        public void Sort_EdgeCases_OrdersThePrices(int[] prices) => AssertSorts(CreateRows(prices));

        [Test]
        public void Sort_EveryLengthAroundTheSmallRange_OrdersThePrices()
        {
            var random = new Random(Seed);
            for (int length = 0; length <= 70; length++)
                AssertSorts(CreateRandomRows(length, length + 1, random));
        }

        [TestCase(2000, 1000000)]
        [TestCase(2000, 5)]
        public void Sort_RandomRows_OrdersThePrices(int length, int priceRange) =>
            AssertSorts(CreateRandomRows(length, priceRange, new Random(Seed)));

        [Test]
        public void Sort_AlreadySorted_NeedsFewComparisons()
        {
            const int length = 1024;
            var prices = new int[length];
            for (int i = 0; i < length; i++)
                prices[i] = i;
            Row[] rows = CreateRows(prices);
            _byPrice.Comparisons = 0;
            Sort(rows);

            int limit = _algorithm == Algorithm.Insertion ? length : 2 * length * 10;
            Assert.That(_byPrice.Comparisons, Is.LessThan(limit));
        }

        private void AssertSorts(Row[] rows)
        {
            var expected = (Row[])rows.Clone();
            Array.Sort(expected, CompareWithArrival);
            Sort(rows);
            for (int i = 0; i < rows.Length; i++)
                Assert.That(rows[i].Price, Is.EqualTo(expected[i].Price));
            Array.Sort(rows, CompareWithArrival);
            Assert.That(rows, Is.EqualTo(expected), "A row was lost or duplicated.");
        }

        private void Sort(Row[] rows)
        {
            switch (_algorithm)
            {
                case Algorithm.Insertion:
                    Sorting.InsertionSort(rows, rows.Length, _byPrice);
                    break;
                case Algorithm.Merge:
                    Sorting.MergeSort(rows, rows.Length, new Row[rows.Length / 2], _byPrice);
                    break;
                case Algorithm.Quick:
                    Sorting.QuickSort(rows, rows.Length, _byPrice);
                    break;
                default:
                    SortAsLinkedList(rows);
                    break;
            }
        }

        private void SortAsLinkedList(Row[] rows)
        {
            var list = new DoublyLinkedList<Row>();
            foreach (Row row in rows)
                list.AddLast(row);
            list.MergeSort(_byPrice);
            int i = 0;
            for (DLNode<Row> node = list.Head; node != null; node = node.Next)
                rows[i++] = node.Value;
            Assert.That(i, Is.EqualTo(rows.Length));
        }

        private static Row[] CreateRandomRows(int length, int priceRange, Random random)
        {
            var prices = new int[length];
            for (int i = 0; i < length; i++)
                prices[i] = random.Next(priceRange);
            return CreateRows(prices);
        }

        private static Row[] CreateRows(int[] prices)
        {
            var rows = new Row[prices.Length];
            for (int i = 0; i < rows.Length; i++)
                rows[i] = new Row(prices[i], i);
            return rows;
        }

        private static int CompareWithArrival(Row a, Row b) =>
            a.Price != b.Price ? a.Price.CompareTo(b.Price) : a.Arrival.CompareTo(b.Arrival);

        private readonly struct Row
        {
            public Row(int price, int arrival)
            {
                Price = price;
                Arrival = arrival;
            }

            public int Price { get; }
            public int Arrival { get; }
        }

        private sealed class PriceComparer : IComparer<Row>
        {
            public int Comparisons { get; set; }

            public int Compare(Row a, Row b)
            {
                Comparisons++;
                return a.Price.CompareTo(b.Price);
            }
        }
    }
}
