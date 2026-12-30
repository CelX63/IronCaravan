using System;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class MarketPresenter : MonoBehaviour
    {
        [SerializeField] private UIScreen marketScreen;
        [SerializeField] private MarketTableView table;
        [SerializeField] private MarketSummaryView summary;
        [SerializeField] private TrainOrderView trainOrder;
        [SerializeField] private MarketActionsView actions;
        [SerializeField] private GameScreens screens;

        private Market _market;
        private MarketColumn _column = MarketColumn.Price;
        private bool _isDescending = true;

        public event Action TrainChanged;

        private void OnEnable()
        {
            table.SortRequested += Sort;
            table.TradeRequested += Trade;
            actions.SellAllRequested += SellAll;
            actions.AutoLoadRequested += LoadTrain;
            actions.AutoArrangeRequested += ArrangeTrain;
            actions.BackRequested += screens.Back;
        }

        private void OnDisable()
        {
            table.SortRequested -= Sort;
            table.TradeRequested -= Trade;
            actions.SellAllRequested -= SellAll;
            actions.AutoLoadRequested -= LoadTrain;
            actions.AutoArrangeRequested -= ArrangeTrain;
            actions.BackRequested -= screens.Back;
        }

        public void Begin(Expedition expedition, PriceBook prices, string city)
        {
            _market = new Market(expedition, prices);
            _market.Board.SortBy(_column, _isDescending);
            summary.ShowCity(city);
        }

        public void Open()
        {
            if (screens.IsOpen)
                return;
            Show();
            screens.Open(marketScreen);
        }

        private void Sort(MarketColumn column)
        {
            _isDescending = column != _column || !_isDescending;
            _column = column;
            _market.Board.SortBy(_column, _isDescending);
            Show();
        }

        private void Trade(CargoItem item)
        {
            if (_market.TryTrade(item))
                ShowChange();
        }

        private void SellAll()
        {
            _market.SellAll();
            ShowChange();
        }

        private void LoadTrain()
        {
            _market.AutoLoad();
            ShowChange();
        }

        private void ArrangeTrain()
        {
            TrainArranger.PutHeavyWagonsFirst(_market.Train);
            ShowChange();
        }

        private void ShowChange()
        {
            Show();
            TrainChanged?.Invoke();
        }

        private void Show()
        {
            table.ShowOrder(_column, _isDescending);
            table.Show(_market);
            summary.Show(_market);
            trainOrder.Show(_market.Train);
            actions.SetAvailable(_market.Train.LoadWeight > 0f, _market.CanAutoLoad, _market.Train.WagonCount > 1);
        }
    }
}
