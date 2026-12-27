using System;
using System.Collections;
using Game.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class BanditTests : WorldTestFixture
    {
        private const float FrameTime = 1f / 30f;
        private const float LongestWait = 60f;

        private BanditWaveSpawner _spawner;

        private TrainFollowView Train => Locomotive.GetComponent<TrainFollowView>();

        public override void TearDown()
        {
            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator Wave_CutsTheMovingTrainAndRidesAway()
        {
            yield return LoadTrain(wagons: 3);
            Press(Keyboard.wKey);
            yield return WaitUntil(() => _spawner.RiderCount > 0);
            yield return WaitUntil(() => Train.Caravan.IsBroken);
            yield return WaitUntil(() => _spawner.RiderCount == 0);
            Assert.That(Train.WagonCount, Is.LessThan(3));
        }

        [UnityTest]
        public IEnumerator Bandits_NeverRideAcrossTheTrack()
        {
            yield return LoadTrain(wagons: 4);
            Press(Keyboard.wKey);
            yield return WaitUntil(() => _spawner.RiderCount > 1);
            BanditView[] riders = _spawner.GetComponentsInChildren<BanditView>();
            yield return WaitUntil(() =>
            {
                foreach (BanditView rider in riders)
                    Assert.That(DistanceToRail(rider.transform.position), Is.GreaterThan(1.4f));
                return _spawner.RiderCount == 0;
            });
            Assert.That(Train.Caravan.IsBroken, Is.True);
        }

        [UnityTest]
        public IEnumerator Rewinding_UndoesTheCutAndKeepsTheBanditsAway()
        {
            yield return LoadTrain(wagons: 3);
            yield return WaitUntil(() => Train.Caravan.IsBroken);
            Press(Keyboard.qKey);
            yield return new WaitForSeconds(1f);
            Release(Keyboard.qKey);
            yield return new WaitForSeconds(4f);
            Assert.That(Train.IsWhole, Is.True);
            Assert.That(Train.WagonCount, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator WithoutWagons_NobodyAttacks()
        {
            yield return LoadTrain(wagons: 0);
            yield return new WaitForSeconds(LongestWait);
            Assert.That(_spawner.RiderCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator TrackEditor_HoldsTheAttack()
        {
            yield return LoadTrain(wagons: 2);
            yield return WaitUntil(() => _spawner.RiderCount > 0);
            yield return Tap(Keyboard.tKey);
            yield return new WaitForSeconds(20f);
            Assert.That(Train.Caravan.IsBroken, Is.False);
            yield return Tap(Keyboard.tKey);
            yield return WaitUntil(() => Train.Caravan.IsBroken);
        }

        [UnityTest]
        public IEnumerator Aim_IsBlockedByAnotherWagon()
        {
            yield return LoadTrain(wagons: 2);
            yield return WaitUntil(() => _spawner.RiderCount > 0);
            BanditAim aim = _spawner.GetComponentInChildren<BanditAim>();
            Coupling coupling = Train.CouplingAt(0);
            Vector3 center = _spawner.transform.position;
            aim.transform.position = Train.PlaceBeside(coupling.Distance, center, 3f);
            Assert.That(aim.HasClearShot(coupling), Is.True);

            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.layer = Locomotive.gameObject.layer;
            obstacle.transform.position = Train.PlaceBeside(coupling.Distance, center, 2f) + Vector3.up * 0.5f;
            Physics.SyncTransforms();
            Assert.That(aim.HasClearShot(coupling), Is.False);
        }

        [UnityTest]
        public IEnumerator Update_WithRiders_DoesNotAllocate()
        {
            yield return LoadTrain(wagons: 3);
            yield return WaitUntil(() => _spawner.RiderCount > 1);
            yield return new WaitForSeconds(3f);
            Action runUpdate = MessageOf(_spawner, "Update");
            runUpdate();
            Assert.That(() => runUpdate(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator LoadTrain(int wagons)
        {
            yield return LoadWorld();
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.TryGetComponent(out BanditWaveSpawner spawner))
                    _spawner = spawner;
            for (int i = 0; i < wagons; i++)
                yield return Tap(Keyboard.digit1Key);
            Time.captureDeltaTime = FrameTime;
        }

        private static IEnumerator WaitUntil(Func<bool> condition)
        {
            for (float waited = 0f; !condition(); waited += Time.deltaTime)
            {
                Assert.That(waited, Is.LessThan(LongestWait));
                yield return null;
            }
        }
    }
}
