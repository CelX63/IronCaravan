namespace Game.Simulation
{
    public sealed class Passenger
    {
        public float Patience { get; internal set; }
        public int Place { get; internal set; }
        public bool IsVip { get; internal set; }
        public bool IsInLine { get; internal set; }
        public bool IsCancelled { get; internal set; }
    }
}
