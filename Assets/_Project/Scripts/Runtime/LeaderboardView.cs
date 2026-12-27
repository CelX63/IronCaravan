using System;
using Game.Simulation;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Runtime
{
    public sealed class LeaderboardView : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private TraderRowView[] rows;
        [SerializeField] private RowScrollbar scrollbar;
        [SerializeField] private MenuButton backButton;
        [SerializeField] private MoveRelay backMoves;

        private TraderScore[] _ranking;
        private string _playerName;

        public event Action BackRequested;

        private void OnEnable()
        {
            backButton.onClick.AddListener(RequestBack);
            backMoves.Moved += ScrollWithKeys;
            scrollbar.Scrolled += ShowRows;
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveListener(RequestBack);
            backMoves.Moved -= ScrollWithKeys;
            scrollbar.Scrolled -= ShowRows;
        }

        public void Show(TraderScore[] ranking, string playerName)
        {
            _ranking = ranking;
            _playerName = playerName;
            scrollbar.SetRows(rows.Length, ranking.Length);
            scrollbar.ScrollTo(FindPlayer() - rows.Length / 2);
            ShowRows();
        }

        public void OnScroll(PointerEventData eventData) =>
            scrollbar.ScrollBy(-Math.Sign(eventData.scrollDelta.y));

        private void ScrollWithKeys(MoveDirection direction)
        {
            if (direction == MoveDirection.Up)
                scrollbar.ScrollBy(-1);
            else if (direction == MoveDirection.Down)
                scrollbar.ScrollBy(1);
        }

        private void ShowRows()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                TraderScore score = _ranking[scrollbar.FirstRow + i];
                rows[i].Show(scrollbar.FirstRow + i + 1, score, score.Trader == _playerName);
            }
        }

        private int FindPlayer()
        {
            int row = 0;
            while (_ranking[row].Trader != _playerName)
                row++;
            return row;
        }

        private void RequestBack() => BackRequested?.Invoke();
    }
}
