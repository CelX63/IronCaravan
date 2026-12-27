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

        public void Show(bool isOnRoute, bool isDestination)
        {
            _isMarked = isOnRoute || isDestination;
            ring.enabled = isDestination;
            ringGap.enabled = isDestination;
            PaintFace();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            _isHovered = state == SelectionState.Highlighted;
            PaintFace();
        }

        private void PaintFace()
        {
            if (face == null)
                return;
            face.color = _isHovered ? hoverColor : _isMarked ? routeColor : idleColor;
            faceLight.enabled = _isMarked;
        }
    }
}
