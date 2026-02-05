using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// Detects win conditions in Long Nardi
    /// Design Decision: Simplified scoring - Normal (1x), Mars (3x), Oin removed
    /// </summary>
    public class WinDetector
    {
        /// <summary>
        /// Check if the game has ended and determine win type
        /// </summary>
        public GameResult CheckWin(GameState gameState)
        {
            // Check if either player has borne off all 15 checkers
            if (gameState.Board.BearOff[PlayerColor.White] == GameConstants.CHECKERS_PER_PLAYER)
            {
                return DetermineWinType(gameState, PlayerColor.White);
            }

            if (gameState.Board.BearOff[PlayerColor.Black] == GameConstants.CHECKERS_PER_PLAYER)
            {
                return DetermineWinType(gameState, PlayerColor.Black);
            }

            return null;  // Game still in progress
        }

        /// <summary>
        /// Determine the type of win (Normal or Mars)
        /// Design Decision: Simplified scoring - Normal (1x), Mars (3x), Oin removed
        /// </summary>
        private GameResult DetermineWinType(GameState gameState, PlayerColor winner)
        {
            var loser = winner == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
            var board = gameState.Board;

            int loserBorneOff = board.BearOff[loser];

            // Normal win: loser has borne off at least 1 checker (1x points)
            if (loserBorneOff > 0)
            {
                return new GameResult(winner, WinType.Normal);
            }

            // Mars: loser has borne off 0 checkers (3x points - increased from 2x per design decision)
            return new GameResult(winner, WinType.Mars);
        }

        /// <summary>
        /// Get the point value for a win type
        /// Design Decision: Mars = 3 points (increased from 2 for simplified scoring)
        /// </summary>
        public static int GetWinPoints(WinType winType)
        {
            return winType switch
            {
                WinType.Normal => 1,
                WinType.Mars => 3,  // Increased from 2 per design decision
                _ => 0
            };
        }

        /// <summary>
        /// Get description of win type for UI
        /// </summary>
        public static string GetWinDescription(WinType winType)
        {
            return winType switch
            {
                WinType.Normal => "Normal Win (1x points)",
                WinType.Mars => "Mars! (3x points)",
                _ => "Unknown"
            };
        }
    }

    /// <summary>
    /// Result of a completed game
    /// </summary>
    public class GameResult
    {
        public PlayerColor Winner { get; set; }
        public WinType WinType { get; set; }

        public GameResult(PlayerColor winner, WinType winType)
        {
            Winner = winner;
            WinType = winType;
        }

        public int GetPoints()
        {
            return WinDetector.GetWinPoints(WinType);
        }
    }
}