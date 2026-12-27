using UnityEngine;

namespace Game.Runtime
{
    public sealed class GamePause : MonoBehaviour
    {
        [SerializeField] private Behaviour[] pausedBehaviours;

        private bool[] _wasEnabled;

        public bool IsPaused { get; private set; }

        private void Awake() => _wasEnabled = new bool[pausedBehaviours.Length];

        private void OnDestroy() => Time.timeScale = 1f;

        public void Pause()
        {
            if (IsPaused)
                return;
            IsPaused = true;
            Time.timeScale = 0f;
            for (int i = 0; i < pausedBehaviours.Length; i++)
            {
                _wasEnabled[i] = pausedBehaviours[i].enabled;
                pausedBehaviours[i].enabled = false;
            }
        }

        public void Resume()
        {
            if (!IsPaused)
                return;
            IsPaused = false;
            Time.timeScale = 1f;
            for (int i = 0; i < pausedBehaviours.Length; i++)
                pausedBehaviours[i].enabled = _wasEnabled[i];
        }
    }
}
