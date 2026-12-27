using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Wave")]
    public sealed class WaveDefinition : ScriptableObject
    {
        [Header("Arrival")]
        [SerializeField, Min(1)] private int banditCount = 2;
        [SerializeField, Min(0f)] private float firstArrival = 20f;
        [SerializeField, Min(1f)] private float repeatInterval = 60f;
        [SerializeField, Min(0f)] private float spawnInterval = 0.8f;

        [Header("Attack")]
        [SerializeField, Min(0.1f)] private float rideSpeed = 7f;
        [SerializeField, Min(0f)] private float aimTime = 2f;

        public float RideSpeed => rideSpeed;
        public float AimTime => aimTime;

        public BanditWave CreateWave() => new(banditCount, firstArrival, repeatInterval, spawnInterval);
    }
}
