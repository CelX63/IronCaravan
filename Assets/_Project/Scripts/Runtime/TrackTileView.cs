using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class TrackTileView : MonoBehaviour
    {
        private const float QuarterTurn = 90f;

        [SerializeField] private GameObject straight;
        [SerializeField] private GameObject bridge;
        [SerializeField] private GameObject curve;

        public void Show(TrackSides track, TerrainKind terrain)
        {
            bool isStraight = track is TrackSides.NorthSouth or TrackSides.EastWest;
            bool isBridge = terrain == TerrainKind.Gap;
            straight.SetActive(isStraight && !isBridge);
            bridge.SetActive(isStraight && isBridge);
            curve.SetActive(track != TrackSides.None && !isStraight);
            transform.localRotation = Quaternion.Euler(0f, CountQuarterTurns(track) * QuarterTurn, 0f);
        }

        private static int CountQuarterTurns(TrackSides track) => track switch
        {
            TrackSides.EastWest or TrackSides.SouthEast => 1,
            TrackSides.SouthWest => 2,
            TrackSides.NorthWest => 3,
            _ => 0
        };
    }
}
