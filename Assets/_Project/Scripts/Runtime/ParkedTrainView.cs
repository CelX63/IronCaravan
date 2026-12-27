using System.Collections.Generic;
using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class ParkedTrainView : MonoBehaviour
    {
        [SerializeField] private BalanceDefinition balance;
        [SerializeField] private Transform wagonDoor;
        [SerializeField, Min(0.1f)] private float spacing = 2.35f;

        private readonly List<Transform> _views = new();
        private readonly List<WagonKind> _kinds = new();
        private Transform _transform;

        private void Awake() => _transform = transform;

        public void Show(Expedition expedition)
        {
            for (int i = 0; i < expedition.Train.WagonCount; i++)
            {
                BringTo(i, expedition.Train.WagonAt(i).Kind);
                _views[i].position = PlaceOf(i);
            }
            OpenDoor(expedition);
        }

        public void OpenDoor(Expedition expedition)
        {
            if (!expedition.Train.TryFindFreeSeat(out int wagon))
                return;
            Vector3 place = PlaceOf(wagon);
            wagonDoor.position = new Vector3(place.x, wagonDoor.position.y, place.z);
        }

        private void BringTo(int place, WagonKind kind)
        {
            int current = _kinds.IndexOf(kind, place);
            if (current < 0)
            {
                current = _views.Count;
                _views.Add(Instantiate(balance.WagonOf(kind).Prefab, _transform.position, _transform.rotation, _transform).transform);
                _kinds.Add(kind);
            }
            (_views[place], _views[current]) = (_views[current], _views[place]);
            (_kinds[place], _kinds[current]) = (_kinds[current], _kinds[place]);
        }

        private Vector3 PlaceOf(int wagon) => _transform.position - _transform.forward * (wagon * spacing);
    }
}
