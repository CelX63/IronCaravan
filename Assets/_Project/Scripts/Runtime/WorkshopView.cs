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

        public event Action<WorkshopPart> BuyRequested;
        public event Action BackRequested;

        private void OnEnable()
        {
            foreach (WorkshopRowView row in rows)
                row.BuyRequested += RequestPart;
            backButton.onClick.AddListener(RequestBack);
        }

        private void OnDisable()
        {
            foreach (WorkshopRowView row in rows)
                row.BuyRequested -= RequestPart;
            backButton.onClick.RemoveListener(RequestBack);
        }

        public void Show(Workshop workshop)
        {
            gold.SetText("{0}", workshop.Gold);
            foreach (WorkshopRowView row in rows)
                row.Show(workshop);
            backButton.SelectIfNothingIs();
        }

        private void RequestPart(WorkshopPart part) => BuyRequested?.Invoke(part);

        private void RequestBack() => BackRequested?.Invoke();
    }
}
