using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class MarketSummaryView : MonoBehaviour
    {
        private const float PixelSize = 3f;

        [Header("Texts")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text gold;
        [SerializeField] private TMP_Text amount;
        [SerializeField] private string noWagonText = "NO CARGO WAGON";

        [Header("Load bar")]
        [SerializeField] private RectTransform bar;
        [SerializeField] private RectTransform fill;

        public void ShowCity(string city) => title.text = $"{city} MARKET";

        public void Show(Market market)
        {
            gold.SetText("{0}", market.Gold);
            ShowLoad(market.Train.LoadWeight, market.Train.LoadCapacity);
        }

        private void ShowLoad(float load, float capacity)
        {
            bool hasWagon = capacity > 0f;
            SetFill(hasWagon ? load / capacity : 0f);
            if (hasWagon)
                amount.SetText("{0} OF {1} T", load, capacity);
            else
                amount.text = noWagonText;
        }

        private void SetFill(float share)
        {
            float width = Mathf.Floor(bar.rect.width * share / PixelSize) * PixelSize;
            fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }
    }
}
