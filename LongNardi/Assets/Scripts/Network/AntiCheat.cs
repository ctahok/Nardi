using UnityEngine;
using Fusion;

namespace LongNardi.Network
{
    /// <summary>
    /// Server-side move validation and anti-cheat
    /// Task W5-007: Implement Anti-Cheat Basics
    /// </summary>
    public class AntiCheat : NetworkBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _maxSuspiciousActions = 5;
        [SerializeField] private float _suspiciousActionWindow = 60f;

        [Header("Logging")]
        [SerializeField] private bool _logAllMoves = true;
        [SerializeField] private bool _logSuspiciousActivity = true;

        // Networked suspicious action tracking
        [Networked, Capacity(2)]
        private NetworkArray<int> SuspiciousActionCount { get; }

        [Networked, Capacity(2)]
        private NetworkArray<float> LastSuspiciousActionTime { get; }

        private NetworkGameState _gameState;

        public override void Spawned()
        {
            _gameState = GetComponent<NetworkGameState>();
        }

        /// <summary>
        /// Validate move on server before execution
        /// </summary>
        public bool ValidateMove(int fromPoint, int toPoint, int dieValue, PlayerColor player, PlayerRef playerRef)
        {
            if (!Object.HasStateAuthority)
            {
                Debug.LogWarning("AntiCheat: Only server can validate moves");
                return false;
            }

            // Check 1: Is it the player's turn?
            if (_gameState.CurrentTurn != player)
            {
                LogSuspiciousAction(playerRef, "Move attempted out of turn");
                return false;
            }

            // Check 2: Is the die value valid?
            if (!IsDieValueValid(dieValue))
            {
                LogSuspiciousAction(playerRef, $"Invalid die value: {dieValue}");
                return false;
            }

            // Check 3: Does the player have a checker at fromPoint?
            if (!HasCheckerAt(fromPoint, player))
            {
                LogSuspiciousAction(playerRef, $"No checker at point {fromPoint}");
                return false;
            }

            // Check 4: Is the destination valid (direction, blocking)?
            if (!IsDestinationValid(fromPoint, toPoint, dieValue, player))
            {
                LogSuspiciousAction(playerRef, $"Invalid destination: {fromPoint} -> {toPoint}");
                return false;
            }

            // Check 5: Head rule compliance
            if (!ValidateHeadRule(fromPoint, player))
            {
                LogSuspiciousAction(playerRef, "Head rule violation");
                return false;
            }

            // All checks passed
            if (_logAllMoves)
            {
                Debug.Log($"Move validated: {player} {fromPoint} -> {toPoint} (die: {dieValue})");
            }

            return true;
        }

        /// <summary>
        /// Validate dice roll result
        /// </summary>
        public bool ValidateDiceRoll(int die1, int die2, int serverSeed, PlayerRef playerRef)
        {
            if (!Object.HasStateAuthority) return false;

            // Check that dice values are within valid range
            if (die1 < 1 || die1 > 6 || die2 < 1 || die2 > 6)
            {
                LogSuspiciousAction(playerRef, $"Invalid dice values: {die1}, {die2}");
                return false;
            }

            // In production, would verify that client's dice match server's deterministic roll
            // For now, server always generates dice, so this is informational
            
            return true;
        }

        /// <summary>
        /// Check if die value is valid for current dice roll
        /// </summary>
        private bool IsDieValueValid(int dieValue)
        {
            if (_gameState == null) return false;

            int die1 = _gameState.Dice1;
            int die2 = _gameState.Dice2;
            bool die1Used = _gameState.Dice1Used;
            bool die2Used = _gameState.Dice2Used;

            // Check if die value matches available dice
            if (dieValue == die1 && !die1Used) return true;
            if (dieValue == die2 && !die2Used) return true;

            return false;
        }

        /// <summary>
        /// Check if player has a checker at the position
        /// </summary>
        private bool HasCheckerAt(int position, PlayerColor player)
        {
            if (_gameState == null) return false;
            if (position < 1 || position > 24) return false;

            int index = position - 1;
            int count = player == PlayerColor.White 
                ? _gameState.WhiteCheckers[index]
                : _gameState.BlackCheckers[index];

            return count > 0;
        }

        /// <summary>
        /// Validate destination (simplified - full validation in MoveValidator)
        /// </summary>
        private bool IsDestinationValid(int from, int to, int dieValue, PlayerColor player)
        {
            // Basic direction check (counter-clockwise)
            if (player == PlayerColor.White)
            {
                // White moves from high to low
                if (to > 0 && to >= from) return false;
            }
            else
            {
                // Black moves counter-clockwise (more complex with wrap)
                // Simplified check
            }

            // Check distance
            int distance = Mathf.Abs(from - to);
            if (to == 0) distance = from;  // Bear off

            if (distance != dieValue) return false;

            return true;
        }

        /// <summary>
        /// Validate Head rule
        /// </summary>
        private bool ValidateHeadRule(int fromPoint, PlayerColor player)
        {
            if (_gameState == null) return false;

            bool isHeadPosition = (player == PlayerColor.White && fromPoint == 24) ||
                                  (player == PlayerColor.Black && fromPoint == 12);

            if (!isHeadPosition) return true;  // Not moving from head

            // Check if already moved from head this turn
            if (_gameState.HeadMovedThisTurn)
            {
                // Check for exception (first turn with 6-6, 4-4, 3-3)
                if (_gameState.IsFirstTurn)
                {
                    int die1 = _gameState.Dice1;
                    int die2 = _gameState.Dice2;
                    
                    if (die1 == die2 && (die1 == 6 || die1 == 4 || die1 == 3))
                    {
                        return true;  // Exception applies
                    }
                }
                
                return false;  // Head rule violated
            }

            return true;
        }

        /// <summary>
        /// Log suspicious action
        /// </summary>
        private void LogSuspiciousAction(PlayerRef player, string reason)
        {
            if (!Object.HasStateAuthority) return;

            int playerIndex = player.PlayerId;
            float currentTime = Time.time;

            // Increment suspicious action count
            int currentCount = SuspiciousActionCount[playerIndex];
            SuspiciousActionCount.Set(playerIndex, currentCount + 1);
            LastSuspiciousActionTime.Set(playerIndex, currentTime);

            if (_logSuspiciousActivity)
            {
                Debug.LogWarning($"SUSPICIOUS: Player {player} - {reason} (Count: {currentCount + 1})");
            }

            // Check if threshold exceeded
            if (currentCount + 1 >= _maxSuspiciousActions)
            {
                BanPlayer(player, reason);
            }
        }

        /// <summary>
        /// Ban player for cheating
        /// </summary>
        private void BanPlayer(PlayerRef player, string reason)
        {
            Debug.LogError($"BANNED: Player {player} - Reason: {reason}");

            // In production, would:
            // 1. Store ban in database
            // 2. Kick player from session
            // 3. Report to anti-cheat system
            // 4. Award win to opponent

            RPC_PlayerBanned(player, reason);
        }

        /// <summary>
        /// Broadcast player ban
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_PlayerBanned(PlayerRef player, string reason)
        {
            Debug.Log($"Player {player} has been banned: {reason}");
            
            // Show message to clients
            // Disconnect the banned player
        }

        /// <summary>
        /// Reset suspicious action tracking for new turn
        /// </summary>
        public void ResetTurnTracking()
        {
            if (!Object.HasStateAuthority) return;

            float currentTime = Time.time;

            for (int i = 0; i < 2; i++)
            {
                float lastActionTime = LastSuspiciousActionTime[i];
                
                // Reset count if outside window
                if (currentTime - lastActionTime > _suspiciousActionWindow)
                {
                    SuspiciousActionCount.Set(i, 0);
                }
            }
        }

        /// <summary>
        /// Get suspicious action count for player
        /// </summary>
        public int GetSuspiciousActionCount(PlayerRef player)
        {
            return SuspiciousActionCount[player.PlayerId];
        }
    }
}
