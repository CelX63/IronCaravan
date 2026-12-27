using System;
using System.Collections;
using System.Reflection;
using Game.Runtime;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class LocomotiveTests : InputTestFixture
    {
        private const string WorldScene = "World";
        private const float RailTolerance = 0.05f;

        private Keyboard _keyboard;
        private LocomotiveController _locomotive;
        private SplineContainer _track;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [UnityTest]
        public IEnumerator HoldingForward_RunsAlongTheTrack()
        {
            yield return LoadWorld();
            Vector3 start = _locomotive.transform.position;

            Press(_keyboard.wKey);
            yield return new WaitForSeconds(1.5f);

            Assert.That(_locomotive.Distance, Is.GreaterThan(1f));
            Assert.That(Vector3.Distance(start, _locomotive.transform.position), Is.GreaterThan(1f));
            Assert.That(DistanceToRail(), Is.LessThan(RailTolerance));
        }

        [UnityTest]
        public IEnumerator WithoutInput_StaysStill()
        {
            yield return LoadWorld();
            yield return new WaitForSeconds(0.3f);

            Assert.That(_locomotive.Distance, Is.EqualTo(0f));
        }

        [UnityTest]
        public IEnumerator HoldingBack_WrapsPastTheStartAndStaysOnRail()
        {
            yield return LoadWorld();

            Press(_keyboard.sKey);
            yield return new WaitForSeconds(1f);

            Assert.That(_locomotive.Distance, Is.GreaterThan(_track.CalculateLength() * 0.5f));
            Assert.That(DistanceToRail(), Is.LessThan(RailTolerance));
        }

        [UnityTest]
        public IEnumerator Update_WhileMoving_DoesNotAllocate()
        {
            yield return LoadWorld();
            Press(_keyboard.wKey);
            yield return new WaitForSeconds(0.3f);
            MethodInfo update = typeof(LocomotiveController).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
            var runUpdate = (Action)update.CreateDelegate(typeof(Action), _locomotive);
            runUpdate();

            Assert.That(() => runUpdate(), Is.Not.AllocatingGCMemory());
        }

        private IEnumerator LoadWorld()
        {
            yield return SceneManager.LoadSceneAsync(WorldScene);
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.TryGetComponent(out LocomotiveController locomotive))
                    _locomotive = locomotive;
                if (root.TryGetComponent(out SplineContainer track))
                    _track = track;
            }
            yield return null;
        }

        private float DistanceToRail()
        {
            float3 local = _track.transform.InverseTransformPoint(_locomotive.transform.position);
            return SplineUtility.GetNearestPoint(_track.Spline, local, out _, out _);
        }
    }
}
