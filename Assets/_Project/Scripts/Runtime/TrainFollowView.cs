using System;
using Game.Collections;
using Game.Simulation;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Game.Runtime
{
    [RequireComponent(typeof(LocomotiveController), typeof(SplineAnimate))]
    public sealed class TrainFollowView : MonoBehaviour
    {
        private const int InitialCapacity = 16;

        [SerializeField, Min(0f)] private float spacing = 2.35f;

        private readonly TrainChain _chain = new();
        private TrainWagon[] _wagons = new TrainWagon[InitialCapacity];
        private int _registeredCount;
        private LocomotiveController _locomotive;
        private SplineContainer _track;
        private float _trackLength;

        public int WagonCount => _chain.Count - 1;
        public DLNode<WagonState> FirstWagon => _chain.Head.Next;
        public bool HasRoom => (_chain.Count + 1) * spacing <= _trackLength;

        private void Awake()
        {
            _locomotive = GetComponent<LocomotiveController>();
            _track = GetComponent<SplineAnimate>().Container;
            _chain.Attach(Register(transform, null));
        }

        private void Start() => _trackLength = _track.CalculateLength();

        private void LateUpdate()
        {
            FollowLocomotive();
            PlaceWagons();
        }

        public void Attach(Transform wagon, WagonDefinition definition) =>
            _chain.Attach(Register(wagon, definition));

        public void InsertInMiddle(Transform wagon, WagonDefinition definition)
        {
            DLNode<WagonState> ahead = _chain.Head;
            for (int step = WagonCount / 2; step > 0; step--)
                ahead = ahead.Next;
            _chain.InsertAfter(ahead, Register(wagon, definition));
        }

        public void AutoArrange() => _chain.AutoArrange();

        public WagonDefinition DefinitionOf(WagonState wagon) => _wagons[wagon.Id].Definition;

        public DLNode<WagonState> FindCargoWagon()
        {
            DLNode<WagonState> nearest = null;
            for (DLNode<WagonState> node = FirstWagon; node != null; node = node.Next)
            {
                if (DefinitionOf(node.Value).Kind != WagonKind.Cargo)
                    continue;
                if (node.Value.Load > 0f)
                    return node;
                nearest ??= node;
            }
            return nearest;
        }

        private WagonState Register(Transform wagon, WagonDefinition definition)
        {
            if (_registeredCount == _wagons.Length)
                Array.Resize(ref _wagons, _registeredCount * 2);
            int id = _registeredCount++;
            _wagons[id] = new TrainWagon(wagon, definition);
            return new WagonState { Id = id, Mass = definition == null ? 0f : definition.Mass };
        }

        private void FollowLocomotive()
        {
            _chain.Head.Value.Distance = _locomotive.Distance;
            _chain.Follow(spacing);
        }

        private void PlaceWagons()
        {
            for (DLNode<WagonState> node = FirstWagon; node != null; node = node.Next)
                PlaceOnTrack(_wagons[node.Value.Id].View, node.Value.Distance);
        }

        private void PlaceOnTrack(Transform wagon, float distance)
        {
            float progress = Mathf.Repeat(distance, _trackLength) / _trackLength;
            _track.Evaluate(progress, out float3 position, out float3 forward, out float3 up);
            wagon.SetPositionAndRotation(position, Quaternion.LookRotation(forward, up));
        }
    }
}
