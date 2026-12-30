using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class RouteMapPresenter : MonoBehaviour
    {
        [SerializeField] private UIScreen mapScreen;
        [SerializeField] private RouteMapView view;
        [SerializeField] private GameScreens screens;
        [SerializeField] private RouteMapDefinition map;

        private Expedition _expedition;
        private int _destination;

        public event Action DepartRequested;

        private void OnEnable()
        {
            view.DestinationChanged += ShowRouteTo;
            view.DepartRequested += RequestDeparture;
            view.BackRequested += screens.Back;
        }

        private void OnDisable()
        {
            view.DestinationChanged -= ShowRouteTo;
            view.DepartRequested -= RequestDeparture;
            view.BackRequested -= screens.Back;
        }

        public void Begin(Expedition expedition)
        {
            _expedition = expedition;
            bool isAlreadyThere = expedition.City.Index == map.FirstDestination;
            _destination = isAlreadyThere ? map.StartStation : map.FirstDestination;
        }

        public void Open()
        {
            if (screens.IsOpen)
                return;
            ShowRouteTo(_destination);
            screens.Open(mapScreen);
        }

        private void ShowRouteTo(int destination)
        {
            _destination = destination;
            _expedition.PlanRouteTo(new StationId(destination));
            view.Show(map, _expedition, destination);
        }

        private void RequestDeparture()
        {
            if (_expedition.CanDepart)
                DepartRequested?.Invoke();
        }
    }
}
