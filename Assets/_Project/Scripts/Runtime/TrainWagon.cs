using UnityEngine;

namespace Game.Runtime
{
    public readonly struct TrainWagon
    {
        public TrainWagon(Transform view, WagonDefinition definition)
        {
            View = view;
            Definition = definition;
        }

        public Transform View { get; }
        public WagonDefinition Definition { get; }
    }
}
