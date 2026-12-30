using System;
using UnityEngine;

namespace Game.Runtime
{
    [Serializable]
    public sealed class CityPrices
    {
        [SerializeField] private CargoDefinition[] lowGoods;
        [SerializeField] private CargoDefinition[] highGoods;

        public CargoDefinition[] LowGoods => lowGoods;
        public CargoDefinition[] HighGoods => highGoods;
    }
}
