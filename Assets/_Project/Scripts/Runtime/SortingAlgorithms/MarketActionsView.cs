using System;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class MarketActionsView : MonoBehaviour
    {
        [SerializeField] private MenuButton sellAllButton;
        [SerializeField] private MenuButton autoLoadButton;
        [SerializeField] private MenuButton autoArrangeButton;
        [SerializeField] private MenuButton leaderboardButton;
        [SerializeField] private MenuButton backButton;

        public event Action SellAllRequested;
        public event Action AutoLoadRequested;
        public event Action AutoArrangeRequested;
        public event Action LeaderboardRequested;
        public event Action BackRequested;

        private void OnEnable()
        {
            sellAllButton.onClick.AddListener(RequestSellAll);
            autoLoadButton.onClick.AddListener(RequestAutoLoad);
            autoArrangeButton.onClick.AddListener(RequestAutoArrange);
            leaderboardButton.onClick.AddListener(RequestLeaderboard);
            backButton.onClick.AddListener(RequestBack);
        }

        private void OnDisable()
        {
            sellAllButton.onClick.RemoveListener(RequestSellAll);
            autoLoadButton.onClick.RemoveListener(RequestAutoLoad);
            autoArrangeButton.onClick.RemoveListener(RequestAutoArrange);
            leaderboardButton.onClick.RemoveListener(RequestLeaderboard);
            backButton.onClick.RemoveListener(RequestBack);
        }

        public void SetAvailable(bool canSell, bool canLoad, bool canArrange)
        {
            sellAllButton.interactable = canSell;
            autoLoadButton.interactable = canLoad;
            autoArrangeButton.interactable = canArrange;
            MenuButton next = canLoad ? autoLoadButton : backButton;
            next.SelectIfNothingIs();
        }

        private void RequestSellAll() => SellAllRequested?.Invoke();

        private void RequestAutoLoad() => AutoLoadRequested?.Invoke();

        private void RequestAutoArrange() => AutoArrangeRequested?.Invoke();

        private void RequestLeaderboard() => LeaderboardRequested?.Invoke();

        private void RequestBack() => BackRequested?.Invoke();
    }
}
