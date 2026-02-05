using System;
using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// Validation result for move attempts
    /// </summary>
    public class MoveValidation
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }

        public static MoveValidation Valid() => new MoveValidation { IsValid = true };
        public static MoveValidation Invalid(string message) => 
            new MoveValidation { IsValid = false, ErrorMessage = message };
    }

    /// <summary>
    /// Validates moves according to Long Nardi rules
    /// </summary>
    public class MoveValidator
    {
        /// <summary>
        /// Validate a move against all Long Nardi rules
        /// </summary>
        public MoveValidation ValidateMove(GameState gameState, int fromPoint, int toPoint, int dieValue)
        {
            var board = gameState.Board;
            var player = gameState.CurrentTurn;

            // 1. Check if there's a checker to move
            var sourcePoint = board.GetPoint(fromPoint);
            if (sourcePoint.Occupant != player || sourcePoint.Count == 0)
                return MoveValidation.Invalid("No checker to move from this point");

            // 2. Check direction (counter-clockwise for both players)
            if (!IsValidDirection(fromPoint, toPoint, player))
                return MoveValidation.Invalid("Invalid direction: both players move counter-clockwise");

            // 3. Check distance matches die value
            int distance = CalculateDistance(fromPoint, toPoint, player);
            if (distance != dieValue)
                return MoveValidation.Invalid($"Move distance ({distance}) doesn't match die value ({dieValue})");

            // 4. Check destination is not blocked
            if (toPoint > 0 && board.IsPointBlocked(toPoint, player))
                return MoveValidation.Invalid($"Point {toPoint} is blocked by opponent");

            // 5. Check head rule
            var headValidation = HeadRuleValidator.Validate(gameState, fromPoint);
            if (!headValidation.IsValid)
                return headValidation;

            return MoveValidation.Valid();
        }

        /// <summary>
        /// Check if movement is in valid counter-clockwise direction
        /// Both players move counter-clockwise:
        /// - White: 24 → 23 → ... → 1 (bear off)
        /// - Black: 12 → 11 → ... → 1 → 24 → 23 → ... → 13 (bear off)
        /// </summary>
        public bool IsValidDirection(int from, int to, PlayerColor player)
        {
            if (to == 0) return true;  // Bearing off is always valid direction

            if (player == PlayerColor.White)
            {
                // White moves from high to low: 24 → 1
                return to < from;
            }
            else
            {
                // Black moves: 12 → 1, then wraps 24 → 13
                if (from <= 12 && from > 0)
                {
                    // In lower half: must go towards 1, or wrap to upper half
                    if (to < from && to >= 1) return true;
                    if (from == 1 && to == 24) return true;  // Wrap around
                    return false;
                }
                else
                {
                    // In upper half (after wrap): 24 → 13
                    return to < from && to >= 13;
                }
            }
        }

        /// <summary>
        /// Calculate the distance between two points considering wrapping
        /// </summary>
        public int CalculateDistance(int from, int to, PlayerColor player)
        {
            if (to == 0)
            {
                // Bearing off distance
                return from;  // Simplified - adjust for actual bear off rules
            }

            if (player == PlayerColor.White)
            {
                // Simple: from - to
                return from - to;
            }
            else
            {
                // Black may wrap around the board
                if (from > to && from <= 12)
                {
                    // Moving in lower half
                    return from - to;
                }
                else if (from == 1 && to >= 13)
                {
                    // Wrapping from 1 to upper half (24, 23, ...)
                    // Distance = 1 + (25 - to) but this is rare
                    return 1 + (25 - to);
                }
                else if (from > 12 && to >= 13)
                {
                    // Moving in upper half
                    return from - to;
                }
                else
                {
                    // Complex wrap case
                    if (to < from) return from - to;
                    return from + (24 - to) + 1;  // Wrap around
                }
            }
        }
    }

    /// <summary>
    /// Validates the Head rule:
    /// Only one checker may leave the Head position per turn
    /// Exception: First turn with doubles 6-6, 4-4, or 3-3 allows two
    /// </summary>
    public static class HeadRuleValidator
    {
        public static MoveValidation Validate(GameState gameState, int fromPoint)
        {
            var player = gameState.CurrentTurn;
            int headPosition = gameState.GetHeadPosition(player);

            // Not moving from head - no restriction
            if (fromPoint != headPosition)
                return MoveValidation.Valid();

            // First head move this turn is always allowed
            if (!gameState.HeadMovedThisTurn)
                return MoveValidation.Valid();

            // Second head move - check for exception
            if (gameState.HasHeadRuleException())
                return MoveValidation.Valid();

            return MoveValidation.Invalid(
                "Head rule: only one checker may leave the Head per turn");
        }

        /// <summary>
        /// Check if a position is the Head for a player
        /// </summary>
        public static bool IsHeadPosition(int position, PlayerColor player)
        {
            return position == (player == PlayerColor.White 
                ? GameConstants.HEAD_WHITE 
                : GameConstants.HEAD_BLACK);
        }
    }
}
