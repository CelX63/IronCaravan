using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class StormClock : MonoBehaviour
    {
        private const float ClearFactor = 1f;

        [SerializeField] private LocomotiveController locomotive;
        [SerializeField, Min(1f)] private float slowestFactor = 3f;

        private Expedition _expedition;
        private Journey _journey;

        public event Action<bool> StormChanged;

        public bool IsStorming { get; private set; }

        public void Begin(Expedition expedition)
        {
            _expedition = expedition;
            _journey = expedition.Journey;
        }

        private void Update()
        {
            if (locomotive.IsHeld)
                return;
            _expedition.Storms.Tick(Time.deltaTime);
            float factor = Mathf.Min(_expedition.Weather.FactorOn(_journey.CurrentLine), slowestFactor);
            locomotive.TravelTimeFactor = factor;
            bool isStorming = factor > ClearFactor;
            if (isStorming == IsStorming)
                return;
            IsStorming = isStorming;
            StormChanged?.Invoke(isStorming);
        }
    }
}
