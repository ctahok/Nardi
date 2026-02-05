using UnityEngine;

namespace LongNardi.Rules
{
    /// <summary>
    /// Validates the Head Rule for Long Nardi
    /// Phase 01: Foundation
    /// Task 1.2: Rule Validators
    /// 
    /// Head Rule: Only 1 checker may leave the starting point (Head) per turn
    /// Exception: On the first turn only, rolling 6-6, 4-4, or 3-3 allows moving 2 checkers from Head
    /// 
    /// White's Head: Point 24
    /// Black's Head: Point 12
    /// </summary>
    public class HeadRuleValidator
    {
        /// <summary>
        /// Check if moving from Head is allowed
        /// </summary>
        public bool CanMoveFromHead(int headPoint, Core.GameState state)
        {
            if (state == null) return false;
            
            PlayerColor player = state.CurrentTurn;
            
            // Verify this is actually the player's head
            int playerHead = GetPlayerHead(player);
            if (headPoint != playerHead)
            {
                // Not moving from head - no restriction
                return true;
            }
            
            // Check if already moved from head this turn
            if (!state.HeadMovedThisTurn)
            {
                // First move from head - always allowed
                return true;
            }
            
            // Already moved from head this turn
            // Check for exception: First turn with qualifying doubles
            if (IsHeadExceptionAllowed(state))
            {
                // Exception applies - can move second checker from head
                Debug.Log($"Head Rule Exception: {player} can move second checker from head (qualifying doubles on first turn)");
                return true;
            }
            
            // Head rule violation
            Debug.Log($"Head Rule Violation: {player} already moved from head this turn");
            return false;
        }
        
        /// <summary>
        /// Mark that player has moved from head this turn
        /// </summary>
        public void MarkHeadMoved(Core.GameState state)
        {
            if (state != null)
            {
                state.HeadMovedThisTurn = true;
            }
        }
        
        /// <summary>
        /// Check if moving from specific point is moving from head
        /// </summary>
        public bool IsMovingFromHead(int fromPoint, PlayerColor player)
        {
            int playerHead = GetPlayerHead(player);
            return fromPoint == playerHead;
        }
        
        /// <summary>
        /// Get the head position for a player
        /// </summary>
        public int GetPlayerHead(PlayerColor player)
        {
            return player == PlayerColor.White ? 24 : 12;
        }
        
        /// <summary>
        /// Check if head exception applies (qualifying doubles on first turn)
        /// </summary>
        private bool IsHeadExceptionAllowed(Core.GameState state)
        {
            // Must be first turn of the game
            if (!state.IsFirstTurn)
            {
                return false;
            }
            
            // Must have rolled doubles
            if (state.DiceRoll[0] != state.DiceRoll[1])
            {
                return false;
            }
            
            // Must be qualifying doubles: 6-6, 4-4, or 3-3
            int roll = state.DiceRoll[0];
            bool isQualifying = roll == 6 || roll == 4 || roll == 3;
            
            return isQualifying;
        }
        
        /// <summary>
        /// Get description of why head move is blocked (for UI messages)
        /// </summary>
        public string GetBlockReason(PlayerColor player)
        {
            return $"Head Rule: Only one checker may leave the head per turn (unless you roll 6-6, 4-4, or 3-3 on your first turn)";
        }
    }
}