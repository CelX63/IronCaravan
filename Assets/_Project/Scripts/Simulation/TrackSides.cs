using System;

namespace Game.Simulation
{
    [Flags]
    public enum TrackSides
    {
        None = 0,
        North = 1,
        East = 2,
        South = 4,
        West = 8,
        NorthSouth = North | South,
        EastWest = East | West,
        NorthEast = North | East,
        SouthEast = South | East,
        SouthWest = South | West,
        NorthWest = North | West
    }
}
