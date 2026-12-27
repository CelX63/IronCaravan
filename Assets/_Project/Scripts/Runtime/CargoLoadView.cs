using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class CargoLoadView : MonoBehaviour
    {
        private const float PixelSize = 3f;

        [SerializeField] private RectTransform bar;
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text amount;
        [SerializeField] private string noWagonText = "NO CARGO WAGON";

        public void ShowNoWagon()
        {
            SetFill(0f);
            amount.text = noWagonText;
        }

        public void Show(float load, float capacity)
        {
            SetFill(load / capacity);
            amount.SetText("{0} OF {1} T", load, capacity);
        }

        private void SetFill(float share)
        {
            float width = Mathf.Floor(bar.rect.width * share / PixelSize) * PixelSize;
            fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }
    }
}
