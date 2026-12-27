using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Game.Runtime;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class StationTests : MenuTestFixture
    {
        private const float FastForward = 8f;
        private const float Timeout = 60f;
        private const float PlaceTolerance = 0.001f;
        private const int WagonSeats = 8;
        private const int PlatformPlaces = 8;

        private PlatformView _platform;
        private TelegraphFeed _telegraph;
        private TMP_Text _board;

        [UnityTest]
        public IEnumerator Passengers_LineUpInArrivalOrder()
        {
            yield return OpenStation();
            yield return WaitFor(() => _platform.WaitingCount == 3);
            yield return new WaitForSeconds(6f);

            foreach (PassengerView view in ActivePassengers())
                if (view.Passenger.IsInLine && view.Passenger.Place < 3)
                    Assert.That(DistanceToPlace(view), Is.LessThan(PlaceTolerance));
        }

        [UnityTest]
        public IEnumerator BoardButton_SendsTheFirstPassengerToTheWagon()
        {
            yield return OpenStation();
            yield return WaitFor(() => _platform.WaitingCount == 2);
            PassengerView first = ActivePassengers().Find(view => view.Passenger.Place == 0);

            yield return TapBoard();

            Assert.That(Expedition.Train.TravellerCount, Is.EqualTo(1));
            Assert.That(first.Passenger.IsInLine, Is.False);
            Assert.That(first.Passenger.IsCancelled, Is.False);
            yield return WaitFor(() => first.transform.position == _platform.WagonDoorPosition || !first.isActiveAndEnabled);
        }

        [UnityTest]
        public IEnumerator BoardButton_StopsWhenTheWagonIsFull()
        {
            yield return OpenStation();
            for (int i = 0; i < WagonSeats; i++)
            {
                yield return WaitFor(() => _platform.WaitingCount > 0);
                yield return TapBoard();
            }
            yield return WaitFor(() => _platform.WaitingCount > 0);
            yield return TapBoard();

            Assert.That(Expedition.Train.TravellerCount, Is.EqualTo(WagonSeats));
            Assert.That(_platform.WaitingCount, Is.GreaterThan(0));
            Assert.That(InScene<MenuButton>("BoardButton").interactable, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("DepartButton"));
            Assert.That(Label("PASSENGERSValue"), Is.EqualTo("8 OF 8"));
        }

        [UnityTest]
        public IEnumerator ImpatientPassengers_WalkAwayAndReturnToThePool()
        {
            yield return OpenStation();
            int pooled = _platform.GetComponentsInChildren<PassengerView>(true).Length;
            PassengerView leaver = null;
            yield return WaitFor(() => (leaver = ActivePassengers().Find(view => view.Passenger.IsCancelled)) != null);
            yield return new WaitForSeconds(60f);

            Assert.That(_platform.WaitingCount, Is.LessThanOrEqualTo(PlatformPlaces + 1));
            Assert.That(_platform.GetComponentsInChildren<PassengerView>(true).Length, Is.EqualTo(pooled));
        }

        [UnityTest]
        public IEnumerator Governor_JumpsTheLineAndBoardsFirst()
        {
            yield return OpenStation();
            PassengerView governor = null;
            yield return WaitFor(() => (governor = FindGovernor()) != null);
            PassengerView first = ActivePassengers().Find(view => !view.Passenger.IsVip && view.Passenger.Place == 1);
            Assert.That(governor.Passenger.Place, Is.EqualTo(0));
            Assert.That(first, Is.Not.Null);
            yield return WaitFor(() => governor.transform.position == _platform.PlaceInLine(0));

            yield return TapBoard();
            Assert.That(governor.Passenger.IsInLine, Is.False);
            Assert.That(governor.Passenger.IsCancelled, Is.False);
            yield return WaitFor(() => !governor.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Governor_LeavesWhenKeptWaitingAndComesBack()
        {
            yield return OpenStation();
            PassengerView governor = null;
            yield return WaitFor(() => (governor = FindGovernor()) != null);
            yield return WaitFor(() => governor.Passenger.IsCancelled);
            yield return WaitFor(() => !governor.gameObject.activeSelf);
            yield return WaitFor(() => FindGovernor() != null);
        }

        [UnityTest]
        public IEnumerator Telegrams_ArriveOneByOneInOrder()
        {
            yield return OpenStation();
            var received = new List<string>();
            _telegraph.MessageArrived += received.Add;
            _telegraph.Send("FIRST");
            _telegraph.Send("SECOND");
            yield return WaitFor(() => received.Contains("FIRST"));

            Assert.That(received.Contains("SECOND"), Is.False);
            Assert.That(_board.text, Is.EqualTo("FIRST"));
            yield return WaitFor(() => received.Contains("SECOND"));
            Assert.That(_board.text, Is.EqualTo("SECOND"));
            _telegraph.MessageArrived -= received.Add;
        }

        [UnityTest]
        public IEnumerator Updates_DoNotAllocate()
        {
            yield return OpenStation();
            yield return WaitFor(() => _platform.WaitingCount == 3);
            Action updatePlatform = UpdateOf(_platform);
            Action updateTelegraph = UpdateOf(_telegraph);
            Action updatePassenger = UpdateOf(ActivePassengers()[0]);
            updatePlatform();
            updateTelegraph();
            updatePassenger();

            Assert.That(() => updatePlatform(), Is.Not.AllocatingGCMemory());
            Assert.That(() => updateTelegraph(), Is.Not.AllocatingGCMemory());
            Assert.That(() => updatePassenger(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator OpenStation()
        {
            yield return LoadStation();
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.GetComponentInChildren<PlatformView>() is { } platform)
                    _platform = platform;
                if (root.GetComponentInChildren<TelegraphFeed>() is { } telegraph)
                    _telegraph = telegraph;
                if (root.GetComponentInChildren<TextMeshPro>() is { } board)
                    _board = board;
            }
            Time.timeScale = FastForward;
        }

        private List<PassengerView> ActivePassengers() =>
            new(_platform.GetComponentsInChildren<PassengerView>());

        private float DistanceToPlace(PassengerView view) =>
            Vector3.Distance(view.transform.position, _platform.PlaceInLine(view.Passenger.Place));

        private PassengerView FindGovernor() => ActivePassengers().Find(view => view.Passenger.IsVip);

        private IEnumerator TapBoard()
        {
            InScene<MenuButton>("BoardButton").onClick.Invoke();
            yield return null;
        }

        private static IEnumerator WaitFor(Func<bool> condition)
        {
            float deadline = Time.time + Timeout;
            while (!condition())
            {
                Assert.That(Time.time, Is.LessThan(deadline), "Timed out.");
                yield return null;
            }
        }

        private static Action UpdateOf(MonoBehaviour component)
        {
            MethodInfo method = component.GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
            return (Action)method.CreateDelegate(typeof(Action), component);
        }
    }
}
