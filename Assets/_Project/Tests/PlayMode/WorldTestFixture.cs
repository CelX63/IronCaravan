using System;
using System.Collections;
using System.Reflection;
using Game.Runtime;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

namespace Game.Tests
{
    public abstract class WorldTestFixture : InputTestFixture
    {
        protected const float RailTolerance = 0.05f;
        private const string WorldScene = "World";

        protected Keyboard Keyboard { get; private set; }
        protected LocomotiveController Locomotive { get; private set; }
        protected SplineContainer Track { get; private set; }

        public override void Setup()
        {
            base.Setup();
            Keyboard = InputSystem.AddDevice<Keyboard>();
        }

        protected IEnumerator LoadWorld()
        {
            yield return SceneManager.LoadSceneAsync(WorldScene);
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.TryGetComponent(out LocomotiveController locomotive))
                    Locomotive = locomotive;
                if (root.TryGetComponent(out SplineContainer track))
                    Track = track;
            }
            yield return null;
        }

        protected float DistanceToRail(Vector3 position)
        {
            float3 local = Track.transform.InverseTransformPoint(position);
            return SplineUtility.GetNearestPoint(Track.Spline, local, out _, out _);
        }

        protected IEnumerator Tap(ButtonControl button)
        {
            Press(button);
            yield return null;
            Release(button);
            yield return null;
        }

        protected static Action MessageOf(MonoBehaviour component, string message)
        {
            MethodInfo method = component.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic);
            return (Action)method.CreateDelegate(typeof(Action), component);
        }
    }
}
