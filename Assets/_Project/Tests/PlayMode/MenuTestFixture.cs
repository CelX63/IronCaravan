using System.Collections;
using Game.Runtime;
using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Tests
{
    public abstract class MenuTestFixture : WorldTestFixture
    {
        private const float MotionTime = 0.5f;

        protected Mouse Mouse { get; private set; }

        protected static string FocusedButton
        {
            get
            {
                GameObject selected = EventSystem.current.currentSelectedGameObject;
                return selected == null ? null : selected.name;
            }
        }

        public override void Setup()
        {
            base.Setup();
            Mouse = InputSystem.AddDevice<Mouse>();
        }

        public override void TearDown()
        {
            Time.timeScale = 1f;
            base.TearDown();
        }

        protected static IEnumerator LoadScene(string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);
            yield return Settle();
        }

        protected IEnumerator LoadStation(params WagonKind[] wagons)
        {
            WagonKind[] train = wagons.Length > 0 ? wagons : new[] { WagonKind.Armored, WagonKind.Cargo };
            yield return LoadStation(CreateExpedition(train));
        }

        protected IEnumerator LoadStation(Expedition expedition)
        {
            Expedition = expedition;
            yield return LoadGameScene(SceneNames.Station);
            yield return Settle();
        }

        protected static string LabelIn(Component parent, string objectName)
        {
            foreach (TMP_Text label in parent.GetComponentsInChildren<TMP_Text>(true))
                if (label.name == objectName)
                    return label.isActiveAndEnabled ? label.text : null;
            return null;
        }

        protected static string Label(string objectName) => InScene<TMP_Text>(objectName).text;

        protected static IEnumerator WaitForScene(string scene)
        {
            float deadline = Time.realtimeSinceStartup + 30f;
            while (SceneManager.GetActiveScene().name != scene && Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return Settle();
        }

        protected static IEnumerator Settle()
        {
            yield return new WaitForSecondsRealtime(MotionTime);
        }

        protected static T InScene<T>(string objectName = null) where T : Component
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (T component in root.GetComponentsInChildren<T>(true))
                    if (objectName == null || component.name == objectName)
                        return component;
            return null;
        }

        protected IEnumerator Hover(string button)
        {
            var rect = (RectTransform)InScene<Selectable>(button).transform;
            Set(Mouse.position, (Vector2)rect.TransformPoint(rect.rect.center));
            yield return null;
            yield return null;
        }

        protected IEnumerator Click(string button)
        {
            yield return Hover(button);
            yield return Tap(Mouse.leftButton);
        }

        protected IEnumerator ClickStation(string station)
        {
            var marker = (RectTransform)InScene<StationMarker>("Station " + station).transform;
            Set(Mouse.position, (Vector2)marker.TransformPoint(marker.rect.center));
            yield return null;
            yield return null;
            yield return Tap(Mouse.leftButton);
        }
    }
}
