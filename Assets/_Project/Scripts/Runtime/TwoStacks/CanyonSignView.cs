using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class CanyonSignView : MonoBehaviour
    {
        [SerializeField] private TrackEditorView editor;
        [SerializeField] private TMP_Text messageText;
        [SerializeField, Min(0.1f)] private float secondsPerMessage = 3f;
        [SerializeField, TextArea] private string[] buildingMessages;
        [SerializeField, TextArea] private string[] openMessages;

        private float _shownSeconds;
        private int _index;

        private void OnEnable()
        {
            editor.MapChanged += Refresh;
            Refresh();
        }

        private void Update()
        {
            _shownSeconds += Time.deltaTime;
            if (_shownSeconds < secondsPerMessage)
                return;
            _shownSeconds = 0f;
            _index++;
            Refresh();
        }

        private void OnDisable() => editor.MapChanged -= Refresh;

        private void Refresh()
        {
            string[] messages = editor.IsRouteOpen ? openMessages : buildingMessages;
            _index %= messages.Length;
            messageText.SetText(messages[_index], editor.TrackLeft);
        }
    }
}
