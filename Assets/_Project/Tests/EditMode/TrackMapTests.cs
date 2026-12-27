using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class TrackMapTests
    {
        private const int TrackLimit = 4;

        private static readonly string[] Canyon =
        {
            "..#",
            ".~."
        };

        private TrackMap _map;

        [SetUp]
        public void SetUp() => _map = new TrackMap(Canyon, 0, 0, TrackLimit);

        [Test]
        public void Terrain_IsReadFromNorthToSouth()
        {
            Assert.That(_map.TerrainAt(new GridCell(1, 0)), Is.EqualTo(TerrainKind.Gap));
            Assert.That(_map.TerrainAt(new GridCell(2, 1)), Is.EqualTo(TerrainKind.Cliff));
            Assert.That(_map.TerrainAt(new GridCell(0, 1)), Is.EqualTo(TerrainKind.Ground));
        }

        [TestCase(0, 0, TrackSides.NorthEast, true)]
        [TestCase(1, 0, TrackSides.EastWest, true)]
        [TestCase(1, 0, TrackSides.NorthEast, false)]
        [TestCase(2, 1, TrackSides.EastWest, false)]
        [TestCase(-1, 0, TrackSides.EastWest, false)]
        [TestCase(0, 2, TrackSides.EastWest, false)]
        public void CanLay_FollowsTheTerrain(int column, int row, TrackSides track, bool expected) =>
            Assert.That(_map.CanLay(new GridCell(column, row), track), Is.EqualTo(expected));

        [Test]
        public void CanLay_WithoutTrackLeft_OnlyReplaces()
        {
            var map = new TrackMap(Canyon, 0, 0, 1);
            var first = new GridCell(0, 0);
            map.SetTrack(first, TrackSides.EastWest);

            Assert.That(map.CanLay(new GridCell(0, 1), TrackSides.EastWest), Is.False);
            Assert.That(map.CanLay(first, TrackSides.EastWest), Is.False);
            Assert.That(map.CanLay(first, TrackSides.NorthEast), Is.True);
        }

        [Test]
        public void SetTrack_CountsOnlyOccupiedCells()
        {
            var cell = new GridCell(0, 0);
            _map.SetTrack(cell, TrackSides.EastWest);
            _map.SetTrack(cell, TrackSides.NorthEast);
            Assert.That(_map.TrackLeft, Is.EqualTo(TrackLimit - 1));
            _map.SetTrack(cell, TrackSides.None);
            Assert.That(_map.TrackLeft, Is.EqualTo(TrackLimit));
            Assert.That(_map.CanClear(cell), Is.False);
        }

        [Test]
        public void IsRouteOpen_OnlyWhenEveryPieceConnects()
        {
            Assert.That(_map.IsRouteOpen(), Is.False);
            _map.SetTrack(new GridCell(0, 0), TrackSides.EastWest);
            _map.SetTrack(new GridCell(2, 0), TrackSides.EastWest);
            Assert.That(_map.IsRouteOpen(), Is.False);
            _map.SetTrack(new GridCell(1, 0), TrackSides.EastWest);
            Assert.That(_map.IsRouteOpen(), Is.True);
            _map.SetTrack(new GridCell(2, 0), TrackSides.NorthWest);
            Assert.That(_map.IsRouteOpen(), Is.False);
        }

        [Test]
        public void IsRouteOpen_FollowsCurves()
        {
            var map = new TrackMap(new[] { "..", ".." }, 0, 1, TrackLimit);
            map.SetTrack(new GridCell(0, 0), TrackSides.NorthWest);
            map.SetTrack(new GridCell(0, 1), TrackSides.SouthEast);
            map.SetTrack(new GridCell(1, 1), TrackSides.EastWest);
            Assert.That(map.IsRouteOpen(), Is.True);
        }
    }
}
