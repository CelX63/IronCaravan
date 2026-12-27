using System;
using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class TrackEditorTests : MenuTestFixture
    {
        private static readonly GridCell FirstCell = new(0, 1);
        private static readonly (int Column, int Row, TrackSides Track)[] Solution =
        {
            (0, 1, TrackSides.EastWest), (1, 1, TrackSides.EastWest), (2, 1, TrackSides.NorthWest),
            (2, 2, TrackSides.NorthSouth), (2, 3, TrackSides.NorthSouth), (2, 4, TrackSides.SouthEast),
            (3, 4, TrackSides.EastWest), (4, 4, TrackSides.EastWest), (5, 4, TrackSides.NorthWest),
            (5, 5, TrackSides.SouthEast), (6, 5, TrackSides.EastWest), (7, 5, TrackSides.EastWest),
            (8, 5, TrackSides.EastWest)
        };
        private static readonly TrackSides[] TurnOrder =
        {
            TrackSides.EastWest, TrackSides.NorthSouth, TrackSides.NorthEast,
            TrackSides.SouthEast, TrackSides.SouthWest, TrackSides.NorthWest
        };

        private TrackEditorView _editor;
        private Camera _camera;
        private TMP_Text _sign;
        private TrackSides _selectedTrack;

        public override void Setup()
        {
            base.Setup();
            _selectedTrack = TrackSides.EastWest;
        }

        [UnityTest]
        public IEnumerator Journey_LeavesTheCanyonClosed()
        {
            yield return LoadWorld();
            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.False);
            Assert.That(InScene<Camera>("CanyonCamera").isActiveAndEnabled, Is.False);
            Assert.That(Locomotive.enabled, Is.True);
        }

        [UnityTest]
        public IEnumerator Canyon_StopsTheJourneyAndShowsItsOwnCamera()
        {
            yield return OpenEditor();
            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.True);
            Assert.That(InScene<LocomotiveController>().enabled, Is.False);
            Assert.That(InScene<GameScreens>().enabled, Is.False);
            Assert.That(InScene<JourneyBarView>().GetComponentInChildren<Canvas>().enabled, Is.False);
            Assert.That(Camera.main, Is.Null);
            Assert.That(_camera.isActiveAndEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator Track_RunsOutAtTheBoughtAmount()
        {
            yield return OpenEditor(tiles: 1);
            yield return Lay(FirstCell, TrackSides.EastWest);
            Assert.That(_editor.TrackLeft, Is.EqualTo(0));
            yield return Lay(new GridCell(1, 1), TrackSides.EastWest);
            Assert.That(_editor.TrackAt(new GridCell(1, 1)), Is.EqualTo(TrackSides.None));
        }

        [UnityTest]
        public IEnumerator Click_LaysTrackAndRightClickClearsIt()
        {
            yield return OpenEditor();
            int limit = _editor.TrackLeft;
            yield return Lay(FirstCell, TrackSides.NorthEast);
            Assert.That(_editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.NorthEast));
            Assert.That(_editor.TrackLeft, Is.EqualTo(limit - 1));

            yield return Tap(Mouse.rightButton);
            Assert.That(_editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.None));
            Assert.That(_editor.TrackLeft, Is.EqualTo(limit));
        }

        [UnityTest]
        public IEnumerator CtrlZAndCtrlY_StepThroughTheHistory()
        {
            yield return OpenEditor();
            yield return Lay(FirstCell, TrackSides.EastWest);
            yield return Tap(Keyboard.zKey);
            Assert.That(_editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.EastWest));

            yield return TapWithCtrl(Keyboard.zKey);
            Assert.That(_editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.None));
            yield return TapWithCtrl(Keyboard.yKey);
            Assert.That(_editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.EastWest));
        }

        [UnityTest]
        public IEnumerator Canyon_IsSolvedWithTheGivenTrackAndStaysBuilt()
        {
            yield return OpenEditor();
            foreach ((int column, int row, TrackSides track) in Solution)
            {
                Assert.That(Expedition.IsCanyonOpen, Is.False);
                Assert.That(_sign.text, Does.StartWith("TRACK LEFT"));
                yield return Lay(new GridCell(column, row), track);
            }
            Assert.That(_editor.TrackLeft, Is.EqualTo(0));
            Assert.That(Expedition.IsCanyonOpen, Is.True);
            Assert.That(_sign.text, Does.StartWith("LINE CONNECTED"));

            yield return TapWithCtrl(Keyboard.zKey);
            Assert.That(_editor.IsRouteOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator Update_WhileHovering_DoesNotAllocate()
        {
            yield return OpenEditor();
            PointAt(FirstCell);
            yield return null;
            Action runUpdate = MessageOf(_editor, "Update");
            runUpdate();

            Assert.That(() => runUpdate(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator OpenEditor(int tiles = 13)
        {
            Expedition = CreateExpeditionAtCanyon(tiles);
            yield return LoadGameScene(SceneNames.World);
            _editor = InScene<TrackEditorView>();
            _camera = InScene<Camera>("CanyonCamera");
            _sign = InScene<CanyonSignView>().GetComponentInChildren<TMP_Text>();
            yield return null;
        }

        private IEnumerator Lay(GridCell cell, TrackSides track)
        {
            PointAt(cell);
            while (_selectedTrack != track)
            {
                yield return Tap(Keyboard.rKey);
                _selectedTrack = TurnOrder[(Array.IndexOf(TurnOrder, _selectedTrack) + 1) % TurnOrder.Length];
            }
            yield return Tap(Mouse.leftButton);
        }

        private void PointAt(GridCell cell)
        {
            Vector3 center = _editor.transform.TransformPoint(_editor.CenterOf(cell));
            Set(Mouse.position, (Vector2)_camera.WorldToScreenPoint(center));
        }

        private IEnumerator TapWithCtrl(ButtonControl key)
        {
            Press(Keyboard.leftCtrlKey);
            yield return Tap(key);
            Release(Keyboard.leftCtrlKey);
            yield return null;
        }
    }
}
