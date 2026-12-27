using System;
using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class WorkshopView : MonoBehaviour
    {
        [SerializeField] private WorkshopRowView[] rows;
        [SerializeField] private TMP_Text gold;
        [SerializeField] private MenuButton backButton;

        [Header("Canyon")]
        [SerializeField] private MenuButton canyonButton;
        [SerializeField] private TMP_Text canyonText;
        [SerializeField] private string brokenLineText = "BUILD IT TO REACH OLD BRIDGE";
        [SerializeField] private string openLineText = "OLD BRIDGE IS OPEN";

        public event Action<WorkshopPart> BuyRequested;
        public event Action CanyonRequested;
        public event Action BackRequested;

        private void OnEnable()
        {
            foreach (WorkshopRowView row in rows)
                row.BuyRequested += RequestPart;
            canyonButton.onClick.AddListener(RequestCanyon);
            backButton.onClick.AddListener(RequestBack);
        }

        private void OnDisable()
        {
            foreach (WorkshopRowView row in rows)
                row.BuyRequested -= RequestPart;
            canyonButton.onClick.RemoveListener(RequestCanyon);
            backButton.onClick.RemoveListener(RequestBack);
        }

        public void Show(Workshop workshop)
        {
            gold.SetText("{0}", workshop.Gold);
            foreach (WorkshopRowView row in rows)
                row.Show(workshop);
            canyonButton.interactable = !workshop.IsCanyonOpen;
            canyonText.text = workshop.IsCanyonOpen ? openLineText : brokenLineText;
            backButton.SelectIfNothingIs();
        }

        private void RequestPart(WorkshopPart part) => BuyRequested?.Invoke(part);

        private void RequestCanyon() => CanyonRequested?.Invoke();

        private void RequestBack() => BackRequested?.Invoke();
    }
}
