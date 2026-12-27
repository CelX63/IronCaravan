namespace Game.Simulation
{
    public struct WagonState
    {
        public int Id { get; set; }
        public float Distance { get; set; }
        public float Mass { get; set; }
        public float Load { get; set; }
        public float Weight => Mass + Load;
    }
}
