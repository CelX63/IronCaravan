using System;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class PauseView : MonoBehaviour
    {
        [SerializeField] private MenuButton resumeButton;
        [SerializeField] private MenuButton mainMenuButton;

        public event Action BackRequested;
        public event Action MainMenuRequested;

        private void OnEnable()
        {
            resumeButton.onClick.AddListener(RequestBack);
            mainMenuButton.onClick.AddListener(RequestMainMenu);
        }

        private void OnDisable()
        {
            resumeButton.onClick.RemoveListener(RequestBack);
            mainMenuButton.onClick.RemoveListener(RequestMainMenu);
        }

        private void RequestBack() => BackRequested?.Invoke();

        private void RequestMainMenu() => MainMenuRequested?.Invoke();
    }
}
