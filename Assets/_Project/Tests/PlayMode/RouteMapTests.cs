using System.Collections;
using System.Collections.Generic;
using Game.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class RouteMapTests : MenuTestFixture
    {
        private const string Map = "RouteMapScreen";
        private const string Back = "RouteMapBackButton";
        private const string Depart = "RouteMapDepartButton";
        private const float FrameTime = 1f / 30f;

        public override void TearDown()
        {
            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator Depart_OpensTheMapAndBothWaysOutReturnToThePanel()
        {
            yield return OpenMap();
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
            Assert.That(FocusedButton, Is.EqualTo(Depart));
            yield return Tap(Keyboard.escapeKey);
            yield return AssertClosed();

            yield return Tap(Keyboard.enterKey);
            yield return Settle();
            yield return Click(Back);
            yield return AssertClosed();
        }

        [UnityTest]
        public IEnumerator OldBridge_HasNoTrackUntilTheCanyonIsBuilt()
        {
            yield return OpenMap();
            Assert.That(InScene<TMP_Text>("BuildHint").enabled, Is.True);
            yield return ClickStation("OLD BRIDGE");
            Assert.That(Label("Duration"), Is.EqualTo("NO ROUTE"));
            Assert.That(InScene<MenuButton>(Depart).interactable, Is.False);
            yield return ClickStation("COAL HILL");
            Assert.That(InScene<MenuButton>(Depart).interactable, Is.True);
        }

        [UnityTest]
        public IEnumerator Map_StartsAtTheCityTheTrainIsIn()
        {
            yield return LoadStation();
            Expedition.PlanRouteTo(new StationId(IronGate));
            Expedition.Depart();
            Expedition.Arrive(new RingQueue<int>(1));
            yield return LoadGameScene(SceneNames.Station);
            yield return Settle();
            yield return Click("EnterStationButton");
            yield return Settle();
            yield return Tap(Keyboard.enterKey);
            yield return Settle();
            Assert.That(Label("StartName"), Is.EqualTo("IRON GATE"));
            Assert.That(InScene<StationMarker>("Station IRON GATE").interactable, Is.False);
            yield return ClickStation("SALT JUNCTION");
            Assert.That(Label("Duration"), Is.EqualTo("9 MIN"));
            yield return Tap(Keyboard.rightArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("Station COAL HILL"));
        }

        [UnityTest]
        public IEnumerator FastestRoute_FollowsTheStorms()
        {
            yield return LoadStation();
            float start = Time.time - Time.timeSinceLevelLoad;
            yield return AssertRouteAt(start + 5f, "23 MIN", "NORTH MINE", "DUST WELLS", "EAST PORT");
            yield return AssertRouteAt(start + 25f, "26 MIN", "IRON GATE", "DUST WELLS", "EAST PORT");
            yield return AssertRouteAt(start + 42f, "35 MIN", "IRON GATE", "DUST WELLS", "EAST PORT");
            yield return AssertRouteAt(start + 55f, "23 MIN", "NORTH MINE", "DUST WELLS", "EAST PORT");
        }

        [UnityTest]
        public IEnumerator ArrowKeys_WalkTheMapAndReturnToTheButton()
        {
            yield return OpenMap();
            yield return Tap(Keyboard.leftArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("Station EAST PORT"));
            yield return Tap(Keyboard.leftArrowKey);
            AssertRoute("18 MIN", "IRON GATE", "COAL HILL");
            yield return Tap(Keyboard.sKey);
            Assert.That(Label("Duration"), Is.EqualTo("NO ROUTE"));
            yield return Tap(Keyboard.rightArrowKey);
            yield return Tap(Keyboard.rightArrowKey);
            Assert.That(FocusedButton, Is.EqualTo(Depart));
            Assert.That(Label("DestinationName"), Is.EqualTo("EAST PORT"));
        }

        [UnityTest]
        public IEnumerator Click_ChoosesTheDestinationAndTheChoiceIsKept()
        {
            yield return OpenMap();
            yield return ClickStation("COAL HILL");
            AssertRoute("18 MIN", "IRON GATE", "COAL HILL");
            yield return ClickStation("SALT JUNCTION");
            Assert.That(Label("DestinationName"), Is.EqualTo("COAL HILL"));
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            yield return Tap(Keyboard.enterKey);
            Assert.That(Label("DestinationName"), Is.EqualTo("COAL HILL"));
        }

        [UnityTest]
        public IEnumerator EveryDestination_FitsTheStopList()
        {
            yield return OpenMap();
            foreach (string station in new[] { "NORTH MINE", "IRON GATE", "RED CANYON", "DUST WELLS", "COAL HILL", "EAST PORT" })
            {
                yield return ClickStation(station);
                List<string> stops = ShownStops();
                Assert.That(stops[0], Is.EqualTo("SALT JUNCTION"));
                Assert.That(stops[^1], Is.EqualTo(station));
            }
        }

        private static bool IsOpen => InScene<UIScreen>(Map).IsOpen;

        private IEnumerator OpenMap()
        {
            yield return LoadStation();
            yield return Tap(Keyboard.enterKey);
            Assert.That(IsOpen, Is.True);
            yield return Settle();
        }

        private static IEnumerator AssertClosed()
        {
            yield return Settle();
            Assert.That(InScene<UIScreen>(Map).IsVisible, Is.False);
            Assert.That(InScene<GamePause>().IsPaused, Is.False);
        }

        private IEnumerator ClickStation(string station)
        {
            var marker = (RectTransform)InScene<StationMarker>("Station " + station).transform;
            Set(Mouse.position, (Vector2)marker.TransformPoint(marker.rect.center));
            yield return null;
            yield return null;
            yield return Tap(Mouse.leftButton);
        }

        private IEnumerator AssertRouteAt(float time, string duration, params string[] stops)
        {
            Time.captureDeltaTime = FrameTime;
            yield return new WaitForSeconds(time - Time.time);
            Time.captureDeltaTime = 0f;
            yield return Tap(Keyboard.enterKey);
            AssertRoute(duration, stops);
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
        }

        private static void AssertRoute(string duration, params string[] stops)
        {
            Assert.That(Label("Duration"), Is.EqualTo(duration));
            var expected = new List<string> { "SALT JUNCTION" };
            expected.AddRange(stops);
            Assert.That(ShownStops(), Is.EqualTo(expected));
        }

        private static List<string> ShownStops()
        {
            var names = new List<string>();
            foreach (RouteStopView stop in InScene<UIScreen>(Map).GetComponentsInChildren<RouteStopView>())
                names.Add(stop.StationName);
            return names;
        }
    }
}
