using System;

namespace Game.Simulation
{
    public readonly struct CargoItem
    {
        public CargoItem(string name, int price, float weight, CargoRarity rarity)
        {
            if (!(weight > 0f))
                throw new ArgumentOutOfRangeException(nameof(weight));
            Name = name;
            Price = price;
            Weight = weight;
            Rarity = rarity;
        }

        public string Name { get; }
        public int Price { get; }
        public float Weight { get; }
        public CargoRarity Rarity { get; }
    }
}
