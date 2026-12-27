using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Station")]
    public sealed class StationDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;

        [Header("Platform")]
        [SerializeField, Min(1)] private int platformCapacity = 8;
        [SerializeField, Min(0.1f)] private float arrivalInterval = 2f;
        [SerializeField, Min(1f)] private float shortestPatience = 14f;
        [SerializeField, Min(1f)] private float longestPatience = 26f;

        [Header("VIP")]
        [SerializeField, Min(0f)] private float firstVipArrival = 15f;
        [SerializeField, Min(1f)] private float vipInterval = 30f;
        [SerializeField, Min(1f)] private float vipPatience = 18f;

        [Header("Telegraph")]
        [SerializeField, Min(0.1f)] private float telegramInterval = 5f;
        [SerializeField, TextArea] private string[] telegrams;

        public string DisplayName => displayName;
        public int PlatformCapacity => platformCapacity;
        public float ArrivalInterval => arrivalInterval;
        public float ShortestPatience => shortestPatience;
        public float LongestPatience => longestPatience;
        public float FirstVipArrival => firstVipArrival;
        public float VipInterval => vipInterval;
        public float VipPatience => vipPatience;
        public float TelegramInterval => telegramInterval;
        public IReadOnlyList<string> Telegrams => telegrams;
    }
}
