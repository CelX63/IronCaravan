using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests
{
    public sealed class LocomotiveTests : WorldTestFixture
    {
        [UnityTest]
        public IEnumerator HoldingForward_RunsAlongTheTrack()
        {
            yield return LoadWorld();
            Vector3 start = Locomotive.transform.position;
            float distance = Locomotive.Distance;

            Press(Keyboard.wKey);
            yield return new WaitForSeconds(1.5f);

            Assert.That(Locomotive.Distance, Is.GreaterThan(distance + 1f));
            Assert.That(Vector3.Distance(start, Locomotive.transform.position), Is.GreaterThan(1f));
            Assert.That(DistanceToRail(Locomotive.transform.position), Is.LessThan(RailTolerance));
        }

        [UnityTest]
        public IEnumerator WithoutInput_StaysStill()
        {
            yield return LoadWorld();
            float distance = Locomotive.Distance;
            yield return new WaitForSeconds(0.3f);

            Assert.That(Locomotive.Distance, Is.EqualTo(distance));
        }

        [UnityTest]
        public IEnumerator HoldingBack_StopsBehindTheStartAndStaysOnRail()
        {
            yield return LoadWorld();
            float start = Locomotive.Distance;

            Press(Keyboard.sKey);
            yield return new WaitForSeconds(3f);

            Assert.That(Locomotive.Distance, Is.InRange(start - 1.5f, start));
            Assert.That(Locomotive.Speed, Is.EqualTo(0f).Within(0.2f));
            Assert.That(DistanceToRail(Locomotive.transform.position), Is.LessThan(RailTolerance));
        }

        [UnityTest]
        public IEnumerator Update_WhileMoving_DoesNotAllocate()
        {
            yield return LoadWorld();
            Press(Keyboard.wKey);
            yield return new WaitForSeconds(0.3f);
            Action runUpdate = MessageOf(Locomotive, "Update");
            runUpdate();

            Assert.That(() => runUpdate(), Is.Not.AllocatingGCMemory());
        }
    }
}
