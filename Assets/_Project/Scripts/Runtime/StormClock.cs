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
        [SerializeField, Min(1)] private int lineCount = 1;
        [SerializeField, Min(0)] private int currentLine;

        private Weather _weather;
        private StormSchedule _schedule;

        public event Action<bool> StormChanged;

        public bool IsStorming => _weather.FactorOn(currentLine) > ClearFactor;

        private void Awake()
        {
            _weather = new Weather(lineCount);
            _schedule = new StormSchedule(_weather, Array.ConvertAll(storms, storm => storm.CreateStorm()));
        }

        private void Update()
        {
            if (locomotive.IsHeld || !_schedule.Tick(Time.deltaTime))
                return;
            locomotive.TravelTimeFactor = _weather.FactorOn(currentLine);
            StormChanged?.Invoke(IsStorming);
        }
    }
}
