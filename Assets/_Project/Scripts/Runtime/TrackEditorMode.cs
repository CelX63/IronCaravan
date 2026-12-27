using System;
using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class TrackEditorMode : MonoBehaviour
    {
        [SerializeField] private InputActionReference backAction;
        [SerializeField] private TrackEditorView editor;
        [SerializeField] private Behaviour[] journeyBehaviours;
        [SerializeField] private Behaviour[] editorBehaviours;

        private Expedition _expedition;

        public event Action Left;

        public bool IsEditing => editor.enabled;

        public void Open(Expedition expedition)
        {
            _expedition = expedition;
            editor.Begin(expedition.Canyon);
            SetEnabled(journeyBehaviours, false);
            SetEnabled(editorBehaviours, true);
            editor.MapChanged += FinishWhenConnected;
            backAction.action.performed += Leave;
            backAction.action.Enable();
        }

        private void OnDisable()
        {
            editor.MapChanged -= FinishWhenConnected;
            backAction.action.performed -= Leave;
        }

        private void FinishWhenConnected()
        {
            if (_expedition.TryOpenCanyon())
                editor.enabled = false;
        }

        private void Leave(InputAction.CallbackContext _)
        {
            enabled = false;
            editor.enabled = false;
            Left?.Invoke();
        }

        private static void SetEnabled(Behaviour[] behaviours, bool isEnabled)
        {
            foreach (Behaviour behaviour in behaviours)
                behaviour.enabled = isEnabled;
        }
    }
}
