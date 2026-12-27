using System;
using UnityEngine;

namespace Game.Runtime
{
    [Serializable]
    public struct RouteLineDefinition
    {
        [SerializeField, Min(0)] private int from;
        [SerializeField, Min(0)] private int to;
        [SerializeField, Min(1f)] private float minutes;

        public int From => from;
        public int To => to;
        public float Minutes => minutes;
    }
}
