using System;
using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class GameLoopTests : MenuTestFixture
    {
        private const float FastForward = 6f;
        private const float LongestWait = 60f;

        [UnityTest]
        public IEnumerator OnePlay_LeadsThroughTheWholeLoopAndBackToTheMenu()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Tap(Keyboard.enterKey);
            yield return WaitForScene(SceneNames.Station);
            yield return BoardPassengers(2);

            yield return TravelTo("IRON GATE");
            Assert.That(Label("ArrivalCity"), Is.EqualTo("IRON GATE"));
            Assert.That(Label("FARESHeader"), Is.EqualTo("2 FARES"));
            Assert.That(Label("FARESValue"), Is.EqualTo("18"));
            yield return Tap(Keyboard.enterKey);
            yield return Settle();
            Assert.That(Label("CityName"), Is.EqualTo("IRON\nGATE"));
            Assert.That(FocusedButton, Is.EqualTo("DepartButton"));

            yield return TravelTo("SALT JUNCTION");
            Assert.That(Label("ArrivalCity"), Is.EqualTo("SALT JUNCTION"));
            Assert.That(SceneManager.sceneCount, Is.EqualTo(2));

            yield return Tap(Keyboard.escapeKey);
            yield return Click("MainMenuButton");
            yield return WaitForScene(SceneNames.Boot);
            Assert.That(SceneManager.sceneCount, Is.EqualTo(1));
            Assert.That(FocusedButton, Is.EqualTo("StartButton"));
        }

        [UnityTest]
        public IEnumerator Journey_ShowsTheRouteAndTheTrain()
        {
            Destination = EastPort;
            yield return LoadWorld(WagonKind.Armored, WagonKind.Cargo);
            Assert.That(Label("StripStart"), Is.EqualTo("SALT JUNCTION"));
            Assert.That(Label("StripDestination"), Is.EqualTo("EAST PORT"));
            Assert.That(Label("StripNext"), Is.EqualTo("NEXT NORTH MINE - 8 MIN"));
            Assert.That(Label("StripTrain"), Is.EqualTo("0 PASSENGERS - 2 WAGONS"));

            Locomotive.Restore(Locomotive.Distance + Balance.MetersPerMinute * 10f, 0f);
            yield return null;
            Assert.That(Label("StripNext"), Is.EqualTo("NEXT DUST WELLS - 4 MIN"));
        }

        [UnityTest]
        public IEnumerator WagonsCutOnTheWay_AreLostOnArrival()
        {
            Destination = IronGate;
            Expedition expedition = null;
            yield return LoadWorld(WagonKind.Armored, WagonKind.Cargo);
            expedition = Expedition;
            Assert.That(Locomotive.GetComponent<TrainFollowView>().TryCut(wagonsKept: 1), Is.True);
            Locomotive.Restore(Locomotive.Distance + expedition.Journey.Duration * Balance.MetersPerMinute, 0f);
            yield return WaitUntil(() => expedition.HasArrived);
            Assert.That(expedition.City, Is.EqualTo(new StationId(IronGate)));
            Assert.That(expedition.LastArrival.WagonsLost, Is.EqualTo(1));
            Assert.That(expedition.Train.WagonAt(0).Kind, Is.EqualTo(WagonKind.Armored));
        }

        [UnityTest]
        public IEnumerator Track_IsLongEnoughForEveryRoute()
        {
            yield return LoadWorld();
            float room = Track.CalculateLength() - Locomotive.Distance;
            for (int from = 0; from < Balance.Map.StationCount; from++)
                for (int to = 0; to < Balance.Map.StationCount; to++)
                    Assert.That(LongestTrip(from, to) * Balance.MetersPerMinute, Is.LessThan(room));
        }

        [UnityTest]
        public IEnumerator Boiler_MakesTheTrainFaster()
        {
            yield return LoadWorld();
            Assert.That(Locomotive.PowerFactor, Is.EqualTo(1f));

            Expedition expedition = CreateExpeditionWith(300);
            yield return LoadStation(expedition);
            yield return Click("WorkshopButton");
            yield return Settle();
            yield return Click("BuyBoiler");
            expedition.PlanRouteTo(new StationId(IronGate));
            expedition.Depart();
            yield return LoadGameScene(SceneNames.World);
            yield return null;
            Assert.That(InScene<LocomotiveController>().PowerFactor, Is.EqualTo(1.25f));
        }

        [UnityTest]
        public IEnumerator BoughtGoods_AreSoldInTheNextCity()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Tap(Keyboard.enterKey);
            yield return WaitForScene(SceneNames.Station);
            yield return Click("MarketButton");
            yield return Settle();
            yield return Click("AutoLoadButton");
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();

            yield return TravelTo("IRON GATE");
            yield return Tap(Keyboard.enterKey);
            yield return Settle();
            yield return Click("MarketButton");
            yield return Settle();
            yield return Click("SellAllButton");
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(Label("GOLDValue"), Is.EqualTo("139"));
        }

        [UnityTest]
        public IEnumerator Journey_DoesNotAllocateWhileMoving()
        {
            yield return LoadWorld(WagonKind.Armored, WagonKind.Cargo);
            yield return new WaitForSeconds(0.2f);
            Action updateJourney = MessageOf(InScene<JourneyDirector>(), "Update");
            Action moveCamera = MessageOf(InScene<TrainCamera>(), "LateUpdate");
            updateJourney();
            moveCamera();
            Assert.That(() => updateJourney(), Is.Not.AllocatingGCMemory());
            Assert.That(() => moveCamera(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator BoardPassengers(int count)
        {
            PlatformView platform = InScene<PlatformView>();
            Time.timeScale = FastForward;
            yield return WaitUntil(() => platform.WaitingCount >= count);
            Time.timeScale = 1f;
            for (int i = 0; i < count; i++)
                yield return Click("BoardButton");
            Assert.That(Label("PASSENGERSValue"), Is.EqualTo($"{count} OF 8"));
        }

        private IEnumerator TravelTo(string city)
        {
            yield return Click("DepartButton");
            yield return Settle();
            var marker = (RectTransform)InScene<StationMarker>("Station " + city).transform;
            Set(Mouse.position, (Vector2)marker.TransformPoint(marker.rect.center));
            yield return null;
            yield return null;
            yield return Tap(Mouse.leftButton);
            yield return Click("RouteMapDepartButton");
            yield return WaitForScene(SceneNames.World);

            InScene<BanditWaveSpawner>().enabled = false;
            Press(Keyboard.wKey);
            Time.timeScale = FastForward;
            yield return WaitForScene(SceneNames.Station);
            Release(Keyboard.wKey);
            Time.timeScale = 1f;
            yield return Settle();
        }

        private static float LongestTrip(int from, int to)
        {
            Expedition expedition = CreateExpedition();
            float longest = 0f;
            for (int second = 0; second < 60; second++)
            {
                expedition.Storms.Tick(1f);
                var route = new FastestRoute(Balance.Map.CreateMap(), expedition.Weather);
                route.Find(new StationId(from), new StationId(to));
                if (route.StopCount > 1)
                    longest = Mathf.Max(longest, new Journey(route, Balance.Map.CreateMap()).Duration);
            }
            return longest;
        }

        private static IEnumerator WaitUntil(Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + LongestWait;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline));
                yield return null;
            }
        }
    }
}
