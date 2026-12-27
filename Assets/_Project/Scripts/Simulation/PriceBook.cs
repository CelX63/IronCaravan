using System;

namespace Game.Simulation
{
    public sealed class PriceBook
    {
        private const int FullPercent = 100;

        private readonly CargoItem[] _goods;
        private readonly PriceLevel[] _levels;
        private readonly int _lowPercent;
        private readonly int _highPercent;

        public PriceBook(CargoItem[] goods, int cityCount, int lowPercent, int highPercent)
        {
            if (goods.Length > CargoSet.Capacity)
                throw new ArgumentOutOfRangeException(nameof(goods));
            _goods = goods;
            _levels = new PriceLevel[cityCount * goods.Length];
            _lowPercent = lowPercent;
            _highPercent = highPercent;
        }

        public int GoodsCount => _goods.Length;

        public PriceLevel LevelIn(StationId city, int good) => _levels[SlotOf(city, good)];

        public void SetLevel(StationId city, int good, PriceLevel level) => _levels[SlotOf(city, good)] = level;

        public CargoItem ItemIn(StationId city, int good)
        {
            CargoItem item = _goods[good];
            int percent = PercentOf(LevelIn(city, good));
            int price = (item.Price * percent + FullPercent / 2) / FullPercent;
            return new CargoItem(item.Name, price, item.Weight, item.Rarity, good);
        }

        public int CheapestIn(StationId city)
        {
            int cheapest = int.MaxValue;
            for (int good = 0; good < _goods.Length; good++)
                cheapest = Math.Min(cheapest, ItemIn(city, good).Price);
            return cheapest;
        }

        private int SlotOf(StationId city, int good) => city.Index * _goods.Length + good;

        private int PercentOf(PriceLevel level) => level switch
        {
            PriceLevel.Low => _lowPercent,
            PriceLevel.High => _highPercent,
            _ => FullPercent
        };
    }
}
