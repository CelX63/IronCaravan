using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class WagonRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text wagonName;
        [SerializeField] private TMP_Text weight;

        public void Show(WagonKind kind, float wagonWeight)
        {
            gameObject.SetActive(true);
            wagonName.text = kind.ToString().ToUpperInvariant();
            weight.SetText("{0} T", wagonWeight);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
