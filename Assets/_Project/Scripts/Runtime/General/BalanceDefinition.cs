using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Balance")]
    public sealed class BalanceDefinition : ScriptableObject
    {
        [Header("World")]
        [SerializeField] private RouteMapDefinition map;
        [SerializeField] private StormDefinition[] storms;
        [SerializeField] private CanyonDefinition canyon;
        [SerializeField] private int[] linesWithoutTrack;

        [Header("New game")]
        [SerializeField, Min(0)] private int startGold = 100;
        [SerializeField] private WagonKind[] startWagons;

        [Header("Fares")]
        [SerializeField, Min(0f)] private float farePerMinute = 1f;
        [SerializeField, Min(1)] private int vipMultiplier = 5;

        [Header("Journey")]
        [SerializeField, Min(1f)] private float metersPerMinute = 12f;
        [SerializeField, Min(0f)] private float boilerSpeedBonus = 0.25f;

        [Header("Wagons")]
        [SerializeField] private WagonDefinition cargoWagon;
        [SerializeField] private WagonDefinition armoredWagon;

        public RouteMapDefinition Map => map;
        public float MetersPerMinute => metersPerMinute;

        public WagonDefinition WagonOf(WagonKind kind) => kind == WagonKind.Armored ? armoredWagon : cargoWagon;

        private void AddWagonTo(Expedition expedition, WagonKind kind) =>
            expedition.Train.AddWagon(kind, WagonOf(kind).Capacity, WagonOf(kind).Mass);

        public float SpeedFactorOf(Expedition expedition) => 1f + expedition.Boilers * boilerSpeedBonus;

        public Expedition CreateExpedition()
        {
            RouteMap routes = map.CreateMap();
            var expedition = new Expedition(routes, new FareBook(routes, farePerMinute, vipMultiplier),
                new StationId(map.StartStation), startGold, Array.ConvertAll(storms, storm => storm.CreateStorm()));
            expedition.CloseLinesUntilBuilt(canyon.CreateMap(), linesWithoutTrack);
            foreach (WagonKind kind in startWagons)
                AddWagonTo(expedition, kind);
            return expedition;
        }
    }
}
