using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public static class Sorting
    {
        private const int SmallRange = 16;

        public static void InsertionSort<T>(T[] items, int count, IComparer<T> comparer)
        {
            CheckCount(items, count);
            InsertionSortRange(items, 0, count - 1, comparer);
        }

        public static void MergeSort<T>(T[] items, int count, T[] buffer, IComparer<T> comparer)
        {
            CheckCount(items, count);
            if (buffer.Length < count / 2)
                throw new ArgumentException("The buffer must hold half of the items.", nameof(buffer));
            MergeSortRange(items, 0, count, buffer, comparer);
        }

        public static void QuickSort<T>(T[] items, int count, IComparer<T> comparer)
        {
            CheckCount(items, count);
            QuickSortRange(items, 0, count - 1, comparer);
        }

        private static void InsertionSortRange<T>(T[] items, int first, int last, IComparer<T> comparer)
        {
            for (int i = first + 1; i <= last; i++)
            {
                T item = items[i];
                int place = i;
                while (place > first && comparer.Compare(items[place - 1], item) > 0)
                {
                    items[place] = items[place - 1];
                    place--;
                }
                items[place] = item;
            }
        }

        private static void MergeSortRange<T>(T[] items, int start, int count, T[] buffer, IComparer<T> comparer)
        {
            if (count < 2)
                return;
            int leftCount = count / 2;
            int middle = start + leftCount;
            MergeSortRange(items, start, leftCount, buffer, comparer);
            MergeSortRange(items, middle, count - leftCount, buffer, comparer);

            bool isAlreadyOrdered = comparer.Compare(items[middle - 1], items[middle]) <= 0;
            if (!isAlreadyOrdered)
                MergeHalves(items, start, middle, start + count, buffer, comparer);
        }

        private static void MergeHalves<T>(T[] items, int start, int middle, int end, T[] buffer, IComparer<T> comparer)
        {
            int leftCount = middle - start;
            Array.Copy(items, start, buffer, 0, leftCount);
            int left = 0;
            int right = middle;
            int target = start;
            while (left < leftCount && right < end)
            {
                bool takesLeft = comparer.Compare(buffer[left], items[right]) <= 0;
                items[target++] = takesLeft ? buffer[left++] : items[right++];
            }
            Array.Copy(buffer, left, items, target, leftCount - left);
        }

        private static void QuickSortRange<T>(T[] items, int first, int last, IComparer<T> comparer)
        {
            while (last - first >= SmallRange)
            {
                int leftEnd = Partition(items, first, last, comparer);
                bool isLeftSmaller = leftEnd - first < last - leftEnd;
                if (isLeftSmaller)
                {
                    QuickSortRange(items, first, leftEnd, comparer);
                    first = leftEnd + 1;
                }
                else
                {
                    QuickSortRange(items, leftEnd + 1, last, comparer);
                    last = leftEnd;
                }
            }
            InsertionSortRange(items, first, last, comparer);
        }

        private static int Partition<T>(T[] items, int first, int last, IComparer<T> comparer)
        {
            T pivot = MedianOfThree(items, first, last, comparer);
            int left = first - 1;
            int right = last + 1;
            while (true)
            {
                do left++;
                while (comparer.Compare(items[left], pivot) < 0);
                do right--;
                while (comparer.Compare(items[right], pivot) > 0);
                if (left >= right)
                    return right;
                Swap(items, left, right);
            }
        }

        private static T MedianOfThree<T>(T[] items, int first, int last, IComparer<T> comparer)
        {
            int middle = first + (last - first) / 2;
            OrderPair(items, first, middle, comparer);
            OrderPair(items, middle, last, comparer);
            OrderPair(items, first, middle, comparer);
            return items[middle];
        }

        private static void OrderPair<T>(T[] items, int lower, int upper, IComparer<T> comparer)
        {
            if (comparer.Compare(items[lower], items[upper]) > 0)
                Swap(items, lower, upper);
        }

        private static void Swap<T>(T[] items, int a, int b) => (items[a], items[b]) = (items[b], items[a]);

        private static void CheckCount<T>(T[] items, int count)
        {
            if (count < 0 || count > items.Length)
                throw new ArgumentOutOfRangeException(nameof(count));
        }
    }
}
