using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class RouteStopView : MonoBehaviour
    {
        [SerializeField] private TMP_Text stationName;
        [SerializeField] private TMP_Text arrival;

        public string StationName => stationName.text;

        public void Show(string station, float minutes)
        {
            gameObject.SetActive(true);
            stationName.text = station;
            arrival.SetText("{0}", minutes);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
