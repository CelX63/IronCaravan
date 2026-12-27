using System;

namespace Game.Simulation
{
    public readonly struct StationId : IEquatable<StationId>
    {
        public StationId(int index) => Index = index;

        public int Index { get; }

        public bool Equals(StationId other) => Index == other.Index;

        public override bool Equals(object other) => other is StationId station && Equals(station);

        public override int GetHashCode() => Index;

        public override string ToString() => $"Station {Index}";
    }
}
