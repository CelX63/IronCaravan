using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class MainMenuPresenter : MonoBehaviour
    {
        [Header("Main menu")]
        [SerializeField] private UIScreen mainMenuScreen;
        [SerializeField] private MainMenuView mainMenu;

        [Header("Quit confirmation")]
        [SerializeField] private UIScreen quitConfirmScreen;
        [SerializeField] private QuitConfirmView quitConfirm;

        [Header("Game")]
        [SerializeField] private SceneFlow flow;
        [SerializeField] private InputActionReference backAction;

        private readonly UIScreenStack _screens = new();
        private bool _isLeaving;

        private void OnEnable()
        {
            mainMenu.StartRequested += StartGame;
            mainMenu.QuitRequested += AskToQuit;
            quitConfirm.BackRequested += GoBack;
            quitConfirm.QuitConfirmed += Quit;
            backAction.action.performed += HandleBack;
            backAction.action.Enable();
        }

        private void Start() => _screens.Push(mainMenuScreen);

        private void OnDisable()
        {
            mainMenu.StartRequested -= StartGame;
            mainMenu.QuitRequested -= AskToQuit;
            quitConfirm.BackRequested -= GoBack;
            quitConfirm.QuitConfirmed -= Quit;
            backAction.action.performed -= HandleBack;
            backAction.action.Disable();
        }

        private void StartGame()
        {
            if (_isLeaving)
                return;
            _isLeaving = true;
            _screens.Clear();
            flow.StartExpedition();
        }

        private void AskToQuit()
        {
            if (!_isLeaving)
                _screens.Push(quitConfirmScreen);
        }

        private void HandleBack(InputAction.CallbackContext _) => GoBack();

        private void GoBack()
        {
            if (_screens.HasPrevious)
                _screens.Back();
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
