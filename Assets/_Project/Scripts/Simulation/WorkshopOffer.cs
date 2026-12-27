namespace Game.Simulation
{
    public readonly struct WorkshopOffer
    {
        public WorkshopOffer(int price, int limit, int capacity = 0, float mass = 0f)
        {
            Price = price;
            Limit = limit;
            Capacity = capacity;
            Mass = mass;
        }

        public int Price { get; }
        public int Limit { get; }
        public int Capacity { get; }
        public float Mass { get; }
    }
}
