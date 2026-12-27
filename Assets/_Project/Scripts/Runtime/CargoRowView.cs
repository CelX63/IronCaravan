using System;
using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Runtime
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class CargoRowView : Button, IPointerMoveHandler
    {
        [Header("Row")]
        [SerializeField] private Image highlight;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text priceLevel;
        [SerializeField] private TMP_Text price;
        [SerializeField] private TMP_Text weight;
        [SerializeField] private TMP_Text rarity;
        [SerializeField] private TMP_Text wagonMark;

        [Header("Action")]
        [SerializeField] private GameObject action;
        [SerializeField] private TMP_Text actionLabel;

        [Header("Colors")]
        [SerializeField] private Color goodColor = Color.green;
        [SerializeField] private Color highColor = Color.red;
        [SerializeField] private Color blockedColor = Color.red;

        private AudioSource _tick;
        private CargoItem _item;
        private TradeState _state;
        private bool _isFocused;

        public event Action<CargoItem> TradeRequested;

        protected override void Awake()
        {
            base.Awake();
            _tick = GetComponent<AudioSource>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            onClick.AddListener(RequestTrade);
        }

        protected override void OnDisable()
        {
            onClick.RemoveListener(RequestTrade);
            base.OnDisable();
        }

        public void OnPointerMove(PointerEventData eventData) => Select();

        public override Selectable FindSelectableOnRight()
        {
            Selectable next = base.FindSelectableOnRight();
            return next.IsBlocked() ? next.FindSelectableOnDown() : next;
        }

        public void Show(CargoItem item, PriceLevel level, TradeState state)
        {
            _item = item;
            _state = state;
            gameObject.SetActive(true);
            highlight.enabled = state == TradeState.CanSell;
            itemName.text = item.Name;
            price.SetText("{0}", item.Price);
            weight.SetText("{0} T", item.Weight);
            rarity.text = item.Rarity.ToString().ToUpperInvariant();
            priceLevel.enabled = level != PriceLevel.Normal;
            priceLevel.text = level == PriceLevel.Low ? "LOW" : "HIGH";
            priceLevel.color = level == PriceLevel.Low ? goodColor : highColor;
            ShowState();
        }

        public void Hide() => gameObject.SetActive(false);

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            if (!Application.isPlaying || !gameObject.activeInHierarchy)
                return;
            _isFocused = state is SelectionState.Selected or SelectionState.Pressed;
            ShowState();
        }

        private void ShowState()
        {
            bool isLoaded = _state == TradeState.CanSell;
            bool isBlocked = _state is TradeState.NoGold or TradeState.NoRoom;
            action.SetActive(_isFocused && !isBlocked);
            actionLabel.text = isLoaded ? "SELL" : "BUY";
            wagonMark.enabled = _isFocused ? isBlocked : isLoaded;
            wagonMark.text = isLoaded ? "LOADED" : _state == TradeState.NoGold ? "NO GOLD" : "NO ROOM";
            wagonMark.color = isLoaded ? goodColor : blockedColor;
        }

        private void RequestTrade()
        {
            _tick.Play();
            TradeRequested?.Invoke(_item);
        }
    }
}
