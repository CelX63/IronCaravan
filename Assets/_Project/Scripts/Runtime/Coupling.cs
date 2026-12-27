using UnityEngine;

namespace Game.Runtime
{
    public readonly struct Coupling
    {
        public Coupling(Transform ahead, Transform behind, float distance)
        {
            Ahead = ahead;
            Behind = behind;
            Distance = distance;
        }

        public Transform Ahead { get; }
        public Transform Behind { get; }
        public float Distance { get; }
        public Vector3 Position => (Ahead.position + Behind.position) / 2f;
    }
}
