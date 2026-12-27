using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    [RequireComponent(typeof(GamePause))]
    public sealed class GameScreens : MonoBehaviour
    {
        [SerializeField] private UIScreen pauseScreen;
        [SerializeField] private InputActionReference backAction;

        private readonly UIScreenStack _stack = new();
        private GamePause _game;
        private UIScreen _home;

        public bool IsOpen => _stack.Current != null;

        private void Awake() => _game = GetComponent<GamePause>();

        private void OnEnable()
        {
            backAction.action.performed += HandleBack;
            backAction.action.Enable();
        }

        private void OnDisable()
        {
            backAction.action.performed -= HandleBack;
            backAction.action.Disable();
        }

        public void ShowHome(UIScreen screen)
        {
            if (_home != null)
                _home.Close();
            _home = screen;
            _home.Open();
        }

        public void OpenPause()
        {
            if (!IsOpen)
                Open(pauseScreen);
        }

        public void Open(UIScreen screen)
        {
            _game.Pause();
            if (!IsOpen && _home != null)
                _home.Suspend();
            _stack.Push(screen);
        }

        public void Back()
        {
            if (!IsOpen)
                return;
            _stack.Back();
            if (IsOpen)
                return;
            _game.Resume();
            if (_home != null)
                _home.Resume();
        }

        public void CloseForGood()
        {
            enabled = false;
            _stack.Clear();
            if (_home != null)
                _home.Close();
        }

        private void HandleBack(InputAction.CallbackContext _)
        {
            if (IsOpen)
                Back();
            else
                OpenPause();
        }
    }
}
