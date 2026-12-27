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

        public void Open(UIScreen screen)
        {
            _game.Pause();
            _stack.Push(screen);
        }

        public void Back()
        {
            if (!IsOpen)
                return;
            _stack.Back();
            if (!IsOpen)
                _game.Resume();
        }

        public void CloseForGood()
        {
            enabled = false;
            _stack.Clear();
        }

        private void HandleBack(InputAction.CallbackContext _)
        {
            if (IsOpen)
                Back();
            else
                Open(pauseScreen);
        }
    }
}
