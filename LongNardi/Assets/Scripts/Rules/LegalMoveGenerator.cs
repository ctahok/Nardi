using System.Collections.Generic;
using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// Generates all legal moves for the current player
    /// </summary>
    public class LegalMoveGenerator
    {
        private readonly MoveValidator _validator;

        public LegalMoveGenerator()
        {
            _validator = new MoveValidator();
        }

        /// <summary>
        /// Get all legal moves for the current game state
        /// </summary>
        public List<(int from, int to, int die)> GetLegalMoves(GameState gameState)
        {
            var legalMoves = new List<(int, int, int)>();
            var player = gameState.CurrentTurn;
            var remainingDice = gameState.GetRemainingDice();

            if (remainingDice.Count == 0)
                return legalMoves;

            // Get all positions with player's checkers
            foreach (int fromPoint in gameState.Board.GetPlayerPositions(player))
            {
                // Try each remaining die value
                foreach (int dieValue in remainingDice)
                {
                    // Calculate destination
                    int toPoint = CalculateDestination(fromPoint, dieValue, player);

                    // Validate the move
                    var validation = _validator.ValidateMove(gameState, fromPoint, toPoint, dieValue);
                    
                    if (validation.IsValid)
                    {
                        legalMoves.Add((fromPoint, toPoint, dieValue));
                    }

                    // Also check bearing off if applicable
                    if (CanAttemptBearOff(gameState, fromPoint, dieValue))
                    {
                        var bearOffValidation = ValidateBearOff(gameState, fromPoint, dieValue);
                        if (bearOffValidation.IsValid)
                        {
                            legalMoves.Add((fromPoint, 0, dieValue));  // 0 = bear off
                        }
                    }
                }
            }

            return legalMoves;
        }

        /// <summary>
        /// Calculate destination point for a move
        /// </summary>
        private int CalculateDestination(int from, int dieValue, PlayerColor player)
        {
            if (player == PlayerColor.White)
            {
                // White moves from high to low
                int dest = from - dieValue;
                return dest >= 1 ? dest : 0;  // 0 = bear off
            }
            else
            {
                // Black moves counter-clockwise with wrap
                int dest = from - dieValue;
                if (dest < 1)
                {
                    // Wrap around: 1 → 24, 0 → 23, etc.
                    dest = 24 + dest;
                }
                // Check if in bear off zone
                if (dest >= 13 && dest <= 18 && from >= 13 && from <= 18)
                {
                    // Already in home, moving within home
                    return dest;
                }
                return dest;
            }
        }

        /// <summary>
        /// Check if player can attempt to bear off from this position
        /// </summary>
        private bool CanAttemptBearOff(GameState gameState, int fromPoint, int dieValue)
        {
            var player = gameState.CurrentTurn;
            
            // Must have all checkers in home
            if (!gameState.Board.AllCheckersInHome(player))
                return false;

            // Check if this is a valid bear off position
            if (player == PlayerColor.White)
            {
                return fromPoint <= 6 && fromPoint >= 1;
            }
            else
            {
                return fromPoint >= 13 && fromPoint <= 18;
            }
        }

        /// <summary>
        /// Validate a bear off move
        /// </summary>
        private MoveValidation ValidateBearOff(GameState gameState, int fromPoint, int dieValue)
        {
            var player = gameState.CurrentTurn;

            if (player == PlayerColor.White)
            {
                // Exact roll or higher (if no higher occupied)
                if (fromPoint == dieValue)
                    return MoveValidation.Valid();

                if (fromPoint < dieValue)
                {
                    // Can bear off with higher die if no higher points occupied
                    for (int p = fromPoint + 1; p <= 6; p++)
                    {
                        if (gameState.Board.GetCheckerCount(p, player) > 0)
                            return MoveValidation.Invalid("Must move checker from higher point first");
                    }
                    return MoveValidation.Valid();
                }
            }
            else
            {
                // Black bears off from points 13-18, point 13 is highest
                int bearOffValue = fromPoint - 12;  // Convert to 1-6 range
                if (bearOffValue == dieValue)
                    return MoveValidation.Valid();

                if (bearOffValue < dieValue)
                {
                    for (int p = fromPoint + 1; p <= 18; p++)
                    {
                        if (gameState.Board.GetCheckerCount(p, player) > 0)
                            return MoveValidation.Invalid("Must move checker from higher point first");
                    }
                    return MoveValidation.Valid();
                }
            }

            return MoveValidation.Invalid("Die value doesn't allow bear off from this point");
        }

        /// <summary>
        /// Check if player must use the higher die (when only one move possible)
        /// </summary>
        public bool MustUseHigherDie(GameState gameState)
        {
            var legalMoves = GetLegalMoves(gameState);
            if (legalMoves.Count <= 1) return false;

            // Get unique die values that can be used
            var usableDice = new HashSet<int>();
            foreach (var move in legalMoves)
            {
                usableDice.Add(move.die);
            }

            // If only one die can make a move, no choice
            if (usableDice.Count == 1) return false;

            // If both dice can make exactly one move each, must use higher
            // (This is the forced move scenario)
            return true;
        }
    }
}
