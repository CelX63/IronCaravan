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

        [Header("Looks")]
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite hoverSprite;
        [SerializeField] private Sprite pressedSprite;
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

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            if (!gameObject.activeInHierarchy)
                return;
            bool isPressed = state == SelectionState.Pressed;
            bool isSelected = state == SelectionState.Selected;
            bool isHovered = isSelected && _isPointerInside;

            face.sprite = isPressed ? pressedSprite : isHovered ? hoverSprite : normalSprite;
            focusFrame.enabled = isSelected && !isHovered;
            arrow.enabled = isSelected;
            content.anchoredPosition = isPressed ? Vector2.down * pressDepth : Vector2.zero;
        }

        private void PlayTick() => _tick.Play();
    }
}
