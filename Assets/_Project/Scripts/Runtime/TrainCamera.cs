using UnityEngine;

namespace Game.Runtime
{
    [DefaultExecutionOrder(3)]
    [RequireComponent(typeof(Camera))]
    public sealed class TrainCamera : MonoBehaviour
    {
        [SerializeField] private Transform train;
        [SerializeField] private Vector3 offset;
        [SerializeField, Min(1)] private int pixelRows = 360;

        private Transform _transform;
        private float _pixelSize;

        private void Awake()
        {
            _transform = transform;
            _pixelSize = GetComponent<Camera>().orthographicSize * 2f / pixelRows;
        }

        private void LateUpdate()
        {
            Quaternion rotation = _transform.rotation;
            Vector3 place = Quaternion.Inverse(rotation) * (train.position + offset);
            place.x = Mathf.Round(place.x / _pixelSize) * _pixelSize;
            place.y = Mathf.Round(place.y / _pixelSize) * _pixelSize;
            _transform.position = rotation * place;
        }
    }
}
