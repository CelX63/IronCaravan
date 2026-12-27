namespace Game.Simulation
{
    public struct ExpeditionWagon
    {
        public WagonKind Kind { get; set; }
        public int Capacity { get; set; }
        public float Mass { get; set; }
        public float Load { get; set; }
        public CargoSet Goods { get; set; }
        public int Passengers { get; set; }
        public int Vips { get; set; }

        public readonly float Weight => Mass + Load;
        public readonly int Seats => Kind == WagonKind.Armored ? Capacity : 0;
        public readonly int LoadCapacity => Kind == WagonKind.Cargo ? Capacity : 0;
        public readonly int Travellers => Passengers + Vips;
    }
}
