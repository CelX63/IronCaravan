using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Runtime
{
    public sealed class MoveRelay : MonoBehaviour, IMoveHandler
    {
        public event Action<MoveDirection> Moved;

        public void OnMove(AxisEventData eventData) => Moved?.Invoke(eventData.moveDir);
    }
}
