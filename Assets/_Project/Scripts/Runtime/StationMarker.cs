using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Runtime
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class StationMarker : Selectable
    {
        [Header("Parts")]
        [SerializeField] private Image face;
        [SerializeField] private Image faceLight;
        [SerializeField] private Image ring;
        [SerializeField] private Image ringGap;
        [SerializeField] private Image trainIcon;

        [Header("Looks")]
        [SerializeField] private int station;
        [SerializeField] private Color idleColor = Color.white;
        [SerializeField] private Color routeColor = Color.red;
        [SerializeField] private Color hoverColor = Color.yellow;

        private AudioSource _tick;
        private bool _isMarked;
        private bool _isHovered;

        public event Action<int> Chosen;

        protected override void Awake()
        {
            base.Awake();
            _tick = GetComponent<AudioSource>();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            _tick.Play();
            Chosen?.Invoke(station);
        }

        public void Show(bool isOnRoute, bool isDestination, bool isCity)
        {
            interactable = !isCity;
            trainIcon.enabled = isCity;
            _isMarked = isOnRoute || isDestination;
            ring.enabled = isDestination;
            ringGap.enabled = isDestination;
            PaintFace();
        }

        public override Selectable FindSelectableOnUp()
        {
            Selectable next = base.FindSelectableOnUp();
            return IsCity(next) ? next.FindSelectableOnUp() : next;
        }

        public override Selectable FindSelectableOnDown()
        {
            Selectable next = base.FindSelectableOnDown();
            return IsCity(next) ? next.FindSelectableOnDown() : next;
        }

        public override Selectable FindSelectableOnLeft()
        {
            Selectable next = base.FindSelectableOnLeft();
            return IsCity(next) ? next.FindSelectableOnLeft() : next;
        }

        public override Selectable FindSelectableOnRight()
        {
            Selectable next = base.FindSelectableOnRight();
            return IsCity(next) ? next.FindSelectableOnRight() : next;
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            _isHovered = state == SelectionState.Highlighted;
            PaintFace();
        }

        private static bool IsCity(Selectable next) => next is StationMarker && !next.IsInteractable();

        private void PaintFace()
        {
            if (face == null)
                return;
            face.color = _isHovered ? hoverColor : _isMarked ? routeColor : idleColor;
            faceLight.enabled = _isMarked;
        }
    }
}
