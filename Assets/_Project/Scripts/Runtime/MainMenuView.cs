using System;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private MenuButton startButton;
        [SerializeField] private MenuButton quitButton;

        public event Action StartRequested;
        public event Action QuitRequested;

        private void OnEnable()
        {
            startButton.onClick.AddListener(RequestStart);
            quitButton.onClick.AddListener(RequestQuit);
        }

        private void OnDisable()
        {
            startButton.onClick.RemoveListener(RequestStart);
            quitButton.onClick.RemoveListener(RequestQuit);
        }

        private void RequestStart() => StartRequested?.Invoke();

        private void RequestQuit() => QuitRequested?.Invoke();
    }
}
