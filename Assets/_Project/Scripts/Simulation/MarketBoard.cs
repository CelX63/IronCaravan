using System;
using System.Collections.Generic;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class MarketBoard
    {
        private const int GrowthFactor = 2;

        private static readonly IComparer<CargoItem> BestValueFirst = new ValuePerWeightComparer();
        private static readonly IComparer<TraderScore> HighestProfitFirst = new ProfitComparer();

        private readonly CargoColumnComparer _tableOrder = new();
        private CargoItem[] _goods;
        private CargoItem[] _loadingOrder;
        private CargoItem[] _mergeBuffer;

        public MarketBoard(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            Reserve(capacity);
        }

        public int Count { get; private set; }

        public CargoItem this[int row]
        {
            get
            {
                if (row < 0 || row >= Count)
                    throw new ArgumentOutOfRangeException(nameof(row));
                return _goods[row];
            }
        }

        public void Add(CargoItem item)
        {
            if (Count == _goods.Length)
                Reserve(Count * GrowthFactor);
            _goods[Count++] = item;
            Sorting.InsertionSort(_goods, Count, _tableOrder);
        }

        public void SortBy(MarketColumn column, bool isDescending)
        {
            _tableOrder.Column = column;
            _tableOrder.IsDescending = isDescending;
            Sorting.MergeSort(_goods, Count, _mergeBuffer, _tableOrder);
        }

        public void AutoLoad(float freeWeight, ArrayStack<CargoItem> loaded)
        {
            loaded.Clear();
            Array.Copy(_goods, _loadingOrder, Count);
            Sorting.MergeSort(_loadingOrder, Count, _mergeBuffer, BestValueFirst);
            for (int i = 0; i < Count; i++)
            {
                CargoItem item = _loadingOrder[i];
                if (item.Weight > freeWeight)
                    continue;
                loaded.Push(item);
                freeWeight -= item.Weight;
            }
        }

        public static void RankTraders(TraderScore[] scores, int count) =>
            Sorting.QuickSort(scores, count, HighestProfitFirst);

        private void Reserve(int capacity)
        {
            Array.Resize(ref _goods, capacity);
            _loadingOrder = new CargoItem[capacity];
            _mergeBuffer = new CargoItem[capacity / 2];
        }

        private sealed class ValuePerWeightComparer : IComparer<CargoItem>
        {
            public int Compare(CargoItem a, CargoItem b) =>
                ((double)b.Price / b.Weight).CompareTo((double)a.Price / a.Weight);
        }

        private sealed class ProfitComparer : IComparer<TraderScore>
        {
            public int Compare(TraderScore a, TraderScore b)
            {
                int byProfit = b.Profit.CompareTo(a.Profit);
                return byProfit != 0 ? byProfit : string.CompareOrdinal(a.Trader, b.Trader);
            }
        }
    }
}
