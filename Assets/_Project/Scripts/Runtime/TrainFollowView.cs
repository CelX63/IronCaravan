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

        [SerializeField, Min(0.1f)] private float spacing = 2.35f;
        [SerializeField, Min(0f)] private float detachedFriction = 3f;

        private TrainWagon[] _wagons = new TrainWagon[InitialCapacity];
        private int _registeredCount;
        private LocomotiveController _locomotive;
        private SplineContainer _track;
        private float _trackLength;

        public event Action Rebuilt;

        public Caravan Caravan { get; private set; }
        public int WagonCount => Caravan.Train.Count - 1;
        public DLNode<WagonState> FirstWagon => Caravan.Train.Head.Next;
        public bool IsWhole => !Caravan.IsBroken && !_locomotive.IsHeld;
        public bool HasRoom => IsWhole && Caravan.HasRoom;

        private void Awake()
        {
            _locomotive = GetComponent<LocomotiveController>();
            _track = GetComponent<SplineAnimate>().Container;
        }

        private void Start()
        {
            _trackLength = _track.CalculateLength();
            Caravan = new Caravan(_trackLength, spacing, detachedFriction);
            Caravan.Train.Attach(Register(transform, null));
        }

        private void LateUpdate()
        {
            if (!_locomotive.IsHeld)
                FollowLocomotive();
            PlaceWagons(Caravan.Train);
            PlaceWagons(Caravan.Detached);
        }

        public void Attach(Transform wagon, WagonDefinition definition)
        {
            Caravan.Train.Attach(Register(wagon, definition));
            Rebuilt?.Invoke();
        }

        public void InsertInMiddle(Transform wagon, WagonDefinition definition)
        {
            DLNode<WagonState> ahead = Caravan.Train.Head;
            for (int step = WagonCount / 2; step > 0; step--)
                ahead = ahead.Next;
            Caravan.Train.InsertAfter(ahead, Register(wagon, definition));
            Rebuilt?.Invoke();
        }

        public void CutInMiddle()
        {
            if (IsWhole)
                Caravan.TryCut(WagonCount / 2);
        }

        public void AutoArrange()
        {
            Caravan.Train.AutoArrange();
            Rebuilt?.Invoke();
        }

        public void Load(DLNode<WagonState> wagon, float weight)
        {
            wagon.Value.Load = weight;
            Rebuilt?.Invoke();
        }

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
            Caravan.Advance(_locomotive.Distance, _locomotive.Speed, Time.deltaTime);
            if (Caravan.IsBlocked)
                _locomotive.Restore(Caravan.Train.Head.Value.Distance, Caravan.Speed);
        }

        private void PlaceWagons(TrainChain chain)
        {
            for (DLNode<WagonState> node = chain.Head; node != null; node = node.Next)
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
