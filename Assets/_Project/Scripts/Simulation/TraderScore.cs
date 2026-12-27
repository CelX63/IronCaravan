namespace Game.Simulation
{
    public readonly struct TraderScore
    {
        public TraderScore(string trader, int profit)
        {
            Trader = trader;
            Profit = profit;
        }

        public string Trader { get; }
        public int Profit { get; }
    }
}
