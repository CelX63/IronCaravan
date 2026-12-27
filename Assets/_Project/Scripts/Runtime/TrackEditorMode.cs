using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class TrackEditorMode : MonoBehaviour
    {
        [SerializeField] private InputActionReference toggleAction;
        [SerializeField] private Behaviour[] journeyBehaviours;
        [SerializeField] private Behaviour[] editorBehaviours;

        public bool IsEditing { get; private set; }

        private void OnEnable()
        {
            toggleAction.action.performed += Toggle;
            toggleAction.action.Enable();
        }

        private void Start()
        {
            if (WorldEntry.TakeTrackEditorRequest())
                SwitchMode();
        }

        private void OnDisable()
        {
            toggleAction.action.performed -= Toggle;
            toggleAction.action.Disable();
        }

        private void Toggle(InputAction.CallbackContext _) => SwitchMode();

        private void SwitchMode()
        {
            IsEditing = !IsEditing;
            SetEnabled(journeyBehaviours, !IsEditing);
            SetEnabled(editorBehaviours, IsEditing);
        }

        private static void SetEnabled(Behaviour[] behaviours, bool isEnabled)
        {
            foreach (Behaviour behaviour in behaviours)
                behaviour.enabled = isEnabled;
        }
    }
}
