using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Trader Roster")]
    public sealed class TraderRoster : ScriptableObject
    {
        [Header("Player")]
        [SerializeField] private string playerName;
        [SerializeField, Min(0)] private int playerProfit;

        [Header("Other traders")]
        [SerializeField] private string[] firstNames;
        [SerializeField, Min(1)] private int traderCount = 10000;
        [SerializeField, Min(1)] private int highestProfit = 10000;
        [SerializeField] private int seed = 1887;

        public string PlayerName => playerName;

        public TraderScore[] CreateScores()
        {
            var random = new System.Random(seed);
            var scores = new TraderScore[traderCount];
            scores[0] = new TraderScore(playerName, playerProfit);
            for (int i = 1; i < traderCount; i++)
                scores[i] = new TraderScore($"{firstNames[i % firstNames.Length]} {i:0000}", random.Next(highestProfit));
            return scores;
        }
    }
}
