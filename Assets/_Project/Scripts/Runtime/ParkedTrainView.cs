using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class ParkedTrainView : MonoBehaviour
    {
        [SerializeField] private BalanceDefinition balance;
        [SerializeField] private Transform wagonDoor;
        [SerializeField, Min(0.1f)] private float spacing = 2.35f;

        private Transform _transform;

        private void Awake() => _transform = transform;

        public void Show(Expedition expedition)
        {
            for (int i = 0; i < expedition.Train.WagonCount; i++)
                Instantiate(balance.WagonOf(expedition.Train.WagonAt(i).Kind).Prefab, PlaceOf(i), _transform.rotation, _transform);
            OpenDoor(expedition);
        }

        public void OpenDoor(Expedition expedition)
        {
            if (!expedition.Train.TryFindFreeSeat(out int wagon))
                return;
            Vector3 place = PlaceOf(wagon);
            wagonDoor.position = new Vector3(place.x, wagonDoor.position.y, place.z);
        }

        private Vector3 PlaceOf(int wagon) => _transform.position - _transform.forward * (wagon * spacing);
    }
}
