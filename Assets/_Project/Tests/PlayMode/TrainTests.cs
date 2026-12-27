using System;
using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Object = UnityEngine.Object;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class TrainTests : WorldTestFixture
    {
        private const int MoreWagonsThanFit = 40;

        private TrainFollowView Train => Locomotive.GetComponent<TrainFollowView>();

        [UnityTest]
        public IEnumerator Wagons_FollowOnTheRail()
        {
            yield return LoadWorld(CargoWagons(3));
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
        public IEnumerator InsertInMiddle_SlotsTheArmoredWagonBetweenTheOthers()
        {
            yield return LoadWorld(CargoWagons(2));
            Transform[] cargo = FindWagons("Wagon_Cargo", 2);
            Vector3 middle = cargo[1].position;

            WagonDefinition definition = Balance.WagonOf(WagonKind.Armored);
            Train.InsertInMiddle(Object.Instantiate(definition.Prefab).transform, definition);
            yield return null;

            Assert.That(Train.WagonCount, Is.EqualTo(3));
            Transform armored = FindWagons("Wagon_Armored", 1)[0];
            Assert.That(Vector3.Distance(armored.position, middle), Is.LessThan(RailTolerance));
            Assert.That(Vector3.Distance(armored.position, cargo[0].position), Is.InRange(1.8f, 2.4f));
            Assert.That(Vector3.Distance(armored.position, cargo[1].position), Is.InRange(1.8f, 2.4f));
        }

        [UnityTest]
        public IEnumerator Train_HasALongestLength()
        {
            yield return LoadWorld();
            for (int i = 0; i < MoreWagonsThanFit && Train.HasRoom; i++)
                AttachCargoWagon();
            yield return null;

            Assert.That(Train.HasRoom, Is.False);
            Assert.That(Train.WagonCount, Is.LessThan(MoreWagonsThanFit));
        }

        [UnityTest]
        public IEnumerator LateUpdate_WithWagons_DoesNotAllocate()
        {
            yield return LoadWorld(CargoWagons(3));
            Action runLateUpdate = MessageOf(Train, "LateUpdate");
            runLateUpdate();

            Assert.That(() => runLateUpdate(), Is.Not.AllocatingGCMemory());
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
