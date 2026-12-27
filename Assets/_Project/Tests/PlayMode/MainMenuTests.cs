using System;
using System.Collections;
using Game.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UI;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class MainMenuTests : MenuTestFixture
    {
        private const string MainMenu = "MainMenuScreen";
        private const string QuitConfirm = "QuitConfirmScreen";

        private int _loadedScenes;
        private int _quitConfirmations;

        [UnityTest]
        public IEnumerator Boot_OpensTheMainMenuWithStartFocused()
        {
            yield return LoadScene(SceneNames.Boot);

            Assert.That(InScene<UIScreen>(MainMenu).IsOpen, Is.True);
            Assert.That(InScene<UIScreen>(QuitConfirm).IsVisible, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("StartButton"));
        }

        [UnityTest]
        public IEnumerator Keys_MoveTheFocusAndStopAtTheEnds()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Tap(Keyboard.upArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("StartButton"));

            foreach (string button in new[] { "TrackEditorButton", "StationButton", "QuitButton", "QuitButton" })
            {
                yield return Tap(Keyboard.downArrowKey);
                Assert.That(FocusedButton, Is.EqualTo(button));
            }
            yield return Tap(Keyboard.wKey);
            Assert.That(FocusedButton, Is.EqualTo("StationButton"));
        }

        [UnityTest]
        public IEnumerator Quit_AsksFirstAndEscReturnsToTheMenu()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Click("QuitButton");
            yield return Settle();
            Assert.That(InScene<UIScreen>(QuitConfirm).IsOpen, Is.True);
            Assert.That(FocusedButton, Is.EqualTo("BackButton"));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<UIScreen>(QuitConfirm).IsVisible, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("QuitButton"));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<UIScreen>(MainMenu).IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator QuitConfirm_KeepsTheMenuBehindItOutOfReach()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Click("QuitButton");
            yield return Settle();
            yield return Click("StartButton");
            Assert.That(FocusedButton, Is.EqualTo("BackButton"));

            yield return Tap(Keyboard.leftArrowKey);
            yield return Tap(Keyboard.upArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("BackButton"));
            yield return Tap(Keyboard.enterKey);
            yield return Settle();
            Assert.That(FocusedButton, Is.EqualTo("QuitButton"));
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(SceneNames.Boot));
        }

        [UnityTest]
        public IEnumerator QuitConfirm_OnlyTheQuitButtonConfirms()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Click("QuitButton");
            yield return Settle();
            InScene<MainMenuPresenter>().enabled = false;
            _quitConfirmations = 0;
            QuitConfirmView view = InScene<QuitConfirmView>();
            view.QuitConfirmed += CountQuitConfirmation;

            yield return Tap(Keyboard.enterKey);
            Assert.That(_quitConfirmations, Is.EqualTo(0));
            yield return Tap(Keyboard.rightArrowKey);
            yield return Tap(Keyboard.enterKey);
            Assert.That(_quitConfirmations, Is.EqualTo(1));
            view.QuitConfirmed -= CountQuitConfirmation;
        }

        [UnityTest]
        public IEnumerator Start_OpensTheJourneyOnceEvenWhenPressedTwice()
        {
            yield return LoadScene(SceneNames.Boot);
            _loadedScenes = 0;
            SceneManager.sceneLoaded += CountLoadedScene;
            MenuButton start = InScene<MenuButton>("StartButton");
            start.onClick.Invoke();
            start.onClick.Invoke();
            yield return WaitForScene(SceneNames.World);
            SceneManager.sceneLoaded -= CountLoadedScene;

            Assert.That(_loadedScenes, Is.EqualTo(1));
            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.False);
        }

        [UnityTest]
        public IEnumerator TrackEditor_OpensTheWorldInTheEditorOnlyOnce()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Click("TrackEditorButton");
            yield return WaitForScene(SceneNames.World);
            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.True);
            Assert.That(InScene<TrackEditorView>().enabled, Is.True);

            yield return LoadScene(SceneNames.World);
            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.False);
        }

        [UnityTest]
        public IEnumerator Station_OpensWithSpace()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Tap(Keyboard.sKey);
            yield return Tap(Keyboard.sKey);
            yield return Tap(Keyboard.spaceKey);
            yield return WaitForScene(SceneNames.Station);

            Assert.That(InScene<PlatformView>().BoardedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Pointer_MovesTheFocusSoOnlyOneArrowShows()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Hover("StationButton");
            Assert.That(FocusedButton, Is.EqualTo("StationButton"));
            Assert.That(VisibleParts("Arrow"), Is.EqualTo(1));
            Assert.That(VisibleParts("FocusFrame"), Is.EqualTo(0));

            yield return Tap(Keyboard.upArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("TrackEditorButton"));
            Assert.That(VisibleParts("Arrow"), Is.EqualTo(1));
            Assert.That(VisibleParts("FocusFrame"), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ScreenMotion_DoesNotAllocate()
        {
            yield return LoadScene(SceneNames.Boot);
            UIScreen screen = InScene<UIScreen>(MainMenu);
            screen.Open();
            Action runUpdate = MessageOf(screen, "Update");
            runUpdate();

            Assert.That(() => runUpdate(), Is.Not.AllocatingGCMemory());
        }

        [UnityTest]
        public IEnumerator ScreenClosing_DoesNotAllocate()
        {
            yield return LoadScene(SceneNames.Boot);
            UIScreen screen = InScene<UIScreen>(MainMenu);
            Action runUpdate = MessageOf(screen, "Update");
            screen.Close();
            runUpdate();

            Assert.That(() =>
            {
                while (screen.IsVisible)
                    runUpdate();
            }, Is.Not.AllocatingGCMemory());
        }

        private static int VisibleParts(string part)
        {
            int visible = 0;
            foreach (Image image in InScene<UIScreen>(MainMenu).GetComponentsInChildren<Image>())
                if (image.name == part && image.enabled)
                    visible++;
            return visible;
        }

        private void CountLoadedScene(Scene scene, LoadSceneMode mode) => _loadedScenes++;

        private void CountQuitConfirmation() => _quitConfirmations++;
    }
}
