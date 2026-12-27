using System;
using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class WorkshopRowView : MonoBehaviour
    {
        [SerializeField] private WorkshopPart part;
        [SerializeField] private TMP_Text owned;
        [SerializeField] private TMP_Text price;
        [SerializeField] private TMP_Text blockedMark;
        [SerializeField] private MenuButton buyButton;
        [SerializeField] private Color priceColor = Color.black;
        [SerializeField] private Color blockedColor = Color.red;

        public event Action<WorkshopPart> BuyRequested;

        private void OnEnable() => buyButton.onClick.AddListener(RequestPart);

        private void OnDisable() => buyButton.onClick.RemoveListener(RequestPart);

        public void Show(Workshop workshop)
        {
            PartState state = workshop.StateOf(part);
            owned.SetText("{0}", workshop.OwnedOf(part));
            ShowPrice(workshop.PriceOf(part), state == PartState.NoGold);
            blockedMark.enabled = state != PartState.CanBuy;
            blockedMark.text = state == PartState.Full ? "FULL" : "NO GOLD";
            buyButton.interactable = state == PartState.CanBuy;
            buyButton.gameObject.SetActive(state == PartState.CanBuy);
        }

        private void ShowPrice(int gold, bool isTooHigh)
        {
            price.color = isTooHigh ? blockedColor : priceColor;
            if (gold > 0)
                price.SetText("{0}", gold);
            else
                price.text = "FREE";
        }

        private void RequestPart() => BuyRequested?.Invoke(part);
    }
}
