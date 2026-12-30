using UnityEngine;

namespace Game.Runtime
{
    public sealed class HorseView : MonoBehaviour
    {
        [SerializeField] private Transform body;
        [SerializeField] private Transform frontLegs;
        [SerializeField] private Transform backLegs;
        [SerializeField, Min(0f)] private float stridesPerMeter = 0.45f;
        [SerializeField, Min(0f)] private float legSwing = 38f;
        [SerializeField, Min(0f)] private float bodyLift = 0.1f;
        [SerializeField, Min(0f)] private float bodyPitch = 6f;

        private float _stride;

        public void Gallop(float distance)
        {
            _stride = Mathf.Repeat(_stride + distance * stridesPerMeter, 1f);
            float phase = _stride * 2f * Mathf.PI;
            frontLegs.localRotation = Quaternion.Euler(Mathf.Sin(phase) * -legSwing, 0f, 0f);
            backLegs.localRotation = Quaternion.Euler(Mathf.Sin(phase + 0.6f) * legSwing, 0f, 0f);
            body.localRotation = Quaternion.Euler(Mathf.Sin(phase) * bodyPitch, 0f, 0f);
            body.localPosition = new Vector3(0f, (1f - Mathf.Cos(phase)) / 2f * bodyLift, 0f);
        }
    }
}
