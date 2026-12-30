using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class WorkshopPresenter : MonoBehaviour
    {
        [SerializeField] private UIScreen workshopScreen;
        [SerializeField] private WorkshopView view;
        [SerializeField] private TrainOrderView trainOrder;
        [SerializeField] private WorkshopDefinition definition;
        [SerializeField] private GameScreens screens;

        private Workshop _workshop;

        public event Action TrainChanged;
        public event Action CanyonRequested;

        private void OnEnable()
        {
            view.BuyRequested += Buy;
            view.CanyonRequested += RequestCanyon;
            view.BackRequested += screens.Back;
        }

        private void OnDisable()
        {
            view.BuyRequested -= Buy;
            view.CanyonRequested -= RequestCanyon;
            view.BackRequested -= screens.Back;
        }

        public void Begin(Expedition expedition, PriceBook prices) =>
            _workshop = definition.CreateWorkshop(expedition, prices);

        public void Open()
        {
            if (screens.IsOpen)
                return;
            Show();
            screens.Open(workshopScreen);
        }

        private void Buy(WorkshopPart part)
        {
            if (!_workshop.TryBuy(part))
                return;
            Show();
            TrainChanged?.Invoke();
        }

        private void RequestCanyon() => CanyonRequested?.Invoke();

        private void Show()
        {
            view.Show(_workshop);
            trainOrder.Show(_workshop.Train);
        }
    }
}
