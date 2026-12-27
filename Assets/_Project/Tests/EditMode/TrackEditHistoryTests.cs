using System;
using Game.Simulation;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class TrackEditHistoryTests
    {
        private const int Steps = 200;
        private const int Seed = 1887;

        private static readonly string[] OpenField = { "......", "......", "......", "......" };
        private static readonly GridCell Corner = new(0, 0);
        private static readonly TrackSides[] Tracks =
        {
            TrackSides.None, TrackSides.NorthSouth, TrackSides.EastWest, TrackSides.NorthEast,
            TrackSides.SouthEast, TrackSides.SouthWest, TrackSides.NorthWest
        };

        private TrackMap _map;
        private TrackEditHistory _history;

        [SetUp]
        public void SetUp()
        {
            _map = new TrackMap(OpenField, 0, 0, Steps);
            _history = new TrackEditHistory();
        }

        [Test]
        public void Undo_RestoresThePreviousTrack()
        {
            Lay(TrackSides.EastWest);
            Lay(TrackSides.NorthEast);
            _history.Undo();
            Assert.That(_map.TrackAt(Corner), Is.EqualTo(TrackSides.EastWest));
            _history.Undo();
            Assert.That(_map.TrackAt(Corner), Is.EqualTo(TrackSides.None));
        }

        [Test]
        public void Redo_RepeatsTheUndoneStep()
        {
            Lay(TrackSides.EastWest);
            _history.Undo();
            _history.Redo();
            Assert.That(_map.TrackAt(Corner), Is.EqualTo(TrackSides.EastWest));
        }

        [Test]
        public void Do_AfterUndo_StartsANewBranch()
        {
            Lay(TrackSides.EastWest);
            _history.Undo();
            Lay(TrackSides.NorthSouth);
            _history.Redo();
            Assert.That(_map.TrackAt(Corner), Is.EqualTo(TrackSides.NorthSouth));
        }

        [Test]
        public void UndoAndRedo_WithoutSteps_ChangeNothing()
        {
            _history.Undo();
            _history.Redo();
            Assert.That(_map.TrackLeft, Is.EqualTo(Steps));
        }

        [Test]
        public void Undo_TwoHundredSteps_RestoresTheMapExactly()
        {
            Lay(TrackSides.SouthEast);
            TrackSides[] initial = Snapshot();
            int initialTrackLeft = _map.TrackLeft;
            var random = new Random(Seed);
            for (int i = 0; i < Steps; i++)
            {
                var cell = new GridCell(random.Next(_map.Columns), random.Next(_map.Rows));
                _history.Do(new SetTrackCommand(_map, cell, Tracks[random.Next(Tracks.Length)]));
            }
            TrackSides[] edited = Snapshot();
            Assert.That(edited, Is.Not.EqualTo(initial));

            for (int i = 0; i < Steps; i++)
                _history.Undo();
            Assert.That(Snapshot(), Is.EqualTo(initial));
            Assert.That(_map.TrackLeft, Is.EqualTo(initialTrackLeft));

            for (int i = 0; i < Steps; i++)
                _history.Redo();
            Assert.That(Snapshot(), Is.EqualTo(edited));
        }

        private void Lay(TrackSides track) => _history.Do(new SetTrackCommand(_map, Corner, track));

        private TrackSides[] Snapshot()
        {
            var tracks = new TrackSides[_map.Columns * _map.Rows];
            for (int i = 0; i < tracks.Length; i++)
                tracks[i] = _map.TrackAt(new GridCell(i % _map.Columns, i / _map.Columns));
            return tracks;
        }
    }
}
