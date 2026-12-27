using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class LeaderboardPresenter : MonoBehaviour
    {
        [SerializeField] private UIScreen leaderboardScreen;
        [SerializeField] private LeaderboardView leaderboard;
        [SerializeField] private MarketActionsView marketActions;
        [SerializeField] private GameScreens screens;
        [SerializeField] private TraderRoster roster;

        private TraderScore[] _ranking;

        private void OnEnable()
        {
            marketActions.LeaderboardRequested += OpenLeaderboard;
            leaderboard.BackRequested += screens.Back;
        }

        private void OnDisable()
        {
            marketActions.LeaderboardRequested -= OpenLeaderboard;
            leaderboard.BackRequested -= screens.Back;
        }

        private void OpenLeaderboard()
        {
            _ranking ??= CreateRanking();
            leaderboard.Show(_ranking, roster.PlayerName);
            screens.Open(leaderboardScreen);
        }

        private TraderScore[] CreateRanking()
        {
            TraderScore[] scores = roster.CreateScores();
            MarketBoard.RankTraders(scores, scores.Length);
            return scores;
        }
    }
}
