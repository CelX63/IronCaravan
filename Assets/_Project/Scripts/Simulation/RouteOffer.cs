namespace Game.Simulation
{
    public readonly struct RouteOffer
    {
        public RouteOffer(StationId destination, float profit)
        {
            Destination = destination;
            Profit = profit;
        }

        public StationId Destination { get; }
        public float Profit { get; }
    }
}
