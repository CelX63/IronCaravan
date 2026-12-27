using System;
using System.Collections;
using System.Reflection;
using Game.Runtime;
using Game.Simulation;
using Unity.Mathematics;
using UnityEditor;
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
        protected const int SaltJunction = 0;
        protected const int IronGate = 2;
        protected const int EastPort = 7;
        protected const int DefaultGold = 100;
        private const int TrackPrice = 15;
        private const string BalancePath = "Assets/_Project/Data/Balance.asset";
        private const string MarketPath = "Assets/_Project/Data/Market.asset";
        private const string WorkshopPath = "Assets/_Project/Data/Workshop.asset";

        protected Keyboard Keyboard { get; private set; }
        protected LocomotiveController Locomotive { get; private set; }
        protected SplineContainer Track { get; private set; }
        protected Expedition Expedition { get; set; }
        protected int Destination { get; set; } = EastPort;
        protected static BalanceDefinition Balance => AssetDatabase.LoadAssetAtPath<BalanceDefinition>(BalancePath);

        public override void Setup()
        {
            base.Setup();
            Keyboard = InputSystem.AddDevice<Keyboard>();
        }

        protected IEnumerator LoadWorld(params WagonKind[] wagons)
        {
            Expedition = CreateExpedition(wagons);
            Expedition.PlanRouteTo(new StationId(Destination));
            Expedition.Depart();
            yield return LoadGameScene(SceneNames.World);
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.TryGetComponent(out LocomotiveController locomotive))
                    Locomotive = locomotive;
                if (root.TryGetComponent(out SplineContainer track))
                    Track = track;
            }
            yield return null;
        }

        protected IEnumerator LoadGameScene(string scene)
        {
            SceneManager.sceneLoaded += BeginScene;
            yield return SceneManager.LoadSceneAsync(scene);
            SceneManager.sceneLoaded -= BeginScene;
        }

        protected static Expedition CreateExpedition(params WagonKind[] wagons) =>
            CreateExpeditionWith(DefaultGold, wagons);

        protected static Expedition CreateExpeditionWith(int gold, params WagonKind[] wagons)
        {
            BalanceDefinition balance = UnityEngine.Object.Instantiate(Balance);
            var data = new SerializedObject(balance);
            data.FindProperty("startGold").intValue = gold;
            SerializedProperty startWagons = data.FindProperty("startWagons");
            startWagons.arraySize = wagons.Length;
            for (int i = 0; i < wagons.Length; i++)
                startWagons.GetArrayElementAtIndex(i).intValue = (int)wagons[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            return balance.CreateExpedition();
        }

        protected static Expedition CreateExpeditionWithTrack(int tiles)
        {
            Expedition expedition = CreateExpeditionWith(DefaultGold + tiles * TrackPrice, WagonKind.Armored);
            var market = AssetDatabase.LoadAssetAtPath<MarketDefinition>(MarketPath);
            var definition = AssetDatabase.LoadAssetAtPath<WorkshopDefinition>(WorkshopPath);
            Workshop workshop = definition.CreateWorkshop(expedition, market.CreatePrices());
            for (int i = 0; i < tiles; i++)
                workshop.TryBuy(WorkshopPart.Track);
            return expedition;
        }

        protected static Expedition CreateExpeditionAtCanyon(int tiles)
        {
            Expedition expedition = CreateExpeditionWithTrack(tiles);
            expedition.EnterCanyon();
            return expedition;
        }

        protected static WagonKind[] CargoWagons(int count) => new WagonKind[count];

        protected void AttachCargoWagon()
        {
            WagonDefinition wagon = Balance.WagonOf(WagonKind.Cargo);
            Locomotive.GetComponent<TrainFollowView>()
                .Attach(UnityEngine.Object.Instantiate(wagon.Prefab).transform, wagon);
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

        private void BeginScene(Scene scene, LoadSceneMode mode)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.TryGetComponent(out IGameScene gameScene))
                    gameScene.Begin(Expedition);
        }
    }
}
