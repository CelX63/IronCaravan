using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public sealed class RouteLineView : MonoBehaviour
    {
        private const float ClearFactor = 1f;

        [Header("Line")]
        [SerializeField] private PixelLine outline;
        [SerializeField] private PixelLine line;
        [SerializeField] private Color lineColor = Color.gray;
        [SerializeField] private Color routeColor = Color.yellow;
        [SerializeField] private Color stormColor = Color.red;
        [SerializeField] private Color noTrackColor = Color.white;
        [SerializeField] private int lineThickness = 9;
        [SerializeField] private int routeThickness = 15;

        [Header("Time")]
        [SerializeField] private TMP_Text clearTime;
        [SerializeField] private TMP_Text stormTime;
        [SerializeField] private Image stormIcon;
        [SerializeField] private string closedText = "CLOSED";

        public void Show(float minutes, float stormFactor, bool isOnRoute)
        {
            bool isStormy = stormFactor > ClearFactor;
            DrawLine(isStormy, isOnRoute);
            ShowTime(!isStormy, isStormy);
            clearTime.SetText("{0}", minutes);
            if (float.IsPositiveInfinity(stormFactor))
                stormTime.text = closedText;
            else
                stormTime.SetText("{0}", minutes * stormFactor);
        }

        public void ShowWithoutTrack()
        {
            outline.enabled = false;
            line.Draw(noTrackColor, lineThickness, true);
            ShowTime(false, false);
        }

        private void ShowTime(bool isClear, bool isStormy)
        {
            clearTime.enabled = isClear;
            stormTime.enabled = isStormy;
            stormIcon.enabled = isStormy;
        }

        private void DrawLine(bool isStormy, bool isOnRoute)
        {
            outline.enabled = isOnRoute;
            if (isOnRoute)
            {
                line.Draw(routeColor, routeThickness, false);
                transform.SetAsLastSibling();
            }
            else
            {
                line.Draw(isStormy ? stormColor : lineColor, lineThickness, isStormy);
            }
        }
    }
}
