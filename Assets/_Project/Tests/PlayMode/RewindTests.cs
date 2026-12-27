using System;
using System.Collections;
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
    public sealed class RewindTests : WorldTestFixture
    {
        private const float Tolerance = 0.15f;

        private TrainFollowView Train => Locomotive.GetComponent<TrainFollowView>();
        private TimeCompassRecorder Compass => Locomotive.GetComponent<TimeCompassRecorder>();

        [UnityTest]
        public IEnumerator HoldingRewind_ReturnsTheBrokenTrainToTheStart()
        {
            yield return LoadTrain();
            Vector3 locomotive = Locomotive.transform.position;
            Transform[] wagons = FindWagons();
            Vector3[] places = Array.ConvertAll(wagons, wagon => wagon.position);

            Press(Keyboard.wKey);
            yield return new WaitForSeconds(1f);
            Assert.That(Train.TryCut(wagonsKept: 1), Is.True);
            Assert.That(Train.WagonCount, Is.EqualTo(1));
            yield return new WaitForSeconds(1f);
            Release(Keyboard.wKey);
            Assert.That(Vector3.Distance(wagons[0].position, wagons[1].position), Is.GreaterThan(3f));

            yield return Rewind(3f);
            Assert.That(Train.WagonCount, Is.EqualTo(3));
            Assert.That(Vector3.Distance(Locomotive.transform.position, locomotive), Is.LessThan(Tolerance));
            for (int i = 0; i < wagons.Length; i++)
                Assert.That(Vector3.Distance(wagons[i].position, places[i]), Is.LessThan(Tolerance));
        }

        [UnityTest]
        public IEnumerator RewindHint_ShowsOnlyWhileTheWagonsCanReturn()
        {
            yield return LoadTrain();
            yield return new WaitForSeconds(0.5f);
            Assert.That(IsHintVisible(), Is.False);
            Assert.That(Train.TryCut(wagonsKept: 1), Is.True);
            yield return new WaitForSeconds(0.3f);
            Assert.That(IsHintVisible(), Is.True);
            yield return Rewind(0.6f);
            yield return new WaitForFixedUpdate();
            yield return null;
            Assert.That(Train.IsWhole, Is.True);
            Assert.That(IsHintVisible(), Is.False);

            Assert.That(Train.TryCut(wagonsKept: 1), Is.True);
            Time.timeScale = 4f;
            yield return new WaitForSeconds(11f);
            Time.timeScale = 1f;
            Assert.That(IsHintVisible(), Is.False);
        }

        [UnityTest]
        public IEnumerator RewindBeforeMoving_KeepsTheTrainAtTheStart()
        {
            yield return LoadTrain();
            float start = Locomotive.Distance;
            yield return Rewind(0.3f);
            Assert.That(Train.Caravan.Train.Head.Value.Distance, Is.EqualTo(start).Within(Tolerance));
            Assert.That(Locomotive.Distance, Is.EqualTo(start).Within(Tolerance));
        }

        [UnityTest]
        public IEnumerator ReleasingRewind_ContinuesTheJourney()
        {
            yield return LoadTrain();
            Press(Keyboard.wKey);
            yield return new WaitForSeconds(1.5f);
            float farthest = Locomotive.Distance;
            yield return Rewind(0.5f);
            float rewound = Locomotive.Distance;
            Assert.That(rewound, Is.LessThan(farthest));
            Assert.That(Locomotive.Speed, Is.GreaterThan(0f));
            yield return new WaitForSeconds(0.5f);
            Assert.That(Locomotive.Distance, Is.GreaterThan(rewound));
        }

        [UnityTest]
        public IEnumerator Reversing_RecouplesTheCutWagons()
        {
            yield return LoadTrain();
            Assert.That(Train.TryCut(wagonsKept: 1), Is.True);
            Assert.That(Train.IsWhole, Is.False);
            Assert.That(Train.WagonCount, Is.EqualTo(1));

            Press(Keyboard.wKey);
            yield return new WaitForSeconds(0.7f);
            Release(Keyboard.wKey);
            yield return null;
            Press(Keyboard.sKey);
            yield return new WaitForSeconds(2f);
            Assert.That(Train.WagonCount, Is.EqualTo(3));
            Assert.That(Train.IsWhole, Is.True);
        }

        [UnityTest]
        public IEnumerator AddingAWagon_ForgetsTheOlderJourney()
        {
            yield return LoadTrain();
            yield return new WaitForSeconds(0.5f);
            Assert.That(Compass.RecordedSeconds, Is.GreaterThan(0.3f));
            AttachCargoWagon();
            Assert.That(Compass.RecordedSeconds, Is.LessThan(0.3f));
            yield return Rewind(0.5f);
            Assert.That(Train.WagonCount, Is.EqualTo(4));
        }

        [UnityTest]
        public IEnumerator FixedUpdate_RecordingAndRewinding_DoesNotAllocate()
        {
            yield return LoadTrain();
            yield return new WaitForSeconds(0.3f);
            Action runFixedUpdate = MessageOf(Compass, "FixedUpdate");
            runFixedUpdate();
            Assert.That(() => runFixedUpdate(), Is.Not.AllocatingGCMemory());
            Press(Keyboard.qKey);
            yield return null;
            Assert.That(() => runFixedUpdate(), Is.Not.AllocatingGCMemory());
            Assert.That(Locomotive.IsHeld, Is.True);
        }

        private IEnumerator LoadTrain()
        {
            yield return LoadWorld(CargoWagons(3));
        }

        private IEnumerator Rewind(float seconds)
        {
            Press(Keyboard.qKey);
            yield return new WaitForSeconds(seconds);
            Release(Keyboard.qKey);
            yield return null;
        }

        private static bool IsHintVisible()
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (TMP_Text label in root.GetComponentsInChildren<TMP_Text>())
                    if (label.name == "HintText")
                        return true;
            return false;
        }

        private static Transform[] FindWagons()
        {
            var wagons = new Transform[3];
            int count = 0;
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name.StartsWith("Wagon_", StringComparison.Ordinal))
                    wagons[count++] = root.transform;
            return wagons;
        }
    }
}
