using System;
using LongNardi.Core;

namespace LongNardi.ELO
{
    /// <summary>
    /// Complete match record for ELO tracking (data preservation mandate)
    /// </summary>
    [Serializable]
    public class MatchRecord
    {
        // Required fields - NEVER omit per PRD mandate
        public string MatchId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Player1Id { get; set; }
        public int Player1EloBefore { get; set; }
        public int Player1EloAfter { get; set; }
        public string Player2Id { get; set; }
        public int Player2EloBefore { get; set; }
        public int Player2EloAfter { get; set; }
        public string WinnerId { get; set; }
        public WinType WinType { get; set; }
        public int MoveCount { get; set; }
        public int DurationSeconds { get; set; }

        // Extended data
        public string MoveLogJson { get; set; }  // Complete move history
    }

    /// <summary>
    /// ELO rating calculator for Long Nardi
    /// Uses standard ELO formula with Mars multiplier
    /// </summary>
    public class ELOCalculator
    {
        /// <summary>
        /// Calculate new ratings after a match
        /// </summary>
        /// <param name="winnerElo">Winner's current ELO</param>
        /// <param name="loserElo">Loser's current ELO</param>
        /// <param name="winType">Type of victory (Normal, Mars, Oin)</param>
        /// <returns>Tuple of (new winner ELO, new loser ELO)</returns>
        public (int winnerNew, int loserNew) CalculateNewRatings(
            int winnerElo, int loserElo, WinType winType)
        {
            // Calculate expected scores
            double expectedWinner = GetExpectedScore(winnerElo, loserElo);
            double expectedLoser = 1 - expectedWinner;

            // Get K-factor with Mars multiplier
            double kFactor = GameConstants.K_FACTOR;
            if (winType == WinType.Mars || winType == WinType.Oin)
            {
                kFactor *= GameConstants.MARS_MULTIPLIER;
            }

            // Calculate rating changes
            int winnerChange = (int)Math.Round(kFactor * (1 - expectedWinner));
            int loserChange = (int)Math.Round(kFactor * (0 - expectedLoser));

            // Apply changes
            int newWinnerElo = winnerElo + winnerChange;
            int newLoserElo = loserElo + loserChange;

            // Ensure ELO doesn't go below 0
            newLoserElo = Math.Max(0, newLoserElo);

            return (newWinnerElo, newLoserElo);
        }

        /// <summary>
        /// Calculate expected score using ELO formula
        /// E = 1 / (1 + 10^((OpponentRating - YourRating) / 400))
        /// </summary>
        public double GetExpectedScore(int playerElo, int opponentElo)
        {
            return 1.0 / (1.0 + Math.Pow(10, (opponentElo - playerElo) / 400.0));
        }

        /// <summary>
        /// Create a complete match record for storage
        /// </summary>
        public MatchRecord CreateMatchRecord(GameState gameState, GameResult result)
        {
            var winner = result.Winner == PlayerColor.White 
                ? gameState.WhitePlayer 
                : gameState.BlackPlayer;
            var loser = result.Winner == PlayerColor.White 
                ? gameState.BlackPlayer 
                : gameState.WhitePlayer;

            var (winnerNew, loserNew) = CalculateNewRatings(
                winner.EloAtStart, loser.EloAtStart, result.WinType);

            var duration = result.CompletedAt - gameState.CreatedAt;

            return new MatchRecord
            {
                MatchId = gameState.MatchId,
                Timestamp = result.CompletedAt,
                Player1Id = gameState.WhitePlayer.UserId,
                Player1EloBefore = gameState.WhitePlayer.EloAtStart,
                Player1EloAfter = result.Winner == PlayerColor.White ? winnerNew : loserNew,
                Player2Id = gameState.BlackPlayer.UserId,
                Player2EloBefore = gameState.BlackPlayer.EloAtStart,
                Player2EloAfter = result.Winner == PlayerColor.Black ? winnerNew : loserNew,
                WinnerId = winner.UserId,
                WinType = result.WinType,
                MoveCount = gameState.MoveHistory.Count,
                DurationSeconds = (int)duration.TotalSeconds
            };
        }

        /// <summary>
        /// Get rank title based on ELO
        /// </summary>
        public static string GetRankTitle(int elo)
        {
            return elo switch
            {
                < 1000 => "Novice",
                < 1200 => "Amateur",
                < 1400 => "Club",
                < 1600 => "Expert",
                < 1800 => "Master",
                _ => "Grandmaster"
            };
        }

        /// <summary>
        /// Get rank icon identifier based on ELO
        /// </summary>
        public static string GetRankIcon(int elo)
        {
            return elo switch
            {
                < 1000 => "rank_bronze",
                < 1200 => "rank_silver",
                < 1400 => "rank_gold",
                < 1600 => "rank_platinum",
                < 1800 => "rank_diamond",
                _ => "rank_flame"
            };
        }
    }

    /// <summary>
    /// Matchmaking based on ELO rating
    /// </summary>
    public class Matchmaker
    {
        private const int INITIAL_TOLERANCE = 100;
        private const int TOLERANCE_INCREMENT = 50;
        private const int MAX_TOLERANCE = 500;

        /// <summary>
        /// Check if two players are suitable matches
        /// </summary>
        public bool IsGoodMatch(int player1Elo, int player2Elo, int searchTimeSeconds)
        {
            int tolerance = GetCurrentTolerance(searchTimeSeconds);
            return Math.Abs(player1Elo - player2Elo) <= tolerance;
        }

        /// <summary>
        /// Get current ELO tolerance based on search time
        /// Expands over time to find matches faster
        /// </summary>
        public int GetCurrentTolerance(int searchTimeSeconds)
        {
            int expansions = searchTimeSeconds / 10;  // Expand every 10 seconds
            int tolerance = INITIAL_TOLERANCE + (expansions * TOLERANCE_INCREMENT);
            return Math.Min(tolerance, MAX_TOLERANCE);
        }
    }
}
