using UnityEngine;

namespace Game.Runtime
{
    public sealed class RewindHintView : MonoBehaviour
    {
        [SerializeField] private TimeCompassRecorder compass;
        [SerializeField] private GameObject hint;

        private void LateUpdate()
        {
            if (hint.activeSelf != compass.CanRejoinWagons)
                hint.SetActive(compass.CanRejoinWagons);
        }
    }
}
