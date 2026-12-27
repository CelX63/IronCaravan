using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Storm")]
    public sealed class StormDefinition : ScriptableObject
    {
        [SerializeField, Min(0)] private int line;
        [SerializeField, Min(0f)] private float firstStart = 35f;
        [SerializeField, Min(1f)] private float duration = 15f;
        [SerializeField, Min(2f)] private float repeatInterval = 60f;
        [SerializeField, Min(1f)] private float travelTimeFactor = 2f;
        [SerializeField] private bool closesLine;

        private float Factor => closesLine ? float.PositiveInfinity : travelTimeFactor;

        public Storm CreateStorm() => new(line, firstStart, duration, repeatInterval, Factor);
    }
}
