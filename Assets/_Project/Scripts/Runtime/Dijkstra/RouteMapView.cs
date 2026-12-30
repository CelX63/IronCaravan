using System;
using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public sealed class RouteMapView : MonoBehaviour
    {
        [Header("Map")]
        [SerializeField] private StationMarker[] stations;
        [SerializeField] private RouteLineView[] lines;
        [SerializeField] private RouteSummaryView summary;
        [SerializeField] private TMP_Text buildHint;

        [Header("Buttons")]
        [SerializeField] private MenuButton departButton;
        [SerializeField] private MenuButton backButton;

        public event Action<int> DestinationChanged;
        public event Action DepartRequested;
        public event Action BackRequested;

        private void OnEnable()
        {
            foreach (StationMarker station in stations)
                station.Chosen += ChangeDestination;
            departButton.onClick.AddListener(RequestDeparture);
            backButton.onClick.AddListener(RequestBack);
        }

        private void OnDisable()
        {
            foreach (StationMarker station in stations)
                station.Chosen -= ChangeDestination;
            departButton.onClick.RemoveListener(RequestDeparture);
            backButton.onClick.RemoveListener(RequestBack);
        }

        public void Show(RouteMapDefinition map, Expedition expedition, int destination)
        {
            ShowLines(map, expedition);
            for (int i = 0; i < stations.Length; i++)
                stations[i].Show(expedition.Route.HasStation(i), i == destination, i == expedition.City.Index);
            summary.Show(map, expedition, destination);
            departButton.interactable = expedition.CanDepart;
            LeadToMap(departButton, stations[destination]);
            LeadToMap(backButton, stations[destination]);
        }

        private void ShowLines(RouteMapDefinition map, Expedition expedition)
        {
            bool isTrackMissing = false;
            for (int i = 0; i < lines.Length; i++)
            {
                bool hasTrack = expedition.HasTrack(i);
                isTrackMissing |= !hasTrack;
                if (hasTrack)
                    lines[i].Show(map.Minutes(i), expedition.Weather.FactorOn(i), expedition.Route.HasLine(i));
                else
                    lines[i].ShowWithoutTrack();
            }
            buildHint.enabled = isTrackMissing;
        }

        private static void LeadToMap(MenuButton button, StationMarker destination)
        {
            Navigation navigation = button.navigation;
            navigation.selectOnLeft = destination;
            button.navigation = navigation;
        }

        private void ChangeDestination(int station) => DestinationChanged?.Invoke(station);

        private void RequestDeparture() => DepartRequested?.Invoke();

        private void RequestBack() => BackRequested?.Invoke();
    }
}
