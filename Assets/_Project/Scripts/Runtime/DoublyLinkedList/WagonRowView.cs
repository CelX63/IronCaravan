using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class WagonRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text wagonName;
        [SerializeField] private TMP_Text weight;

        public void Show(ExpeditionWagon wagon)
        {
            gameObject.SetActive(true);
            wagonName.text = wagon.Kind.ToString().ToUpperInvariant();
            weight.SetText("{0} T", wagon.Weight);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
