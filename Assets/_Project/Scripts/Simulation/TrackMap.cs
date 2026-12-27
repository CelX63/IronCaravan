using System;
using System.Collections.Generic;

namespace Game.Simulation
{
    public sealed class TrackMap
    {
        private const char CliffMark = '#';
        private const char GapMark = '~';

        private readonly TerrainKind[] _terrain;
        private readonly TrackSides[] _track;
        private readonly GridCell _start;
        private readonly GridCell _goal;
        private int _trackCount;

        public TrackMap(IReadOnlyList<string> rowsFromNorth, int startRow, int goalRow, int trackLimit = 0)
        {
            Rows = rowsFromNorth.Count;
            Columns = rowsFromNorth[0].Length;
            _terrain = new TerrainKind[Columns * Rows];
            _track = new TrackSides[Columns * Rows];
            _start = new GridCell(0, startRow);
            _goal = new GridCell(Columns - 1, goalRow);
            TrackLimit = trackLimit;
            for (int row = 0; row < Rows; row++)
                ReadRow(row, rowsFromNorth[Rows - 1 - row]);
        }

        public event Action<GridCell> Changed;

        public int Columns { get; }
        public int Rows { get; }
        public int TrackLimit { get; set; }

        public int TrackLeft => TrackLimit - _trackCount;

        public TrackSides TrackAt(GridCell cell) => _track[IndexOf(cell)];

        public TerrainKind TerrainAt(GridCell cell) => _terrain[IndexOf(cell)];

        public bool Contains(GridCell cell) =>
            cell.Column >= 0 && cell.Column < Columns && cell.Row >= 0 && cell.Row < Rows;

        public bool CanLay(GridCell cell, TrackSides track)
        {
            if (!Contains(cell) || TrackAt(cell) == track || !FitsTerrain(TerrainAt(cell), track))
                return false;
            return TrackAt(cell) != TrackSides.None || TrackLeft > 0;
        }

        public bool CanClear(GridCell cell) => Contains(cell) && TrackAt(cell) != TrackSides.None;

        public void SetTrack(GridCell cell, TrackSides track)
        {
            int index = IndexOf(cell);
            if (_track[index] != TrackSides.None)
                _trackCount--;
            if (track != TrackSides.None)
                _trackCount++;
            _track[index] = track;
            Changed?.Invoke(cell);
        }

        public bool IsRouteOpen()
        {
            GridCell cell = _start;
            TrackSides entry = TrackSides.West;
            while (Contains(cell) && (TrackAt(cell) & entry) != 0)
            {
                TrackSides exit = TrackAt(cell) ^ entry;
                if (cell.Equals(_goal) && exit == TrackSides.East)
                    return true;
                cell = cell.Next(exit);
                entry = Opposite(exit);
            }
            return false;
        }

        private void ReadRow(int row, string marks)
        {
            for (int column = 0; column < Columns; column++)
                _terrain[IndexOf(new GridCell(column, row))] = ReadTerrain(marks[column]);
        }

        private static TerrainKind ReadTerrain(char mark) => mark switch
        {
            CliffMark => TerrainKind.Cliff,
            GapMark => TerrainKind.Gap,
            _ => TerrainKind.Ground
        };

        private static bool FitsTerrain(TerrainKind terrain, TrackSides track) => terrain switch
        {
            TerrainKind.Cliff => false,
            TerrainKind.Gap => track is TrackSides.NorthSouth or TrackSides.EastWest,
            _ => true
        };

        private static TrackSides Opposite(TrackSides side) => side switch
        {
            TrackSides.North => TrackSides.South,
            TrackSides.South => TrackSides.North,
            TrackSides.East => TrackSides.West,
            _ => TrackSides.East
        };

        private int IndexOf(GridCell cell) => cell.Row * Columns + cell.Column;
    }
}
