using System.Collections;
using UnityEngine;

namespace Game.Runtime
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class FadeView : MonoBehaviour
    {
        private const float LongestStep = 1f / 30f;

        [SerializeField, Min(0.01f)] private float duration = 0.35f;

        private CanvasGroup _group;
        private float _target;

        private void Awake() => _group = GetComponent<CanvasGroup>();

        public IEnumerator Darken() => FadeTo(1f);

        public IEnumerator Lighten() => FadeTo(0f);

        private IEnumerator FadeTo(float target)
        {
            _target = target;
            _group.blocksRaycasts = true;
            while (Mathf.Approximately(_target, target) && !Mathf.Approximately(_group.alpha, target))
            {
                float step = Mathf.Min(Time.unscaledDeltaTime, LongestStep) / duration;
                _group.alpha = Mathf.MoveTowards(_group.alpha, target, step);
                yield return null;
            }
            _group.blocksRaycasts = _target > 0f;
        }
    }
}
