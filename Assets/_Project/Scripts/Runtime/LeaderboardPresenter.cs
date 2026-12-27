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

        private Expedition _expedition;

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

        public void Begin(Expedition expedition) => _expedition = expedition;

        private void OpenLeaderboard()
        {
            leaderboard.Show(CreateRanking(), roster.PlayerName);
            screens.Open(leaderboardScreen);
        }

        private TraderScore[] CreateRanking()
        {
            TraderScore[] scores = roster.CreateScores(_expedition.Profit);
            MarketBoard.RankTraders(scores, scores.Length);
            return scores;
        }
    }
}
