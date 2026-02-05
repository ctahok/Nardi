using System.Collections.Generic;
using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// Validates the Bridge rule:
    /// Cannot create a prime (6 consecutive blocked points) that traps all opponent checkers
    /// </summary>
    public class BridgeRuleValidator
    {
        /// <summary>
        /// Check if a move would create an illegal bridge
        /// </summary>
        public MoveValidation ValidateMove(BoardState board, Move move, PlayerColor player)
        {
            // Simulate the move
            var simulatedBoard = board.Clone();
            MoveExecutor.ExecuteOnBoard(simulatedBoard, move, player);

            // Check if this creates a 6-point prime
            if (HasIllegalBridge(simulatedBoard, player))
            {
                return MoveValidation.Invalid(
                    "Bridge rule: cannot block all opponent checkers with 6-point prime");
            }

            return MoveValidation.Valid();
        }

        /// <summary>
        /// Check if the board has an illegal 6-point prime
        /// </summary>
        public bool HasIllegalBridge(BoardState board, PlayerColor player)
        {
            var opponent = player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
            
            // Find all 6-consecutive blocked points
            for (int start = 1; start <= 19; start++)
            {
                if (IsSixPointPrime(board, start, player))
                {
                    // Check if all opponent checkers are trapped behind this prime
                    if (AreAllOpponentCheckersBehindPrime(board, start, opponent))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Check if there are 6 consecutive points blocked by player
        /// </summary>
        private bool IsSixPointPrime(BoardState board, int startPoint, PlayerColor player)
        {
            for (int i = 0; i < GameConstants.BRIDGE_LENGTH; i++)
            {
                int point = startPoint + i;
                if (point > 24) point -= 24;  // Wrap around

                var p = board.GetPoint(point);
                if (p.Occupant != player || p.Count < 2)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Check if all opponent checkers are behind the prime (cannot escape)
        /// </summary>
        private bool AreAllOpponentCheckersBehindPrime(BoardState board, int primeStart, PlayerColor opponent)
        {
            int primeEnd = primeStart + GameConstants.BRIDGE_LENGTH - 1;
            if (primeEnd > 24) primeEnd -= 24;

            foreach (int pos in board.GetPlayerPositions(opponent))
            {
                // Check if this checker is past the prime (has escaped)
                if (IsPositionPastPrime(pos, primeStart, primeEnd, opponent))
                {
                    return false;  // At least one checker escaped
                }
            }

            // Also check if opponent has borne off any checkers
            if (board.BearOff[opponent] > 0)
                return false;

            return true;  // All trapped
        }

        /// <summary>
        /// Check if a position is past (ahead of) the prime in movement direction
        /// </summary>
        private bool IsPositionPastPrime(int position, int primeStart, int primeEnd, PlayerColor player)
        {
            // Simplified logic - would need proper wrap-around handling
            if (player == PlayerColor.White)
            {
                return position < primeStart;
            }
            else
            {
                // Black's direction is more complex due to wrap
                return position < primeStart || position > primeEnd;
            }
        }
    }
}
