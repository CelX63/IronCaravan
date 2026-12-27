using System;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class QuitConfirmView : MonoBehaviour
    {
        [SerializeField] private MenuButton backButton;
        [SerializeField] private MenuButton quitButton;

        public event Action BackRequested;
        public event Action QuitConfirmed;

        private void OnEnable()
        {
            backButton.onClick.AddListener(RequestBack);
            quitButton.onClick.AddListener(ConfirmQuit);
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveListener(RequestBack);
            quitButton.onClick.RemoveListener(ConfirmQuit);
        }

        private void RequestBack() => BackRequested?.Invoke();

        private void ConfirmQuit() => QuitConfirmed?.Invoke();
    }
}
