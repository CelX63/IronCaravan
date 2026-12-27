using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class Expedition
    {
        private readonly RouteMap _map;
        private readonly FareBook _fares;
        private readonly bool[] _hasTrack;

        public Expedition(RouteMap map, FareBook fares, StationId city, int gold, params Storm[] storms)
        {
            _map = map;
            _fares = fares;
            _hasTrack = new bool[map.LineCount];
            Array.Fill(_hasTrack, true);
            City = city;
            Gold = gold;
            Weather = new Weather(map.LineCount);
            Storms = new StormSchedule(Weather, storms);
            Route = new FastestRoute(map, Weather);
        }

        public StationId City { get; private set; }
        public int Gold { get; private set; }
        public int Profit { get; private set; }
        public int TrackTiles { get; internal set; }
        public int Boilers { get; internal set; }
        public Weather Weather { get; }
        public StormSchedule Storms { get; }
        public FastestRoute Route { get; }
        public Journey Journey { get; private set; }
        public ArrivalReport LastArrival { get; private set; }
        public ExpeditionTrain Train { get; } = new();
        public bool HasArrived { get; private set; }
        public bool CanDepart => Route.StopCount > 1;

        public bool HasTrack(int line) => _hasTrack[line];

        public void RemoveTrack(int line)
        {
            _hasTrack[line] = false;
            Weather.Close(line);
            _fares.SetTrack(line, false);
        }

        public void BuildTrack(int line)
        {
            _hasTrack[line] = true;
            Weather.CalmDown(line);
            _fares.SetTrack(line, true);
        }

        public int FareTo(StationId destination) => _fares.FareBetween(City, destination);

        public void PlanRouteTo(StationId destination) => Route.Find(City, destination);

        public void Depart()
        {
            Journey = new Journey(Route, _map);
            HasArrived = false;
        }

        public void Arrive(RingQueue<int> keptWagons)
        {
            if (Journey == null)
                throw new InvalidOperationException("The train has not departed.");
            int wagonsLost = Train.WagonCount - keptWagons.Count;
            Train.Keep(keptWagons);
            LastArrival = Train.LetTravellersOff(FareTo(Journey.Destination), _fares.VipMultiplier, wagonsLost);
            Trade(LastArrival.Income);
            City = Journey.Destination;
            Journey = null;
            HasArrived = true;
        }

        internal void Trade(int income)
        {
            Gold += income;
            Profit += income;
        }

        internal void Spend(int price) => Gold -= price;
    }
}
