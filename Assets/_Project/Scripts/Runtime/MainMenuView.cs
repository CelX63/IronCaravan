using System;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private MenuButton startButton;
        [SerializeField] private MenuButton trackEditorButton;
        [SerializeField] private MenuButton stationButton;
        [SerializeField] private MenuButton quitButton;

        public event Action StartRequested;
        public event Action TrackEditorRequested;
        public event Action StationRequested;
        public event Action QuitRequested;

        private void OnEnable()
        {
            startButton.onClick.AddListener(RequestStart);
            trackEditorButton.onClick.AddListener(RequestTrackEditor);
            stationButton.onClick.AddListener(RequestStation);
            quitButton.onClick.AddListener(RequestQuit);
        }

        private void OnDisable()
        {
            startButton.onClick.RemoveListener(RequestStart);
            trackEditorButton.onClick.RemoveListener(RequestTrackEditor);
            stationButton.onClick.RemoveListener(RequestStation);
            quitButton.onClick.RemoveListener(RequestQuit);
        }

        private void RequestStart() => StartRequested?.Invoke();

        private void RequestTrackEditor() => TrackEditorRequested?.Invoke();

        private void RequestStation() => StationRequested?.Invoke();

        private void RequestQuit() => QuitRequested?.Invoke();
    }
}
