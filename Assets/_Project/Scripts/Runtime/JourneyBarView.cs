using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public sealed class JourneyBarView : MonoBehaviour
    {
        private const float PixelSize = 3f;
        private const float ClearFactor = 1f;

        [Header("Texts")]
        [SerializeField] private TMP_Text startName;
        [SerializeField] private TMP_Text destinationName;
        [SerializeField] private TMP_Text nextStop;
        [SerializeField] private TMP_Text gold;
        [SerializeField] private TMP_Text trainLoad;
        [SerializeField] private TMP_Text storm;

        [Header("Bar")]
        [SerializeField] private RectTransform bar;
        [SerializeField] private RectTransform travelled;
        [SerializeField] private RectTransform trainMark;
        [SerializeField] private Image[] stormParts;
        [SerializeField] private RectTransform[] stopMarks;

        private RouteMapDefinition _map;
        private Weather _weather;
        private Journey _journey;
        private string _nextStopFormat;
        private int _shownLeg = -1;
        private int _shownMinutes = -1;
        private float _shownPlace = -1f;

        public void Begin(RouteMapDefinition map, Expedition expedition)
        {
            _map = map;
            _weather = expedition.Weather;
            _journey = expedition.Journey;
            startName.text = map.StationName(_journey.Start.Index);
            destinationName.text = map.StationName(_journey.Destination.Index);
            gold.SetText("GOLD {0}", expedition.Gold);
            PlaceLegs();
        }

        public void Show()
        {
            ShowProgress();
            ShowNextStop();
            ShowStorms();
        }

        public void ShowTrain(int travellers, int wagons)
        {
            string passengerWord = travellers == 1 ? "PASSENGER" : "PASSENGERS";
            string wagonWord = wagons == 1 ? "WAGON" : "WAGONS";
            trainLoad.text = $"{travellers} {passengerWord} - {wagons} {wagonWord}";
        }

        private void PlaceLegs()
        {
            for (int i = 0; i < stormParts.Length; i++)
            {
                bool isUsed = i < _journey.LegCount;
                stormParts[i].gameObject.SetActive(isUsed);
                stopMarks[i].gameObject.SetActive(isUsed && i > 0);
                if (!isUsed)
                    continue;
                float start = PlaceOf(_journey.MinuteAt(i));
                RectTransform part = stormParts[i].rectTransform;
                part.anchoredPosition = new Vector2(start, part.anchoredPosition.y);
                part.sizeDelta = new Vector2(PlaceOf(_journey.MinuteAt(i + 1)) - start, part.sizeDelta.y);
                stopMarks[i].anchoredPosition = new Vector2(start, stopMarks[i].anchoredPosition.y);
            }
        }

        private void ShowProgress()
        {
            float place = PlaceOf(_journey.Elapsed);
            if (Mathf.Approximately(place, _shownPlace))
                return;
            _shownPlace = place;
            travelled.sizeDelta = new Vector2(place, travelled.sizeDelta.y);
            trainMark.anchoredPosition = new Vector2(place, trainMark.anchoredPosition.y);
        }

        private void ShowNextStop()
        {
            int minutes = Mathf.CeilToInt(_journey.MinutesToNextStop);
            if (_journey.Leg == _shownLeg && minutes == _shownMinutes)
                return;
            if (_journey.Leg != _shownLeg)
                _nextStopFormat = $"NEXT {_map.StationName(_journey.NextStop.Index)} - {{0}} MIN";
            _shownLeg = _journey.Leg;
            _shownMinutes = minutes;
            nextStop.SetText(_nextStopFormat, minutes);
        }

        private void ShowStorms()
        {
            bool isAhead = false;
            for (int i = 0; i < _journey.LegCount; i++)
            {
                bool isStormy = _weather.FactorOn(_journey.LineAt(i)) > ClearFactor;
                stormParts[i].enabled = isStormy;
                isAhead |= isStormy && i >= _journey.Leg;
            }
            storm.enabled = isAhead;
        }

        private float PlaceOf(float minute) =>
            Mathf.Round(minute / _journey.Duration * bar.rect.width / PixelSize) * PixelSize;
    }
}
