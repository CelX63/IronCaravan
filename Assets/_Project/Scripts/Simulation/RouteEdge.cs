namespace Game.Simulation
{
    public readonly struct RouteEdge
    {
        public RouteEdge(StationId to, float length, int line)
        {
            To = to;
            Length = length;
            Line = line;
        }

        public StationId To { get; }
        public float Length { get; }
        public int Line { get; }
    }
}
