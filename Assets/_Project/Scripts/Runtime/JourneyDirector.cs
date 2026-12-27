using System;
using Game.Collections;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [DefaultExecutionOrder(2)]
    public sealed class JourneyDirector : MonoBehaviour, IGameScene
    {
        [Header("Train")]
        [SerializeField] private LocomotiveController locomotive;
        [SerializeField] private TrainFollowView train;
        [SerializeField, Min(0f)] private float departureDistance = 30f;

        [Header("World")]
        [SerializeField] private StormClock stormClock;
        [SerializeField] private GameScreens screens;
        [SerializeField] private JourneyBarView bar;
        [SerializeField] private TrackEditorMode canyon;
        [SerializeField] private BalanceDefinition balance;

        private Expedition _expedition;
        private int _shownWagons = -1;

        public event Action Finished;

        public void Begin(Expedition expedition)
        {
            _expedition = expedition;
            if (expedition.IsAtCanyon)
                VisitCanyon();
        }

        private void Start()
        {
            if (_expedition == null)
                Begin(CreateFirstJourney());
            locomotive.PowerFactor = balance.SpeedFactorOf(_expedition);
            locomotive.StartFrom(departureDistance);
            for (int i = 0; i < _expedition.Train.WagonCount; i++)
                AttachWagon(balance.WagonOf(_expedition.Train.WagonAt(i).Kind));
            train.SettleOnTrack();
            stormClock.Begin(_expedition);
            bar.Begin(balance.Map, _expedition);
        }

        private void Update()
        {
            Journey journey = _expedition.Journey;
            journey.MoveTo((locomotive.Distance - departureDistance) / balance.MetersPerMinute);
            bar.Show();
            ShowTrain();
            if (journey.HasArrived && !train.IsRewinding)
                Arrive();
        }

        private void OnDestroy() => canyon.Left -= LeaveCanyon;

        private void VisitCanyon()
        {
            canyon.Left += LeaveCanyon;
            canyon.Open(_expedition);
        }

        private void LeaveCanyon() => Finished?.Invoke();

        private Expedition CreateFirstJourney()
        {
            Expedition expedition = balance.CreateExpedition();
            expedition.PlanRouteTo(new StationId(balance.Map.FirstDestination));
            expedition.Depart();
            return expedition;
        }

        private void AttachWagon(WagonDefinition wagon) => train.Attach(Instantiate(wagon.Prefab).transform, wagon);

        private void ShowTrain()
        {
            if (train.WagonCount == _shownWagons)
                return;
            _shownWagons = train.WagonCount;
            int travellers = 0;
            for (DLNode<WagonState> wagon = train.FirstWagon; wagon != null; wagon = wagon.Next)
                if (IsFromStation(wagon))
                    travellers += _expedition.Train.WagonAt(StationIndexOf(wagon)).Travellers;
            bar.ShowTrain(travellers, _shownWagons);
        }

        private void Arrive()
        {
            enabled = false;
            screens.CloseForGood();
            var kept = new RingQueue<int>(train.WagonCount + 1);
            for (DLNode<WagonState> wagon = train.FirstWagon; wagon != null; wagon = wagon.Next)
                if (IsFromStation(wagon))
                    kept.Enqueue(StationIndexOf(wagon));
            _expedition.Arrive(kept);
            Finished?.Invoke();
        }

        private bool IsFromStation(DLNode<WagonState> wagon) => StationIndexOf(wagon) < _expedition.Train.WagonCount;

        private static int StationIndexOf(DLNode<WagonState> wagon) => wagon.Value.Id - 1;
    }
}
