using UnityEngine;

namespace Game.Runtime
{
    public sealed class BanditAim : MonoBehaviour
    {
        private const int MaxHits = 8;

        [SerializeField] private Transform rifle;
        [SerializeField] private LayerMask trainLayers;
        [SerializeField, Min(0f)] private float couplingHeight = 0.45f;

        private readonly RaycastHit[] _hits = new RaycastHit[MaxHits];

        public bool HasClearShot(Coupling coupling)
        {
            Vector3 origin = rifle.position;
            Vector3 toTarget = TargetOn(coupling) - origin;
            int hitCount = Physics.RaycastNonAlloc(origin, toTarget, _hits, toTarget.magnitude, trainLayers);
            for (int i = 0; i < hitCount; i++)
                if (_hits[i].transform != coupling.Ahead && _hits[i].transform != coupling.Behind)
                    return false;
            return true;
        }

        public void PointAt(Coupling coupling) => rifle.LookAt(TargetOn(coupling));

        public void Lower() => rifle.localRotation = Quaternion.identity;

        private Vector3 TargetOn(Coupling coupling) => coupling.Position + Vector3.up * couplingHeight;
    }
}
