using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Wagon")]
    public sealed class WagonDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private WagonKind kind;
        [SerializeField, Min(1)] private float mass = 12f;
        [SerializeField] private int capacity = 20;
        [SerializeField] private GameObject prefab;

        public string DisplayName => displayName;
        public WagonKind Kind => kind;
        public float Mass => mass;
        public int Capacity => capacity;
        public GameObject Prefab => prefab;
    }
}
