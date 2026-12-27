using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class StationPresenter : MonoBehaviour, IGameScene
    {
        [Header("Station")]
        [SerializeField] private BalanceDefinition balance;
        [SerializeField] private MarketDefinition goods;
        [SerializeField] private PlatformView platform;
        [SerializeField] private ParkedTrainView parkedTrain;

        [Header("Screens")]
        [SerializeField] private GameScreens screens;
        [SerializeField] private UIScreen panelScreen;
        [SerializeField] private StationPanelView panel;
        [SerializeField] private UIScreen arrivalScreen;
        [SerializeField] private ArrivalView arrival;
        [SerializeField] private RouteMapPresenter routeMap;
        [SerializeField] private MarketPresenter market;
        [SerializeField] private LeaderboardPresenter leaderboard;
        [SerializeField] private WorkshopPresenter workshop;

        private Expedition _expedition;

        public event Action Finished;

        public void Begin(Expedition expedition) => _expedition = expedition;

        private void OnEnable()
        {
            panel.BoardRequested += BoardNextPassenger;
            panel.MarketRequested += market.Open;
            panel.WorkshopRequested += workshop.Open;
            market.TrainChanged += ShowTrain;
            workshop.TrainChanged += ShowTrain;
            workshop.CanyonRequested += VisitCanyon;
            panel.DepartRequested += routeMap.Open;
            panel.PauseRequested += screens.OpenPause;
            arrival.EnterRequested += EnterStation;
            routeMap.DepartRequested += Depart;
        }

        private void Start()
        {
            if (_expedition == null)
                Begin(balance.CreateExpedition());
            string city = balance.Map.StationName(_expedition.City.Index);
            PrepareScreens(city);
            ShowTrain();
            if (_expedition.IsAtCanyon)
                ReturnFromCanyon();
            else if (_expedition.HasArrived)
                ShowArrival(city);
            else
                EnterStation();
        }

        private void Update() => _expedition.Storms.Tick(Time.deltaTime);

        private void OnDisable()
        {
            panel.BoardRequested -= BoardNextPassenger;
            panel.MarketRequested -= market.Open;
            panel.WorkshopRequested -= workshop.Open;
            market.TrainChanged -= ShowTrain;
            workshop.TrainChanged -= ShowTrain;
            workshop.CanyonRequested -= VisitCanyon;
            panel.DepartRequested -= routeMap.Open;
            panel.PauseRequested -= screens.OpenPause;
            arrival.EnterRequested -= EnterStation;
            routeMap.DepartRequested -= Depart;
        }

        private void PrepareScreens(string city)
        {
            PriceBook prices = goods.CreatePrices();
            market.Begin(_expedition, prices, city);
            workshop.Begin(_expedition, prices);
            leaderboard.Begin(_expedition);
            routeMap.Begin(_expedition);
            panel.ShowCity(city);
        }

        private void ShowTrain()
        {
            parkedTrain.Show(_expedition);
            panel.Show(_expedition);
        }

        private void ShowArrival(string city)
        {
            arrival.Show(city, _expedition);
            screens.ShowHome(arrivalScreen);
        }

        private void ReturnFromCanyon()
        {
            _expedition.LeaveCanyon();
            EnterStation();
            workshop.Open();
        }

        private void EnterStation() => screens.ShowHome(panelScreen);

        private void BoardNextPassenger()
        {
            if (!_expedition.Train.HasFreeSeat || !platform.TryBoard(out Passenger passenger))
                return;
            _expedition.Train.TryBoard(passenger.IsVip);
            parkedTrain.OpenDoor(_expedition);
            panel.Show(_expedition);
        }

        private void Depart()
        {
            _expedition.Depart();
            LeaveStation();
        }

        private void VisitCanyon()
        {
            _expedition.EnterCanyon();
            LeaveStation();
        }

        private void LeaveStation()
        {
            screens.CloseForGood();
            Finished?.Invoke();
        }
    }
}
