using System;
using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class ArrivalView : MonoBehaviour
    {
        [Header("Texts")]
        [SerializeField] private TMP_Text cityName;
        [SerializeField] private TMP_Text passengers;
        [SerializeField] private TMP_Text fareIncome;
        [SerializeField] private TMP_Text vipIncome;
        [SerializeField] private TMP_Text wagonsLost;
        [SerializeField] private TMP_Text gold;

        [Header("Looks")]
        [SerializeField] private Color noLossColor = Color.green;
        [SerializeField] private Color lossColor = Color.red;
        [SerializeField] private MenuButton enterButton;

        public event Action EnterRequested;

        private void OnEnable() => enterButton.onClick.AddListener(RequestEntry);

        private void OnDisable() => enterButton.onClick.RemoveListener(RequestEntry);

        public void Show(string city, Expedition expedition)
        {
            ArrivalReport report = expedition.LastArrival;
            cityName.text = city;
            passengers.SetText(report.Passengers == 1 ? "{0} FARE" : "{0} FARES", report.Passengers);
            fareIncome.SetText("{0}", report.FareIncome);
            vipIncome.SetText("{0}", report.VipIncome);
            wagonsLost.SetText("{0}", report.WagonsLost);
            wagonsLost.color = report.WagonsLost == 0 ? noLossColor : lossColor;
            gold.SetText("{0}", expedition.Gold);
        }

        private void RequestEntry() => EnterRequested?.Invoke();
    }
}
