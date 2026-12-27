using System;
using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class TrackEditorTests : WorldTestFixture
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

        private Mouse _mouse;
        private TrackEditorMode _mode;
        private TrackEditorView _editor;
        private Camera _camera;
        private TMP_Text _sign;
        private TrackSides _selectedTrack;

        public override void Setup()
        {
            base.Setup();
            _mouse = InputSystem.AddDevice<Mouse>();
            _selectedTrack = TrackSides.EastWest;
        }

        [UnityTest]
        public IEnumerator ToggleKey_SwitchesBetweenJourneyAndEditor()
        {
            yield return OpenEditor();
            Assert.That(_mode.IsEditing, Is.True);
            Assert.That(Locomotive.enabled, Is.False);
            Assert.That(Camera.main, Is.Not.SameAs(_camera));
            Assert.That(_camera.isActiveAndEnabled, Is.True);

            yield return Tap(Keyboard.tKey);
            Assert.That(Locomotive.enabled, Is.True);
            Assert.That(_editor.enabled, Is.False);
            Assert.That(_camera.isActiveAndEnabled, Is.False);
        }

        [UnityTest]
        public IEnumerator Click_LaysTrackAndRightClickClearsIt()
        {
            yield return OpenEditor();
            int limit = _editor.TrackLeft;
            yield return Lay(FirstCell, TrackSides.NorthEast);
            Assert.That(_editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.NorthEast));
            Assert.That(_editor.TrackLeft, Is.EqualTo(limit - 1));

            yield return Tap(_mouse.rightButton);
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
        public IEnumerator Canyon_IsSolvedWithTheGivenTrack()
        {
            yield return OpenEditor();
            string brokenLine = _sign.text;
            foreach ((int column, int row, TrackSides track) in Solution)
            {
                Assert.That(_editor.IsRouteOpen, Is.False);
                yield return Lay(new GridCell(column, row), track);
            }
            Assert.That(_editor.TrackLeft, Is.EqualTo(0));
            Assert.That(_editor.IsRouteOpen, Is.True);
            Assert.That(_sign.text, Is.Not.EqualTo(brokenLine));

            foreach ((int _, int _, TrackSides _) in Solution)
                yield return TapWithCtrl(Keyboard.zKey);
            Assert.That(_sign.text, Is.EqualTo(brokenLine));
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

        private IEnumerator OpenEditor()
        {
            yield return LoadWorld();
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.TryGetComponent(out TrackEditorMode mode))
                    _mode = mode;
                if (root.GetComponentInChildren<TrackEditorView>() is not { } editor)
                    continue;
                _editor = editor;
                _camera = root.GetComponentInChildren<Camera>();
                _sign = root.GetComponentInChildren<TMP_Text>();
            }
            yield return Tap(Keyboard.tKey);
        }

        private IEnumerator Lay(GridCell cell, TrackSides track)
        {
            PointAt(cell);
            while (_selectedTrack != track)
            {
                yield return Tap(Keyboard.rKey);
                _selectedTrack = TurnOrder[(Array.IndexOf(TurnOrder, _selectedTrack) + 1) % TurnOrder.Length];
            }
            yield return Tap(_mouse.leftButton);
        }

        private void PointAt(GridCell cell)
        {
            Vector3 center = _editor.transform.TransformPoint(_editor.CenterOf(cell));
            Set(_mouse.position, (Vector2)_camera.WorldToScreenPoint(center));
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
