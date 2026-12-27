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
        [SerializeField, Min(0f)] private float spacing = 2.35f;

        private readonly TrainChain _chain = new();
        private readonly DoublyLinkedList<Transform> _views = new();
        private LocomotiveController _locomotive;
        private SplineContainer _track;
        private float _trackLength;

        public int WagonCount => _chain.Count - 1;
        public bool HasRoom => (_chain.Count + 1) * spacing <= _trackLength;

        private void Awake()
        {
            _locomotive = GetComponent<LocomotiveController>();
            _track = GetComponent<SplineAnimate>().Container;
            Attach(transform);
        }

        private void Start() => _trackLength = _track.CalculateLength();

        private void LateUpdate()
        {
            FollowLocomotive();
            PlaceWagons();
        }

        public void Attach(Transform wagon)
        {
            _chain.Attach(default);
            _views.AddLast(wagon);
        }

        public void InsertInMiddle(Transform wagon)
        {
            DLNode<WagonState> state = _chain.Head;
            DLNode<Transform> view = _views.Head;
            for (int step = WagonCount / 2; step > 0; step--)
            {
                state = state.Next;
                view = view.Next;
            }
            _chain.InsertAfter(state, default);
            _views.InsertAfter(view, wagon);
        }

        private void FollowLocomotive()
        {
            _chain.Head.Value.Distance = _locomotive.Distance;
            _chain.Follow(spacing);
        }

        private void PlaceWagons()
        {
            DLNode<WagonState> state = _chain.Head.Next;
            for (DLNode<Transform> view = _views.Head.Next; view != null; view = view.Next)
            {
                PlaceOnTrack(view.Value, state.Value.Distance);
                state = state.Next;
            }
        }

        private void PlaceOnTrack(Transform wagon, float distance)
        {
            float progress = Mathf.Repeat(distance, _trackLength) / _trackLength;
            _track.Evaluate(progress, out float3 position, out float3 forward, out float3 up);
            wagon.SetPositionAndRotation(position, Quaternion.LookRotation(forward, up));
        }
    }
}
