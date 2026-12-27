using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Runtime
{
    public sealed class RowScrollbar : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        private const float PixelSize = 3f;

        [SerializeField] private RectTransform thumb;
        [SerializeField, Min(PixelSize)] private float shortestThumb = 36f;

        private int _lastFirstRow;

        public event Action Scrolled;

        public int FirstRow { get; private set; }

        private RectTransform Track => (RectTransform)transform;
        private float FreeLength => Track.rect.height - thumb.rect.height;

        public void SetRows(int visibleRows, int totalRows)
        {
            _lastFirstRow = Mathf.Max(0, totalRows - visibleRows);
            FirstRow = Mathf.Min(FirstRow, _lastFirstRow);
            gameObject.SetActive(_lastFirstRow > 0);
            float share = Mathf.Min(1f, visibleRows / (float)Mathf.Max(1, totalRows));
            float length = Mathf.Max(shortestThumb, Snap(Track.rect.height * share));
            thumb.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, length);
            PlaceThumb();
        }

        public void ScrollBy(int rows) => ScrollTo(FirstRow + rows);

        public void ScrollTo(int row)
        {
            row = Mathf.Clamp(row, 0, _lastFirstRow);
            if (row == FirstRow)
                return;
            FirstRow = row;
            PlaceThumb();
            Scrolled?.Invoke();
        }

        public void OnPointerDown(PointerEventData eventData) => FollowPointer(eventData);

        public void OnDrag(PointerEventData eventData) => FollowPointer(eventData);

        private void FollowPointer(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                Track, eventData.position, eventData.pressEventCamera, out Vector2 point);
            float thumbTop = Track.rect.yMax - point.y - thumb.rect.height / 2f;
            ScrollTo(Mathf.RoundToInt(Mathf.Clamp01(thumbTop / FreeLength) * _lastFirstRow));
        }

        private void PlaceThumb()
        {
            float progress = _lastFirstRow == 0 ? 0f : FirstRow / (float)_lastFirstRow;
            thumb.anchoredPosition = Vector2.down * Snap(progress * FreeLength);
        }

        private static float Snap(float length) => Mathf.Round(length / PixelSize) * PixelSize;
    }
}
