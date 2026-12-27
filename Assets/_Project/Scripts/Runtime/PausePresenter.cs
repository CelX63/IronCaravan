using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Runtime
{
    [RequireComponent(typeof(GameScreens))]
    public sealed class PausePresenter : MonoBehaviour
    {
        [SerializeField] private PauseView pauseView;

        private GameScreens _screens;

        private void Awake() => _screens = GetComponent<GameScreens>();

        private void OnEnable()
        {
            pauseView.BackRequested += GoBack;
            pauseView.MainMenuRequested += OpenMainMenu;
        }

        private void OnDisable()
        {
            pauseView.BackRequested -= GoBack;
            pauseView.MainMenuRequested -= OpenMainMenu;
        }

        private void GoBack() => _screens.Back();

        private void OpenMainMenu()
        {
            if (!_screens.IsOpen)
                return;
            _screens.CloseForGood();
            SceneManager.LoadSceneAsync(SceneNames.Boot);
        }
    }
}
