using System.Collections;
using Game.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class PauseTests : MenuTestFixture
    {
        [UnityTest]
        public IEnumerator Esc_StopsTheTrainAndResumesIt()
        {
            yield return LoadWorld();
            float start = Locomotive.Distance;
            Press(Keyboard.wKey);
            yield return new WaitForSeconds(0.5f);
            Assert.That(Locomotive.Distance, Is.GreaterThan(start));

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
            foreach (UnityEngine.InputSystem.Controls.KeyControl key in Keyboard.allKeys)
                if (key != null && IsGameKey(key.name))
                    yield return Tap(key);

            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.False);
            Assert.That(train.WagonCount, Is.EqualTo(wagons));
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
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
            yield return WaitForScene(SceneNames.Station);
            yield return Tap(Keyboard.escapeKey);
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
        }

        [UnityTest]
        public IEnumerator Station_StopsWhilePausedAndReturnsToThePanel()
        {
            yield return LoadStation();
            PlatformView platform = InScene<PlatformView>();
            Assert.That(FocusedButton, Is.EqualTo("DepartButton"));
            yield return Tap(Keyboard.escapeKey);
            Assert.That(platform.enabled, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            yield return Tap(Keyboard.spaceKey);
            yield return Settle();
            Assert.That(platform.enabled, Is.True);
            Assert.That(FocusedButton, Is.EqualTo("DepartButton"));
            yield return Click("PauseButton");
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
        }

        private static bool IsGameKey(string key) => key is "e" or "q" or "c" or "f" or "leftShift" or "r" or "z" or "y";
    }
}
