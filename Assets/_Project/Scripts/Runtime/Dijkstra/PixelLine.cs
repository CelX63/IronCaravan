using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PixelLine : MaskableGraphic
    {
        private const int PixelSize = 3;
        private const int DashPeriod = 12;
        private const int DashLength = 7;

        [SerializeField] private Vector2Int[] points;
        [SerializeField, Min(PixelSize)] private int thickness = 9;
        [SerializeField] private bool isDashed;

        public void Draw(Color lineColor, int lineThickness, bool dashed)
        {
            color = lineColor;
            thickness = lineThickness;
            isDashed = dashed;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            for (int i = 1; i < points.Length; i++)
                AddSegment(mesh, points[i - 1], points[i]);
        }

        private void AddSegment(VertexHelper mesh, Vector2Int from, Vector2Int to)
        {
            Vector2Int span = to - from;
            int steps = Mathf.Max(Mathf.Abs(span.x), Mathf.Abs(span.y)) / PixelSize;
            var step = new Vector2Int(System.Math.Sign(span.x), System.Math.Sign(span.y)) * PixelSize;
            for (int i = 0; i <= steps; i++)
                if (!isDashed || i % DashPeriod < DashLength)
                    AddBlock(mesh, from + step * i);
        }

        private void AddBlock(VertexHelper mesh, Vector2Int center)
        {
            int before = thickness / (PixelSize * 2) * PixelSize;
            float left = center.x - before;
            float top = before - center.y;
            int first = mesh.currentVertCount;
            Color32 tint = color;
            mesh.AddVert(new Vector3(left, top), tint, Vector4.zero);
            mesh.AddVert(new Vector3(left + thickness, top), tint, Vector4.zero);
            mesh.AddVert(new Vector3(left + thickness, top - thickness), tint, Vector4.zero);
            mesh.AddVert(new Vector3(left, top - thickness), tint, Vector4.zero);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }
    }
}
