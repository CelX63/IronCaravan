using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Runtime
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class MenuButton : Button, IPointerMoveHandler
    {
        [Header("Parts")]
        [SerializeField] private Image face;
        [SerializeField] private Image focusFrame;
        [SerializeField] private Image arrow;
        [SerializeField] private RectTransform content;
        [SerializeField] private TMP_Text label;

        [Header("Looks")]
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite hoverSprite;
        [SerializeField] private Sprite pressedSprite;
        [SerializeField] private Sprite disabledSprite;
        [SerializeField] private Color labelColor = Color.white;
        [SerializeField] private Color disabledLabelColor = Color.gray;
        [SerializeField, Min(0f)] private float pressDepth = 3f;

        private AudioSource _tick;
        private bool _isPointerInside;

        protected override void Awake()
        {
            base.Awake();
            _tick = GetComponent<AudioSource>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            onClick.AddListener(PlayTick);
        }

        protected override void OnDisable()
        {
            _isPointerInside = false;
            onClick.RemoveListener(PlayTick);
            base.OnDisable();
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            _isPointerInside = true;
            base.OnPointerEnter(eventData);
        }

        public void OnPointerMove(PointerEventData eventData) => Select();

        public override void OnPointerExit(PointerEventData eventData)
        {
            _isPointerInside = false;
            base.OnPointerExit(eventData);
        }

        public override Selectable FindSelectableOnUp()
        {
            Selectable next = base.FindSelectableOnUp();
            return next.IsBlocked() ? next.FindSelectableOnUp() : next;
        }

        public override Selectable FindSelectableOnDown()
        {
            Selectable next = base.FindSelectableOnDown();
            return next.IsBlocked() ? next.FindSelectableOnDown() : next;
        }

        public override Selectable FindSelectableOnRight()
        {
            Selectable next = base.FindSelectableOnRight();
            return next.IsBlocked() ? next.FindSelectableOnDown() : next;
        }

        public override Selectable FindSelectableOnLeft()
        {
            Selectable next = base.FindSelectableOnLeft();
            return next.IsBlocked() ? next.FindSelectableOnDown() : next;
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            if (face == null || !gameObject.activeInHierarchy)
                return;
            bool isDisabled = state == SelectionState.Disabled;
            bool isPressed = state == SelectionState.Pressed;
            bool isSelected = state == SelectionState.Selected;
            bool isHovered = isSelected && _isPointerInside;

            face.sprite = isDisabled ? disabledSprite : isPressed ? pressedSprite : isHovered ? hoverSprite : normalSprite;
            face.raycastTarget = !isDisabled;
            label.color = isDisabled ? disabledLabelColor : labelColor;
            focusFrame.enabled = isSelected && !isHovered;
            arrow.enabled = isSelected;
            content.anchoredPosition = isPressed ? Vector2.down * pressDepth : Vector2.zero;
        }

        private void PlayTick() => _tick.Play();
    }
}
