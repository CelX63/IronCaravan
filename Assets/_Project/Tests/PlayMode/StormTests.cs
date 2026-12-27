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
    public sealed class StormTests : WorldTestFixture
    {
        private const float FrameTime = 1f / 30f;
        private const float StormStart = 35f;
        private const float StormDuration = 15f;
        private const float TimeTolerance = 0.2f;

        private StormClock _clock;
        private ParticleSystem _salt;

        public override void TearDown()
        {
            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator Storm_StartsOnTimeSlowsTheTrainAndPasses()
        {
            yield return LoadStorm();
            float start = Time.time + StormStart;
            yield return new WaitForSeconds(StormStart - 5f);
            Press(Keyboard.wKey);
            yield return new WaitForSeconds(4f);
            float clearSpeed = Locomotive.Speed;
            yield return WaitUntil(() => _clock.IsStorming);
            Assert.That(Time.time, Is.EqualTo(start).Within(TimeTolerance));
            Assert.That(_salt.isPlaying, Is.True);
            yield return new WaitForSeconds(3f);
            Assert.That(Locomotive.Speed, Is.EqualTo(clearSpeed / 2f).Within(0.01f));
            yield return WaitUntil(() => !_clock.IsStorming);
            Assert.That(Time.time, Is.EqualTo(start + StormDuration).Within(TimeTolerance));
            Assert.That(_salt.isEmitting, Is.False);
            yield return new WaitForSeconds(3f);
            Assert.That(Locomotive.Speed, Is.EqualTo(clearSpeed).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator Rewinding_HoldsTheClock()
        {
            yield return LoadStorm();
            yield return new WaitForSeconds(StormStart - 2f);
            Press(Keyboard.qKey);
            yield return new WaitForSeconds(4f);
            Assert.That(_clock.IsStorming, Is.False);
            Release(Keyboard.qKey);
            yield return new WaitForSeconds(3f);
            Assert.That(_clock.IsStorming, Is.True);
        }

        [UnityTest]
        public IEnumerator TrackEditor_HoldsTheClock()
        {
            yield return LoadStorm();
            yield return Tap(Keyboard.tKey);
            yield return new WaitForSeconds(StormStart + 5f);
            Assert.That(_clock.IsStorming, Is.False);
        }

        [UnityTest]
        public IEnumerator Update_DoesNotAllocate()
        {
            yield return LoadStorm();
            Action runUpdate = MessageOf(_clock, "Update");
            runUpdate();
            Assert.That(() => runUpdate(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator LoadStorm()
        {
            Destination = IronGate;
            yield return LoadWorld();
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.GetComponentInChildren<StormClock>() is { } clock)
                    _clock = clock;
            _salt = _clock.GetComponentInChildren<ParticleSystem>();
            Time.captureDeltaTime = FrameTime;
        }

        private static IEnumerator WaitUntil(Func<bool> condition)
        {
            for (float waited = 0f; !condition(); waited += Time.deltaTime)
            {
                Assert.That(waited, Is.LessThan(StormStart * 2f));
                yield return null;
            }
        }
    }
}
