using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class StormClock : MonoBehaviour
    {
        private const float ClearFactor = 1f;

        [SerializeField] private LocomotiveController locomotive;
        [SerializeField] private StormDefinition[] storms;
        [SerializeField] private RouteMapDefinition map;
        [SerializeField, Min(0)] private int currentLine;

        private StormSchedule _schedule;

        public event Action<bool> StormChanged;

        public Weather Weather { get; private set; }
        public bool IsStorming => Weather.FactorOn(currentLine) > ClearFactor;

        private void Awake()
        {
            Weather = new Weather(map.LineCount);
            _schedule = new StormSchedule(Weather, Array.ConvertAll(storms, storm => storm.CreateStorm()));
        }

        private void Update()
        {
            bool wasStorming = IsStorming;
            if (locomotive.IsHeld || !_schedule.Tick(Time.deltaTime))
                return;
            locomotive.TravelTimeFactor = Weather.FactorOn(currentLine);
            if (IsStorming != wasStorming)
                StormChanged?.Invoke(IsStorming);
        }
    }
}
