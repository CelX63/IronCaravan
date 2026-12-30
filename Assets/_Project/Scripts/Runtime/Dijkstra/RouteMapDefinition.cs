using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Route Map")]
    public sealed class RouteMapDefinition : ScriptableObject
    {
        [SerializeField] private string[] stationNames;
        [SerializeField] private RouteLineDefinition[] lines;
        [SerializeField, Min(0)] private int startStation;
        [SerializeField, Min(0)] private int firstDestination;

        public int StationCount => stationNames.Length;
        public int LineCount => lines.Length;
        public int StartStation => startStation;
        public int FirstDestination => firstDestination;

        public string StationName(int station) => stationNames[station];

        public float Minutes(int line) => lines[line].Minutes;

        public RouteMap CreateMap()
        {
            var map = new RouteMap(stationNames.Length, lines.Length);
            foreach (RouteLineDefinition line in lines)
                map.Connect(new StationId(line.From), new StationId(line.To), line.Minutes);
            return map;
        }
    }
}
