using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Cargo")]
    public sealed class CargoDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int price = 10;
        [SerializeField, Min(0.1f)] private float weight = 1f;
        [SerializeField] private CargoRarity rarity;

        public CargoItem CreateItem() => new(displayName, price, weight, rarity);
    }
}
