using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class RouteSummaryView : MonoBehaviour
    {
        [SerializeField] private TMP_Text startName;
        [SerializeField] private TMP_Text destinationName;
        [SerializeField] private TMP_Text duration;
        [SerializeField] private TMP_Text fare;
        [SerializeField] private RouteStopView[] stops;
        [SerializeField] private string noRouteText = "NO ROUTE";

        public void Show(RouteMapDefinition map, Expedition expedition, int destination)
        {
            FastestRoute route = expedition.Route;
            startName.text = map.StationName(expedition.City.Index);
            destinationName.text = map.StationName(destination);
            if (route.Exists)
                duration.SetText("{0} MIN", route.Duration);
            else
                duration.text = noRouteText;
            fare.SetText("{0}", expedition.FareTo(new StationId(destination)));
            ShowStops(map, route);
        }

        private void ShowStops(RouteMapDefinition map, FastestRoute route)
        {
            for (int i = 0; i < stops.Length; i++)
                if (i < route.StopCount)
                    stops[i].Show(map.StationName(route.StopAt(i).Index), route.TimeAt(i));
                else
                    stops[i].Hide();
        }
    }
}
