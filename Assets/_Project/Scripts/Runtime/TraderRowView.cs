using Game.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public sealed class TraderRowView : MonoBehaviour
    {
        [SerializeField] private Image highlight;
        [SerializeField] private TMP_Text rank;
        [SerializeField] private TMP_Text trader;
        [SerializeField] private TMP_Text playerMark;
        [SerializeField] private TMP_Text profit;

        public void Show(int place, TraderScore score, bool isPlayer)
        {
            highlight.enabled = isPlayer;
            playerMark.enabled = isPlayer;
            rank.SetText("{0}", place);
            trader.text = score.Trader;
            profit.SetText("{0}", score.Profit);
        }
    }
}
