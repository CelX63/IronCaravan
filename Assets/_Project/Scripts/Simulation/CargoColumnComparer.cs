using System.Collections.Generic;

namespace Game.Simulation
{
    internal sealed class CargoColumnComparer : IComparer<CargoItem>
    {
        public MarketColumn Column { get; set; }
        public bool IsDescending { get; set; }

        public int Compare(CargoItem a, CargoItem b) =>
            IsDescending ? CompareAscending(b, a) : CompareAscending(a, b);

        private int CompareAscending(CargoItem a, CargoItem b) => Column switch
        {
            MarketColumn.Weight => a.Weight.CompareTo(b.Weight),
            MarketColumn.Rarity => ((int)a.Rarity).CompareTo((int)b.Rarity),
            _ => a.Price.CompareTo(b.Price)
        };
    }
}
