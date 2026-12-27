using System;

namespace Game.Simulation
{
    public readonly struct GridCell : IEquatable<GridCell>
    {
        public GridCell(int column, int row)
        {
            Column = column;
            Row = row;
        }

        public int Column { get; }
        public int Row { get; }

        public GridCell Next(TrackSides side) => side switch
        {
            TrackSides.North => new GridCell(Column, Row + 1),
            TrackSides.East => new GridCell(Column + 1, Row),
            TrackSides.South => new GridCell(Column, Row - 1),
            TrackSides.West => new GridCell(Column - 1, Row),
            _ => throw new ArgumentOutOfRangeException(nameof(side))
        };

        public bool Equals(GridCell other) => Column == other.Column && Row == other.Row;

        public override bool Equals(object other) => other is GridCell cell && Equals(cell);

        public override int GetHashCode() => HashCode.Combine(Column, Row);
    }
}
