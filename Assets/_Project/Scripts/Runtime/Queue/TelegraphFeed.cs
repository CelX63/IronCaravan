using System;
using Game.Collections;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class TelegraphFeed : MonoBehaviour
    {
        private const int InitialCapacity = 8;

        [SerializeField] private StationDefinition station;

        private readonly RingQueue<string> _pending = new(InitialCapacity);
        private float _untilNextMessage;

        public event Action<string> MessageArrived;

        private void Start()
        {
            foreach (string telegram in station.Telegrams)
                Send(telegram);
        }

        private void Update()
        {
            _untilNextMessage -= Time.deltaTime;
            if (_untilNextMessage > 0f || _pending.Count == 0)
                return;
            _untilNextMessage = station.TelegramInterval;
            MessageArrived?.Invoke(_pending.Dequeue());
        }

        public void Send(string message) => _pending.Enqueue(message);
    }
}
