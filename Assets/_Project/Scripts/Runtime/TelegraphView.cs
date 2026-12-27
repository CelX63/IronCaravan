using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class TelegraphView : MonoBehaviour
    {
        [SerializeField] private TelegraphFeed feed;
        [SerializeField] private TMP_Text messageText;

        private void OnEnable() => feed.MessageArrived += ShowMessage;

        private void OnDisable() => feed.MessageArrived -= ShowMessage;

        private void ShowMessage(string message) => messageText.text = message;
    }
}
