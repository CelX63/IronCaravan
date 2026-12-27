using System;
using Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public sealed class RouteMapView : MonoBehaviour
    {
        [SerializeField] private StationMarker[] stations;
        [SerializeField] private RouteLineView[] lines;
        [SerializeField] private RouteSummaryView summary;
        [SerializeField] private MenuButton backButton;

        public event Action<int> DestinationChanged;
        public event Action BackRequested;

        private void OnEnable()
        {
            foreach (StationMarker station in stations)
                station.Chosen += ChangeDestination;
            backButton.onClick.AddListener(RequestBack);
        }

        private void OnDisable()
        {
            foreach (StationMarker station in stations)
                station.Chosen -= ChangeDestination;
            backButton.onClick.RemoveListener(RequestBack);
        }

        public void Show(RouteMapDefinition map, Weather weather, FastestRoute route, int destination)
        {
            for (int i = 0; i < lines.Length; i++)
                lines[i].Show(map.Minutes(i), weather.FactorOn(i), route.HasLine(i));
            for (int i = 0; i < stations.Length; i++)
                stations[i].Show(route.HasStation(i), i == destination);
            summary.Show(map, route, destination);
            LeadBackTo(stations[destination]);
        }

        private void LeadBackTo(StationMarker destination)
        {
            Navigation navigation = backButton.navigation;
            navigation.selectOnLeft = destination;
            backButton.navigation = navigation;
        }

        private void ChangeDestination(int station) => DestinationChanged?.Invoke(station);

        private void RequestBack() => BackRequested?.Invoke();
    }
}
