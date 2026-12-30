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

        private Market _market;

        public event Action<MarketColumn> SortRequested;
        public event Action<CargoItem> TradeRequested;

        private void OnEnable()
        {
            foreach (SortHeaderView header in headers)
                header.Clicked += RequestSort;
            foreach (CargoRowView row in rows)
                row.TradeRequested += RequestTrade;
            scrollbar.Scrolled += ShowRows;
        }

        private void OnDisable()
        {
            foreach (SortHeaderView header in headers)
                header.Clicked -= RequestSort;
            foreach (CargoRowView row in rows)
                row.TradeRequested -= RequestTrade;
            scrollbar.Scrolled -= ShowRows;
        }

        public void Show(Market market)
        {
            _market = market;
            scrollbar.SetRows(rows.Length, market.Board.Count);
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
                if (row < _market.Board.Count)
                    ShowRow(rows[i], _market.Board[row]);
                else
                    rows[i].Hide();
            }
        }

        private void ShowRow(CargoRowView row, CargoItem item) =>
            row.Show(item, _market.LevelOf(item), _market.StateOf(item));

        private void RequestTrade(CargoItem item) => TradeRequested?.Invoke(item);

        private void RequestSort(MarketColumn column) => SortRequested?.Invoke(column);
    }
}
