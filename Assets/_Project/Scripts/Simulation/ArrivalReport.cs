namespace Game.Simulation
{
    public readonly struct ArrivalReport
    {
        public ArrivalReport(int passengers, int fareIncome, int vips, int vipIncome, int wagonsLost)
        {
            Passengers = passengers;
            FareIncome = fareIncome;
            Vips = vips;
            VipIncome = vipIncome;
            WagonsLost = wagonsLost;
        }

        public int Passengers { get; }
        public int FareIncome { get; }
        public int Vips { get; }
        public int VipIncome { get; }
        public int WagonsLost { get; }
        public int Income => FareIncome + VipIncome;
    }
}
