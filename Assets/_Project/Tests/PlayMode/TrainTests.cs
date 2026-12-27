using System;
using System.Collections;
using Game.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class TrainTests : WorldTestFixture
    {
        private const int MorePressesThanTheTrackHolds = 40;

        private TrainFollowView Train => Locomotive.GetComponent<TrainFollowView>();

        [UnityTest]
        public IEnumerator AttachKey_AddsWagonsThatFollowOnTheRail()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.digit1Key, 3);
            Press(Keyboard.wKey);
            yield return new WaitForSeconds(1f);

            Assert.That(Train.WagonCount, Is.EqualTo(3));
            Transform[] wagons = FindWagons("Wagon_Cargo", 3);
            Vector3 ahead = Locomotive.transform.position;
            foreach (Transform wagon in wagons)
            {
                Assert.That(DistanceToRail(wagon.position), Is.LessThan(RailTolerance));
                Assert.That(Vector3.Distance(ahead, wagon.position), Is.InRange(1.8f, 2.4f));
                ahead = wagon.position;
            }
        }

        [UnityTest]
        public IEnumerator InsertKey_SlotsArmoredWagonIntoTheMiddle()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.digit1Key, 2);
            Transform[] cargo = FindWagons("Wagon_Cargo", 2);
            Vector3 middle = cargo[1].position;

            yield return Tap(Keyboard.digit2Key, 1);

            Assert.That(Train.WagonCount, Is.EqualTo(3));
            Transform armored = FindWagons("Wagon_Armored", 1)[0];
            Assert.That(Vector3.Distance(armored.position, middle), Is.LessThan(RailTolerance));
            Assert.That(Vector3.Distance(armored.position, cargo[0].position), Is.InRange(1.8f, 2.4f));
            Assert.That(Vector3.Distance(armored.position, cargo[1].position), Is.InRange(1.8f, 2.4f));
        }

        [UnityTest]
        public IEnumerator AttachKey_StopsWhenTheTrackIsFull()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.digit1Key, MorePressesThanTheTrackHolds);

            Assert.That(Train.HasRoom, Is.False);
            Assert.That(Train.WagonCount, Is.LessThan(MorePressesThanTheTrackHolds));
        }

        [UnityTest]
        public IEnumerator LateUpdate_WithWagons_DoesNotAllocate()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.digit1Key, 3);
            Action runLateUpdate = MessageOf(Train, "LateUpdate");
            runLateUpdate();

            Assert.That(() => runLateUpdate(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator Tap(ButtonControl key, int times)
        {
            for (int i = 0; i < times; i++)
            {
                Press(key);
                yield return null;
                Release(key);
                yield return null;
            }
        }

        private static Transform[] FindWagons(string prefabName, int expectedCount)
        {
            var wagons = new Transform[expectedCount];
            int count = 0;
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name.StartsWith(prefabName, StringComparison.Ordinal))
                    wagons[count++] = root.transform;
            Assert.That(count, Is.EqualTo(expectedCount));
            return wagons;
        }
    }
}
