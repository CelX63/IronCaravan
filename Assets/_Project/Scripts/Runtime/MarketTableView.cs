using System;
using Game.Simulation;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Runtime
{
    public sealed class MarketTableView : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private SortHeaderView[] headers;
        [SerializeField] private CargoRowView[] rows;
        [SerializeField] private RowScrollbar scrollbar;

        private MarketBoard _board;
        private LoadedCargo _cargo;

        public event Action<MarketColumn> SortRequested;

        private void OnEnable()
        {
            foreach (SortHeaderView header in headers)
                header.Clicked += RequestSort;
            scrollbar.Scrolled += ShowRows;
        }

        private void OnDisable()
        {
            foreach (SortHeaderView header in headers)
                header.Clicked -= RequestSort;
            scrollbar.Scrolled -= ShowRows;
        }

        public void Show(MarketBoard board, LoadedCargo cargo)
        {
            _board = board;
            _cargo = cargo;
            scrollbar.SetRows(rows.Length, board.Count);
            ShowRows();
        }

        public void ShowOrder(MarketColumn column, bool isDescending)
        {
            foreach (SortHeaderView header in headers)
                header.Show(column, isDescending);
        }

        public void OnScroll(PointerEventData eventData) =>
            scrollbar.ScrollBy(-Math.Sign(eventData.scrollDelta.y));

        private void ShowRows()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                int row = scrollbar.FirstRow + i;
                if (row < _board.Count)
                    rows[i].Show(_board[row], _cargo.Contains(_board[row]));
                else
                    rows[i].Hide();
            }
        }

        private void RequestSort(MarketColumn column) => SortRequested?.Invoke(column);
    }
}
