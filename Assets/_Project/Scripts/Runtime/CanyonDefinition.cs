using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Canyon")]
    public sealed class CanyonDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private string[] rowsFromNorth;
        [SerializeField, Min(0)] private int startRow;
        [SerializeField, Min(0)] private int goalRow;
        [SerializeField, Min(1)] private int trackLimit = 13;

        public string DisplayName => displayName;

        public TrackMap CreateMap() => new(rowsFromNorth, startRow, goalRow, trackLimit);
    }
}
