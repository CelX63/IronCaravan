using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.Runtime
{
    [RequireComponent(typeof(GamePause))]
    public sealed class PausePresenter : MonoBehaviour
    {
        [SerializeField] private UIScreen pauseScreen;
        [SerializeField] private PauseView pauseView;
        [SerializeField] private InputActionReference backAction;

        private readonly UIScreenStack _screens = new();
        private GamePause _game;
        private bool _isLeaving;

        private void Awake() => _game = GetComponent<GamePause>();

        private void OnEnable()
        {
            pauseView.BackRequested += GoBack;
            pauseView.MainMenuRequested += OpenMainMenu;
            backAction.action.performed += HandleBack;
            backAction.action.Enable();
        }

        private void OnDisable()
        {
            pauseView.BackRequested -= GoBack;
            pauseView.MainMenuRequested -= OpenMainMenu;
            backAction.action.performed -= HandleBack;
            backAction.action.Disable();
        }

        private void HandleBack(InputAction.CallbackContext _)
        {
            if (_isLeaving)
                return;
            if (_game.IsPaused)
                GoBack();
            else
                Pause();
        }

        private void Pause()
        {
            _game.Pause();
            _screens.Push(pauseScreen);
        }

        private void GoBack()
        {
            _screens.Back();
            if (_screens.Current == null)
                _game.Resume();
        }

        private void OpenMainMenu()
        {
            if (_isLeaving)
                return;
            _isLeaving = true;
            _screens.Clear();
            SceneManager.LoadSceneAsync(SceneNames.Boot);
        }
    }
}
