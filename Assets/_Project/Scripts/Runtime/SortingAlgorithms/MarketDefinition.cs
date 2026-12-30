using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Market")]
    public sealed class MarketDefinition : ScriptableObject
    {
        [SerializeField] private CargoDefinition[] goods;
        [SerializeField, Range(1, 100)] private int lowPercent = 70;
        [SerializeField, Min(100)] private int highPercent = 140;
        [SerializeField] private CityPrices[] cities;

        public PriceBook CreatePrices()
        {
            CargoItem[] items = Array.ConvertAll(goods, item => item.CreateItem());
            var prices = new PriceBook(items, cities.Length, lowPercent, highPercent);
            for (int city = 0; city < cities.Length; city++)
            {
                SetLevels(prices, city, cities[city].LowGoods, PriceLevel.Low);
                SetLevels(prices, city, cities[city].HighGoods, PriceLevel.High);
            }
            return prices;
        }

        private void SetLevels(PriceBook prices, int city, CargoDefinition[] items, PriceLevel level)
        {
            foreach (CargoDefinition item in items)
                prices.SetLevel(new StationId(city), Array.IndexOf(goods, item), level);
        }
    }
}
