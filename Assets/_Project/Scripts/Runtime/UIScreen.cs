using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Runtime
{
    [RequireComponent(typeof(CanvasGroup), typeof(AudioSource))]
    public sealed class UIScreen : MonoBehaviour
    {
        private const float PixelSize = 3f;
        private const float LongestStep = 1f / 30f;

        [SerializeField] private RectTransform panel;
        [SerializeField] private Selectable firstSelected;
        [SerializeField] private Selectable fallbackSelected;
        [SerializeField] private bool hidesWhenCovered;

        [Header("Motion")]
        [SerializeField, Min(0f)] private float slideDistance = 48f;
        [SerializeField, Min(0.01f)] private float openDuration = 0.2f;
        [SerializeField, Min(0.01f)] private float closeDuration = 0.15f;

        private CanvasGroup _group;
        private AudioSource _paperSound;
        private GameObject _lastSelected;
        private Vector2 _restPosition;
        private float _visibility;

        public bool IsOpen { get; private set; }
        public bool IsVisible => _group.alpha > 0f;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _paperSound = GetComponent<AudioSource>();
            _restPosition = panel.anchoredPosition;
        }

        private void Update()
        {
            float target = IsOpen ? 1f : 0f;
            float duration = IsOpen ? openDuration : closeDuration;
            float step = Mathf.Min(Time.unscaledDeltaTime, LongestStep) / duration;
            _visibility = Mathf.MoveTowards(_visibility, target, step);
            PlacePanel();
            if (Mathf.Approximately(_visibility, target))
                FinishMotion();
        }

        public void Open()
        {
            _group.alpha = 1f;
            StartMotion(true);
            Select(FirstUsable().gameObject);
        }

        public void Close()
        {
            StartMotion(false);
            Select(null);
        }

        public void Suspend()
        {
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            _lastSelected = selected != null ? selected : FirstUsable().gameObject;
            if (hidesWhenCovered)
                SetCovered(true);
        }

        public void Resume()
        {
            if (hidesWhenCovered)
                SetCovered(false);
            Select(_lastSelected);
        }

        private Selectable FirstUsable() => firstSelected.IsInteractable() ? firstSelected : fallbackSelected;

        private void SetCovered(bool isCovered)
        {
            _visibility = 1f;
            PlacePanel();
            enabled = false;
            _group.alpha = isCovered ? 0f : 1f;
            _group.blocksRaycasts = !isCovered;
        }

        private void StartMotion(bool isOpen)
        {
            IsOpen = isOpen;
            _group.blocksRaycasts = isOpen;
            _paperSound.Play();
            PlacePanel();
            enabled = true;
        }

        private void FinishMotion()
        {
            enabled = false;
            _group.alpha = IsOpen ? 1f : 0f;
        }

        private void PlacePanel()
        {
            float remaining = (1f - _visibility) * (1f - _visibility);
            float offset = Mathf.Round(remaining * slideDistance / PixelSize) * PixelSize;
            panel.anchoredPosition = _restPosition + Vector2.down * offset;
        }

        private static void Select(GameObject target) => EventSystem.current.SetSelectedGameObject(target);
    }
}
