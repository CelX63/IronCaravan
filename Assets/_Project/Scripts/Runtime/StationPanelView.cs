using System;
using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Runtime
{
    public sealed class StationPanelView : MonoBehaviour
    {
        [Header("Texts")]
        [SerializeField] private TMP_Text cityName;
        [SerializeField] private TMP_Text gold;
        [SerializeField] private TMP_Text passengers;
        [SerializeField] private TMP_Text cargo;
        [SerializeField] private TMP_Text readiness;

        [Header("Buttons")]
        [SerializeField] private MenuButton boardButton;
        [SerializeField] private MenuButton marketButton;
        [SerializeField] private MenuButton workshopButton;
        [SerializeField] private MenuButton departButton;
        [SerializeField] private MenuButton pauseButton;

        public event Action BoardRequested;
        public event Action MarketRequested;
        public event Action WorkshopRequested;
        public event Action DepartRequested;
        public event Action PauseRequested;

        private void OnEnable()
        {
            boardButton.onClick.AddListener(RequestBoarding);
            marketButton.onClick.AddListener(RequestMarket);
            workshopButton.onClick.AddListener(RequestWorkshop);
            departButton.onClick.AddListener(RequestDeparture);
            pauseButton.onClick.AddListener(RequestPause);
        }

        private void OnDisable()
        {
            boardButton.onClick.RemoveListener(RequestBoarding);
            marketButton.onClick.RemoveListener(RequestMarket);
            workshopButton.onClick.RemoveListener(RequestWorkshop);
            departButton.onClick.RemoveListener(RequestDeparture);
            pauseButton.onClick.RemoveListener(RequestPause);
        }

        public void ShowCity(string city) => cityName.text = city.Replace(' ', '\n');

        public void Show(Expedition expedition)
        {
            gold.SetText("{0}", expedition.Gold);
            passengers.SetText("{0} OF {1}", (float)expedition.Train.TravellerCount, expedition.Train.SeatCount);
            cargo.SetText("{0} OF {1} T", expedition.Train.LoadWeight, expedition.Train.LoadCapacity);
            readiness.text = expedition.Train.WagonCount > 0 ? "READY TO LEAVE" : "NO WAGONS LEFT";
            SetBoarding(expedition.Train.HasFreeSeat);
        }

        private void SetBoarding(bool canBoard)
        {
            bool isFocused = EventSystem.current.currentSelectedGameObject == boardButton.gameObject;
            if (!canBoard && isFocused)
                departButton.Select();
            boardButton.interactable = canBoard;
        }

        private void RequestBoarding() => BoardRequested?.Invoke();

        private void RequestMarket() => MarketRequested?.Invoke();

        private void RequestWorkshop() => WorkshopRequested?.Invoke();

        private void RequestDeparture() => DepartRequested?.Invoke();

        private void RequestPause() => PauseRequested?.Invoke();
    }
}
