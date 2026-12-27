using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class FareBook
    {
        private readonly RoutePlanner _planner;
        private readonly Weather _clearWeather;
        private readonly ArrayStack<StationId> _route;
        private readonly float _farePerMinute;

        public FareBook(RouteMap map, float farePerMinute, int vipMultiplier)
        {
            _clearWeather = new Weather(map.LineCount);
            _planner = new RoutePlanner(map, _clearWeather);
            _route = new ArrayStack<StationId>(map.StationCount);
            _farePerMinute = farePerMinute;
            VipMultiplier = vipMultiplier;
        }

        public int VipMultiplier { get; }

        public int FareBetween(StationId start, StationId goal)
        {
            bool isReachable = _planner.TryFindFastest(start, goal, _route, out float minutes);
            return isReachable ? (int)MathF.Round(minutes * _farePerMinute) : 0;
        }

        internal void SetTrack(int line, bool isBuilt)
        {
            if (isBuilt)
                _clearWeather.CalmDown(line);
            else
                _clearWeather.Close(line);
        }
    }
}
