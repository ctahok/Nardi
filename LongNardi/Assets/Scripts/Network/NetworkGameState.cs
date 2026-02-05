using System;
using UnityEngine;
using Fusion;
using LongNardi.Core;

namespace LongNardi.Network
{
    /// <summary>
    /// Synchronized game state over network
    /// Task W5-003: Implement Network Game State Sync
    /// </summary>
    public class NetworkGameState : NetworkBehaviour
    {
        [Header("Game State")]
        [Networked] public NetworkString<_16> MatchId { get; set; }
        [Networked] public PlayerColor CurrentTurn { get; set; }
        [Networked] public int TurnNumber { get; set; }
        [Networked] public int Dice1 { get; set; }
        [Networked] public int Dice2 { get; set; }
        [Networked] public NetworkBool Dice1Used { get; set; }
        [Networked] public NetworkBool Dice2Used { get; set; }
        [Networked] public NetworkBool HeadMovedThisTurn { get; set; }
        [Networked] public NetworkBool IsFirstTurn { get; set; }

        [Header("Player Info")]
        [Networked] public NetworkString<_16> WhitePlayerId { get; set; }
        [Networked] public NetworkString<_16> BlackPlayerId { get; set; }
        [Networked] public int WhiteElo { get; set; }
        [Networked] public int BlackElo { get; set; }

        [Header("Board State - Networked Arrays")]
        [Networked, Capacity(24)] 
        public NetworkArray<int> WhiteCheckers { get; }
        
        [Networked, Capacity(24)]
        public NetworkArray<int> BlackCheckers { get; }
        
        [Networked] public int WhiteBearOff { get; set; }
        [Networked] public int BlackBearOff { get; set; }

        // Local game state reference
        private GameState _localGameState;
        private GameController _gameController;

        // Events
        public event Action<Move> OnMoveExecuted;
        public event Action<int[]> OnDiceRolled;
        public event Action<GameResult> OnGameEnded;

        public override void Spawned()
        {
            if (Object.HasStateAuthority)
            {
                // Initialize game state on host
                InitializeNetworkState();
            }
        }

        /// <summary>
        /// Initialize network game state
        /// </summary>
        private void InitializeNetworkState()
        {
            MatchId = Guid.NewGuid().ToString();
            CurrentTurn = PlayerColor.White;
            TurnNumber = 1;
            IsFirstTurn = true;
            
            // Initialize board - White 15 on point 24, Black 15 on point 12
            for (int i = 0; i < 24; i++)
            {
                WhiteCheckers.Set(i, 0);
                BlackCheckers.Set(i, 0);
            }
            
            WhiteCheckers.Set(23, 15);  // Point 24 (0-indexed)
            BlackCheckers.Set(11, 15);  // Point 12 (0-indexed)
            
            WhiteBearOff = 0;
            BlackBearOff = 0;
        }

        /// <summary>
        /// Roll dice (server authoritative)
        /// </summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_RequestDiceRoll(PlayerRef player)
        {
            if (!Object.HasStateAuthority) return;

            // Verify it's the correct player's turn
            PlayerColor playerColor = GetPlayerColor(player);
            if (playerColor != CurrentTurn)
            {
                Debug.LogWarning($"Not {playerColor}'s turn");
                return;
            }

            // Generate server dice roll
            int seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            UnityEngine.Random.InitState(seed);
            
            Dice1 = UnityEngine.Random.Range(1, 7);
            Dice2 = UnityEngine.Random.Range(1, 7);
            Dice1Used = false;
            Dice2Used = false;
            HeadMovedThisTurn = false;

            // Notify all clients
            RPC_DiceRolled(Dice1, Dice2, seed);
        }

        /// <summary>
        /// Broadcast dice roll to all clients
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_DiceRolled(int die1, int die2, int seed)
        {
            int[] diceValues = new int[] { die1, die2 };
            OnDiceRolled?.Invoke(diceValues);
            
            Debug.Log($"Dice rolled: {die1}, {die2} (Seed: {seed})");
        }

        /// <summary>
        /// Execute a move (server authoritative)
        /// </summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_ExecuteMove(int fromPoint, int toPoint, int dieValue, PlayerRef player)
        {
            if (!Object.HasStateAuthority) return;

            // Verify player
            PlayerColor playerColor = GetPlayerColor(player);
            if (playerColor != CurrentTurn)
            {
                Debug.LogWarning("Invalid player attempting move");
                return;
            }

            // Validate move locally
            if (!ValidateMove(fromPoint, toPoint, dieValue, playerColor))
            {
                Debug.LogWarning($"Invalid move: {fromPoint} -> {toPoint}");
                return;
            }

            // Execute move on network state
            ExecuteMoveOnNetworkState(fromPoint, toPoint, dieValue, playerColor);

            // Broadcast to all clients
            RPC_MoveMade(fromPoint, toPoint, dieValue, playerColor);
        }

        /// <summary>
        /// Broadcast move to all clients
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_MoveMade(int fromPoint, int toPoint, int dieValue, PlayerColor player)
        {
            Move move = new Move(
                TurnNumber,
                player == PlayerColor.White ? WhitePlayerId.ToString() : BlackPlayerId.ToString(),
                new int[] { Dice1, Dice2 },
                fromPoint,
                toPoint,
                dieValue
            );

            OnMoveExecuted?.Invoke(move);
            Debug.Log($"Move executed: {fromPoint} -> {toPoint}");
        }

        /// <summary>
        /// End turn and switch players
        /// </summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_EndTurn(PlayerRef player)
        {
            if (!Object.HasStateAuthority) return;

            PlayerColor playerColor = GetPlayerColor(player);
            if (playerColor != CurrentTurn)
            {
                Debug.LogWarning("Not player's turn");
                return;
            }

            // Switch turn
            CurrentTurn = CurrentTurn == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
            TurnNumber++;
            HeadMovedThisTurn = false;
            
            if (IsFirstTurn)
            {
                IsFirstTurn = false;
            }

            // Notify clients
            RPC_TurnChanged(CurrentTurn, TurnNumber);
        }

        /// <summary>
        /// Broadcast turn change to all clients
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_TurnChanged(PlayerColor newTurn, int turnNumber)
        {
            Debug.Log($"Turn changed to {newTurn}, Turn #{turnNumber}");
        }

        /// <summary>
        /// Execute move on network state
        /// </summary>
        private void ExecuteMoveOnNetworkState(int fromPoint, int toPoint, int dieValue, PlayerColor player)
        {
            int fromIndex = fromPoint - 1;
            int toIndex = toPoint - 1;

            if (player == PlayerColor.White)
            {
                // Remove from source
                int current = WhiteCheckers[fromIndex];
                WhiteCheckers.Set(fromIndex, current - 1);

                // Add to destination
                if (toPoint == 0)
                {
                    WhiteBearOff++;
                }
                else
                {
                    int dest = WhiteCheckers[toIndex];
                    WhiteCheckers.Set(toIndex, dest + 1);
                }
            }
            else
            {
                // Remove from source
                int current = BlackCheckers[fromIndex];
                BlackCheckers.Set(fromIndex, current - 1);

                // Add to destination
                if (toPoint == 0)
                {
                    BlackBearOff++;
                }
                else
                {
                    int dest = BlackCheckers[toIndex];
                    BlackCheckers.Set(toIndex, dest + 1);
                }
            }

            // Mark die as used
            if (dieValue == Dice1 && !Dice1Used)
            {
                Dice1Used = true;
            }
            else if (dieValue == Dice2 && !Dice2Used)
            {
                Dice2Used = true;
            }

            // Check for head move
            if ((player == PlayerColor.White && fromPoint == 24) ||
                (player == PlayerColor.Black && fromPoint == 12))
            {
                HeadMovedThisTurn = true;
            }

            // Check win condition
            CheckWinCondition();
        }

        /// <summary>
        /// Validate move
        /// </summary>
        private bool ValidateMove(int fromPoint, int toPoint, int dieValue, PlayerColor player)
        {
            // Basic validation - use MoveValidator for full validation
            if (fromPoint < 1 || fromPoint > 24) return false;
            if (toPoint < 0 || toPoint > 24) return false;

            return true;
        }

        /// <summary>
        /// Check if game is won
        /// </summary>
        private void CheckWinCondition()
        {
            if (WhiteBearOff == 15)
            {
                DeclareWinner(PlayerColor.White);
            }
            else if (BlackBearOff == 15)
            {
                DeclareWinner(PlayerColor.Black);
            }
        }

        /// <summary>
        /// Declare winner
        /// </summary>
        private void DeclareWinner(PlayerColor winner)
        {
            WinType winType = DetermineWinType(winner);
            RPC_GameEnded(winner, winType);
        }

        /// <summary>
        /// Determine win type (Normal/Mars/Oin)
        /// </summary>
        private WinType DetermineWinType(PlayerColor winner)
        {
            PlayerColor loser = winner == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
            int loserBearOff = loser == PlayerColor.White ? WhiteBearOff : BlackBearOff;

            if (loserBearOff > 0)
                return WinType.Normal;

            // Check for Oin (checkers in winner's home)
            // Simplified - full implementation would check home quadrant
            return WinType.Mars;
        }

        /// <summary>
        /// Broadcast game end to all clients
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_GameEnded(PlayerColor winner, WinType winType)
        {
            GameResult result = new GameResult(winner, winType);
            OnGameEnded?.Invoke(result);
            Debug.Log($"Game ended: {winner} wins ({winType})");
        }

        /// <summary>
        /// Get player color from PlayerRef
        /// </summary>
        private PlayerColor GetPlayerColor(PlayerRef player)
        {
            // Determine based on player index or custom property
            // For now, Player 0 = White, Player 1 = Black
            return player.PlayerId == 0 ? PlayerColor.White : PlayerColor.Black;
        }

        /// <summary>
        /// Sync local game state to network state
        /// </summary>
        public void SyncFromLocal(GameState localState)
        {
            if (!Object.HasStateAuthority) return;

            _localGameState = localState;
            
            // Sync to network
            CurrentTurn = localState.CurrentTurn;
            TurnNumber = localState.TurnNumber;
            // ... sync other properties
        }

        /// <summary>
        /// Sync network state to local game state
        /// </summary>
        public GameState SyncToLocal()
        {
            if (_localGameState == null)
            {
                _localGameState = new GameState();
            }

            _localGameState.CurrentTurn = CurrentTurn;
            _localGameState.TurnNumber = TurnNumber;
            _localGameState.DiceRoll = new int[] { Dice1, Dice2 };
            // ... sync other properties

            return _localGameState;
        }
    }
}
