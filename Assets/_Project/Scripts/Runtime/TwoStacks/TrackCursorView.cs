using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class TrackCursorView : MonoBehaviour
    {
        [SerializeField] private TrackTileView allowedTile;
        [SerializeField] private TrackTileView blockedTile;
        [SerializeField, Min(0f)] private float cliffHeight = 0.9f;

        public void Show(Vector3 position, TrackSides track, TerrainKind terrain, bool isAllowed)
        {
            float height = terrain == TerrainKind.Cliff ? cliffHeight : 0f;
            transform.localPosition = position + Vector3.up * height;
            allowedTile.gameObject.SetActive(isAllowed);
            blockedTile.gameObject.SetActive(!isAllowed);
            TrackTileView visibleTile = isAllowed ? allowedTile : blockedTile;
            visibleTile.Show(track, terrain);
        }

        public void Hide()
        {
            allowedTile.gameObject.SetActive(false);
            blockedTile.gameObject.SetActive(false);
        }
    }
}
