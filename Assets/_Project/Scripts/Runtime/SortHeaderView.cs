using System;
using Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    [RequireComponent(typeof(MenuButton))]
    public sealed class SortHeaderView : MonoBehaviour
    {
        private const float LabelShift = 15f;

        [SerializeField] private MarketColumn column;
        [SerializeField] private RectTransform label;
        [SerializeField] private Image arrow;

        private MenuButton _button;
        private Vector2 _labelPosition;

        public event Action<MarketColumn> Clicked;

        private void Awake()
        {
            _button = GetComponent<MenuButton>();
            _labelPosition = label.anchoredPosition;
        }

        private void OnEnable() => _button.onClick.AddListener(RequestSort);

        private void OnDisable() => _button.onClick.RemoveListener(RequestSort);

        public void Show(MarketColumn sortedColumn, bool isDescending)
        {
            bool isSorted = column == sortedColumn;
            arrow.enabled = isSorted;
            arrow.rectTransform.localScale = new Vector3(1f, isDescending ? 1f : -1f, 1f);
            label.anchoredPosition = _labelPosition + (isSorted ? Vector2.left * LabelShift : Vector2.zero);
        }

        private void RequestSort() => Clicked?.Invoke(column);
    }
}
