using System;
using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class StationPanelView : MonoBehaviour
    {
        [Header("Texts")]
        [SerializeField] private TMP_Text cityName;
        [SerializeField] private TMP_Text gold;
        [SerializeField] private TMP_Text passengers;
        [SerializeField] private TMP_Text cargo;

        [Header("Buttons")]
        [SerializeField] private MenuButton boardButton;
        [SerializeField] private MenuButton departButton;
        [SerializeField] private MenuButton pauseButton;

        public event Action BoardRequested;
        public event Action DepartRequested;
        public event Action PauseRequested;

        private void OnEnable()
        {
            boardButton.onClick.AddListener(RequestBoarding);
            departButton.onClick.AddListener(RequestDeparture);
            pauseButton.onClick.AddListener(RequestPause);
        }

        private void OnDisable()
        {
            boardButton.onClick.RemoveListener(RequestBoarding);
            departButton.onClick.RemoveListener(RequestDeparture);
            pauseButton.onClick.RemoveListener(RequestPause);
        }

        public void ShowCity(string city) => cityName.text = city.Replace(' ', '\n');

        public void Show(Expedition expedition)
        {
            gold.SetText("{0}", expedition.Gold);
            passengers.SetText("{0} OF {1}", (float)expedition.Train.TravellerCount, expedition.Train.SeatCount);
            cargo.SetText("{0} OF {1} T", expedition.Train.Load, expedition.Train.LoadCapacity);
            if (expedition.Train.HasFreeSeat || !boardButton.interactable)
                return;
            departButton.Select();
            boardButton.interactable = false;
        }

        private void RequestBoarding() => BoardRequested?.Invoke();

        private void RequestDeparture() => DepartRequested?.Invoke();

        private void RequestPause() => PauseRequested?.Invoke();
    }
}
