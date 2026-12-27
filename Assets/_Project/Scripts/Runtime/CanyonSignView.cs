using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class CanyonSignView : MonoBehaviour
    {
        [SerializeField] private TrackEditorView editor;
        [SerializeField] private TMP_Text messageText;
        [SerializeField, TextArea] private string trackLeftFormat = "TRACK LEFT: {0}\nLINE BROKEN. STOP.";
        [SerializeField, TextArea] private string routeOpenMessage = "LINE CONNECTED.\nWELL DONE. STOP.";

        private void OnEnable() => editor.MapChanged += Refresh;

        private void Start() => Refresh();

        private void OnDisable() => editor.MapChanged -= Refresh;

        private void Refresh()
        {
            if (editor.IsRouteOpen)
                messageText.SetText(routeOpenMessage);
            else
                messageText.SetText(trackLeftFormat, editor.TrackLeft);
        }
    }
}
