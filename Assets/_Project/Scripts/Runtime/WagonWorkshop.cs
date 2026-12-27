using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class WagonWorkshop : MonoBehaviour
    {
        [SerializeField] private TrainFollowView train;
        [SerializeField] private WagonDefinition cargoWagon;
        [SerializeField] private WagonDefinition armoredWagon;
        [SerializeField] private InputActionReference attachAction;
        [SerializeField] private InputActionReference insertAction;

        private void OnEnable()
        {
            attachAction.action.performed += AttachCargoWagon;
            insertAction.action.performed += InsertArmoredWagon;
            attachAction.action.Enable();
            insertAction.action.Enable();
        }

        private void OnDisable()
        {
            attachAction.action.performed -= AttachCargoWagon;
            insertAction.action.performed -= InsertArmoredWagon;
            attachAction.action.Disable();
            insertAction.action.Disable();
        }

        private void AttachCargoWagon(InputAction.CallbackContext _)
        {
            if (train.HasRoom)
                train.Attach(Build(cargoWagon), cargoWagon);
        }

        private void InsertArmoredWagon(InputAction.CallbackContext _)
        {
            if (train.HasRoom)
                train.InsertInMiddle(Build(armoredWagon), armoredWagon);
        }

        private static Transform Build(WagonDefinition wagon) => Instantiate(wagon.Prefab).transform;
    }
}
