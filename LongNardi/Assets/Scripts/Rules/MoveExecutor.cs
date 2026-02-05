using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// Executes validated moves on the board
    /// In Long Nardi, there is NO hitting - checkers coexist on points
    /// </summary>
    public static class MoveExecutor
    {
        /// <summary>
        /// Execute a move on the game state
        /// </summary>
        public static void Execute(GameState gameState, Move move)
        {
            ExecuteOnBoard(gameState.Board, move, gameState.CurrentTurn);
            
            // Update head rule tracking
            if (HeadRuleValidator.IsHeadPosition(move.FromPoint, gameState.CurrentTurn))
            {
                gameState.HeadMovedThisTurn = true;
            }

            // Mark die as used
            MarkDieUsed(gameState, move.DieUsed);

            // Add to history
            gameState.MoveHistory.Add(move);

            // Assert bar is empty (Long Nardi invariant)
            System.Diagnostics.Debug.Assert(
                gameState.Board.Bar[PlayerColor.White] == 0 &&
                gameState.Board.Bar[PlayerColor.Black] == 0,
                "Bar must always be empty in Long Nardi");
        }

        /// <summary>
        /// Execute a move directly on a board (for simulation)
        /// </summary>
        public static void ExecuteOnBoard(BoardState board, Move move, PlayerColor player)
        {
            // Remove checker from source
            var source = board.GetPoint(move.FromPoint);
            source.Count--;
            if (source.Count == 0)
            {
                source.Occupant = null;
            }

            // Add checker to destination (or bear off)
            if (move.IsBearOff)
            {
                board.BearOff[player]++;
            }
            else
            {
                var dest = board.GetPoint(move.ToPoint);
                
                // In Long Nardi, checkers coexist - no hitting!
                // Just add our checker (opponent's stay if present)
                if (dest.Occupant == player)
                {
                    dest.Count++;
                }
                else if (dest.IsEmpty)
                {
                    dest.Occupant = player;
                    dest.Count = 1;
                }
                else
                {
                    // Opponent has 1 checker here - we coexist
                    // This creates a mixed point (represented by having both)
                    // For simplicity, we'll track player's checkers only
                    // In reality, you'd need a more complex Point structure
                    dest.Count++;  // Add our checker
                    // Note: Real implementation would track both colors separately
                }
            }
        }

        /// <summary>
        /// Mark a die value as used
        /// </summary>
        private static void MarkDieUsed(GameState gameState, int dieValue)
        {
            if (gameState.DiceRoll[0] == dieValue && !gameState.DiceUsed[0])
            {
                gameState.DiceUsed[0] = true;
            }
            else if (gameState.DiceRoll[1] == dieValue && !gameState.DiceUsed[1])
            {
                gameState.DiceUsed[1] = true;
            }
            // For doubles, would need additional tracking
        }

        /// <summary>
        /// Execute a move on a board state and return the new state (for replay/AI)
        /// </summary>
        public static BoardState ExecuteMove(BoardState board, Move move, PlayerColor player)
        {
            // Create a copy to avoid modifying original
            BoardState newBoard = board.Clone();
            ExecuteOnBoard(newBoard, move, player);
            return newBoard;
        }
    }
}
