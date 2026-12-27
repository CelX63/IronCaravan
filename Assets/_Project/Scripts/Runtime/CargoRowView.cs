using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public sealed class CargoRowView : MonoBehaviour
    {
        [SerializeField] private Image highlight;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text price;
        [SerializeField] private TMP_Text weight;
        [SerializeField] private TMP_Text rarity;
        [SerializeField] private TMP_Text loadedMark;

        public void Show(CargoItem item, bool isLoaded)
        {
            gameObject.SetActive(true);
            highlight.enabled = isLoaded;
            loadedMark.enabled = isLoaded;
            itemName.text = item.Name;
            price.SetText("{0}", item.Price);
            weight.SetText("{0} T", item.Weight);
            rarity.text = item.Rarity.ToString().ToUpperInvariant();
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
