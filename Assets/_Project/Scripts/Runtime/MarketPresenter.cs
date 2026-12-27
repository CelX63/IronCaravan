using Game.Collections;
using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class MarketPresenter : MonoBehaviour
    {
        [Header("Screen")]
        [SerializeField] private UIScreen marketScreen;
        [SerializeField] private MarketTableView table;
        [SerializeField] private CargoLoadView cargoLoad;
        [SerializeField] private TrainOrderView trainOrder;
        [SerializeField] private MarketActionsView actions;

        [Header("World")]
        [SerializeField] private GameScreens screens;
        [SerializeField] private TrainFollowView train;
        [SerializeField] private TrackEditorMode editorMode;
        [SerializeField] private InputActionReference openAction;

        [Header("Data")]
        [SerializeField] private CargoDefinition[] goods;

        private readonly LoadedCargo _cargo = new();
        private MarketBoard _board;
        private MarketColumn _column = MarketColumn.Price;
        private bool _isDescending = true;

        private void Awake()
        {
            _board = new MarketBoard(goods.Length);
            foreach (CargoDefinition item in goods)
                _board.Add(item.CreateItem());
            _board.SortBy(_column, _isDescending);
        }

        private void OnEnable()
        {
            openAction.action.performed += OpenMarket;
            openAction.action.Enable();
            table.SortRequested += Sort;
            actions.AutoLoadRequested += LoadWagon;
            actions.AutoArrangeRequested += ArrangeTrain;
            actions.BackRequested += screens.Back;
        }

        private void OnDisable()
        {
            openAction.action.performed -= OpenMarket;
            openAction.action.Disable();
            table.SortRequested -= Sort;
            actions.AutoLoadRequested -= LoadWagon;
            actions.AutoArrangeRequested -= ArrangeTrain;
            actions.BackRequested -= screens.Back;
        }

        private void OpenMarket(InputAction.CallbackContext _)
        {
            if (screens.IsOpen || editorMode.IsEditing || !train.IsWhole)
                return;
            ShowTable();
            ShowTrain();
            screens.Open(marketScreen);
        }

        private void Sort(MarketColumn column)
        {
            _isDescending = column != _column || !_isDescending;
            _column = column;
            _board.SortBy(_column, _isDescending);
            ShowTable();
        }

        private void LoadWagon()
        {
            DLNode<WagonState> wagon = train.FindCargoWagon();
            _cargo.Fill(_board, train.DefinitionOf(wagon.Value).Capacity);
            train.Load(wagon, _cargo.Weight);
            ShowTable();
            ShowTrain();
        }

        private void ArrangeTrain()
        {
            train.AutoArrange();
            ShowTrain();
        }

        private void ShowTable()
        {
            table.ShowOrder(_column, _isDescending);
            table.Show(_board, _cargo);
        }

        private void ShowTrain()
        {
            DLNode<WagonState> wagon = train.FindCargoWagon();
            if (wagon == null)
                cargoLoad.ShowNoWagon();
            else
                cargoLoad.Show(wagon.Value.Load, train.DefinitionOf(wagon.Value).Capacity);
            trainOrder.Show(train);
            actions.SetAvailable(wagon != null, train.WagonCount > 1);
        }
    }
}
