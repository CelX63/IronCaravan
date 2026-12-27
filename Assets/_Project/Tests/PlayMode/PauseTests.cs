using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class PauseTests : MenuTestFixture
    {
        private static readonly GridCell FirstCell = new(0, 1);
        private static readonly GridCell SecondCell = new(1, 1);

        [UnityTest]
        public IEnumerator Esc_StopsTheTrainAndResumesIt()
        {
            yield return LoadWorld();
            Press(Keyboard.wKey);
            yield return new WaitForSeconds(0.5f);
            Assert.That(Locomotive.Distance, Is.GreaterThan(0f));

            yield return Tap(Keyboard.escapeKey);
            float pausedAt = Locomotive.Distance;
            yield return Settle();
            Assert.That(InScene<UIScreen>().IsOpen, Is.True);
            Assert.That(FocusedButton, Is.EqualTo("ResumeButton"));
            Assert.That(Locomotive.Distance, Is.EqualTo(pausedAt));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<UIScreen>().IsVisible, Is.False);
            Assert.That(Locomotive.Distance, Is.GreaterThan(pausedAt));
        }

        [UnityTest]
        public IEnumerator Pause_IgnoresGameKeys()
        {
            yield return LoadWorld();
            TrainFollowView train = InScene<TrainFollowView>("Locomotive");
            int wagons = train.WagonCount;
            yield return Tap(Keyboard.escapeKey);
            yield return Tap(Keyboard.tKey);
            foreach (UnityEngine.InputSystem.Controls.KeyControl key in Keyboard.allKeys)
                if (key != null && IsGameKey(key.name))
                    yield return Tap(key);

            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.False);
            Assert.That(train.WagonCount, Is.EqualTo(wagons));
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
        }

        [UnityTest]
        public IEnumerator Pause_KeepsTheEditorAndItsHistory()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.tKey);
            TrackEditorView editor = InScene<TrackEditorView>();
            yield return ClickCell(editor, FirstCell);
            Assert.That(editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.EastWest));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            yield return ClickCell(editor, SecondCell);
            Assert.That(editor.TrackAt(SecondCell), Is.EqualTo(TrackSides.None));
            yield return Click("ResumeButton");
            yield return Settle();

            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.True);
            Assert.That(editor.enabled, Is.True);
            Assert.That(Locomotive.enabled, Is.False);
            Press(Keyboard.leftCtrlKey);
            yield return Tap(Keyboard.zKey);
            Release(Keyboard.leftCtrlKey);
            Assert.That(editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.None));
        }

        [UnityTest]
        public IEnumerator QuickEscPresses_LeaveOneConsistentState()
        {
            yield return LoadWorld();
            for (int i = 0; i < 5; i++)
                yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
            Assert.That(InScene<UIScreen>().IsOpen, Is.True);

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<GamePause>().IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator MainMenu_ReturnsToBootWithTimeRunning()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.escapeKey);
            yield return Tap(Keyboard.downArrowKey);
            yield return Tap(Keyboard.enterKey);
            yield return WaitForScene(SceneNames.Boot);

            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(FocusedButton, Is.EqualTo("StartButton"));
            yield return Tap(Keyboard.enterKey);
            yield return WaitForScene(SceneNames.World);
            yield return Tap(Keyboard.escapeKey);
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
        }

        [UnityTest]
        public IEnumerator Station_StopsWhilePaused()
        {
            yield return LoadScene(SceneNames.Station);
            PlatformView platform = InScene<PlatformView>();
            yield return new WaitUntil(() => platform.WaitingCount > 0);
            yield return Tap(Keyboard.escapeKey);
            yield return Tap(Keyboard.upArrowKey);
            Assert.That(platform.enabled, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            yield return Tap(Keyboard.spaceKey);
            yield return Settle();
            Assert.That(platform.enabled, Is.True);
            Assert.That(platform.BoardedCount, Is.EqualTo(0));
            yield return Tap(Keyboard.spaceKey);
            Assert.That(platform.BoardedCount, Is.EqualTo(1));
        }

        private static bool IsGameKey(string key) => key is "e" or "q" or "c" or "f" or "leftShift" or "1" or "2" or "r" or "z" or "y";

        private IEnumerator ClickCell(TrackEditorView editor, GridCell cell)
        {
            Camera view = InScene<Camera>("CanyonCamera");
            Set(Mouse.position, (Vector2)view.WorldToScreenPoint(editor.transform.TransformPoint(editor.CenterOf(cell))));
            yield return null;
            yield return Tap(Mouse.leftButton);
        }
    }
}
