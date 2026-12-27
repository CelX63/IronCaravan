using System;

namespace Game.Simulation
{
    public readonly struct CargoItem
    {
        public CargoItem(string name, int price, float weight, CargoRarity rarity, int id = 0)
        {
            if (!(weight > 0f))
                throw new ArgumentOutOfRangeException(nameof(weight));
            Name = name;
            Price = price;
            Weight = weight;
            Rarity = rarity;
            Id = id;
        }

        public int Id { get; }
        public string Name { get; }
        public int Price { get; }
        public float Weight { get; }
        public CargoRarity Rarity { get; }
    }
}
