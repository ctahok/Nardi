using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using LongNardi.Core;
using LongNardi.Rules;

namespace LongNardi.Core
{
    /// <summary>
    /// Complete Game Controller with Forced Move Rules
    /// 
    /// Implements:
    /// - Forced higher die when only one move possible
    /// - Move exhaustion detection (auto-end turn)
    /// - Move dependency checking (order matters!)
    /// - Match-based scoring (1, 2, 3 points)
    /// </summary>
    public class CompleteGameController
    {
        private GameState _gameState;
        private MatchState _matchState;
        private readonly CompleteLegalMoveGenerator _moveGenerator;
        private readonly CustomVariantLegalMoveGenerator _customMoveGenerator;
        private readonly HeadRuleValidator _headValidator;
        private readonly WinDetector _winDetector;
        
        public GameState GameState => _gameState;
        public MatchState MatchState => _matchState;
        
        /// <summary>
        /// Enable custom variant: Skip intermediate points when moving total of dice
        /// </summary>
        public bool UseCustomVariant { get; set; } = false;
        
        // Events
        public event System.Action OnTurnStarted;
        public event System.Action OnTurnEnded;
        public event System.Action<GameResult> OnGameEnded;
        public event System.Action<string> OnForcedMove; // Message explaining forced move
        
        public CompleteGameController()
        {
            _moveGenerator = new CompleteLegalMoveGenerator();
            _customMoveGenerator = new CustomVariantLegalMoveGenerator();
            _headValidator = new HeadRuleValidator();
            _winDetector = new WinDetector();
        }
        
        /// <summary>
        /// Constructor with custom variant option
        /// </summary>
        public CompleteGameController(bool useCustomVariant) : this()
        {
            UseCustomVariant = useCustomVariant;
        }
        
        /// <summary>
        /// Start a new match (best of 3 games)
        /// </summary>
        public void NewMatch(PlayerInfo white, PlayerInfo black)
        {
            _matchState = new MatchState
            {
                WhitePlayer = white,
                BlackPlayer = black
            };
            
            StartNewGame();
        }
        
        /// <summary>
        /// Start a new game within the match
        /// </summary>
        public void StartNewGame()
        {
            _gameState = new GameState
            {
                WhitePlayer = _matchState.WhitePlayer,
                BlackPlayer = _matchState.BlackPlayer,
                Board = BoardState.InitialPosition(),
                Status = GameStatus.InProgress,
                CurrentTurn = PlayerColor.White, // Alternate? Or winner of previous?
                IsFirstTurn = true,
                TurnNumber = 1
            };
            
            // Determine first player based on match rules
            // Winner of previous game goes first
            if (_matchState.GameHistory.Count > 0)
            {
                var lastWinner = _matchState.GameHistory.Last().Winner;
                _gameState.CurrentTurn = lastWinner;
            }
        }
        
        /// <summary>
        /// Roll dice with forced move detection
        /// </summary>
        public int[] RollDice()
        {
            // Roll
            _gameState.DiceRoll[0] = UnityEngine.Random.Range(1, 7);
            _gameState.DiceRoll[1] = UnityEngine.Random.Range(1, 7);
            _gameState.DiceUsed[0] = false;
            _gameState.DiceUsed[1] = false;
            _gameState.HeadMovedThisTurn = false;
            
            // CRITICAL: Check forced moves immediately after roll
            var availableMoves = _moveGenerator.GetValidMoveSequences(_gameState);
            
            // CUSTOM VARIANT: Also check custom moves if enabled
            List<CustomMove> customMoves = null;
            if (UseCustomVariant)
            {
                customMoves = _customMoveGenerator.GetLegalMoves(_gameState);
                if (customMoves.Any(m => m.IsTotalMove))
                {
                    OnForcedMove?.Invoke("Custom variant active: You can move total of dice, skipping intermediate points!");
                }
            }
            
            if (availableMoves.Count == 0 && (customMoves == null || customMoves.Count == 0))
            {
                // No legal moves - auto skip turn
                OnForcedMove?.Invoke("No legal moves available - skipping turn");
                EndTurn();
                return _gameState.DiceRoll;
            }
            
            // Check if only one die can be played (forced move)
            var completeSequences = availableMoves.Where(s => s.IsComplete).ToList();
            var partialSequences = availableMoves.Where(s => s.IsPartial).ToList();
            
            if (completeSequences.Count == 0 && partialSequences.Count == 1)
            {
                // Only one die playable - FORCED
                var forcedSeq = partialSequences[0];
                int forcedDieValue = forcedSeq.FirstMove.DieValue;
                int otherDieValue = GetOtherDieValue(forcedDieValue);
                
                OnForcedMove?.Invoke($"Forced move: Must play {forcedDieValue} (cannot play {otherDieValue})");
            }
            else if (completeSequences.Count == 1 && completeSequences[0].IsForced)
            {
                // Only one complete sequence - FORCED ORDER
                var forcedSeq = completeSequences[0];
                OnForcedMove?.Invoke($"Forced order: Must play {forcedSeq.FirstMove.DieValue} first, then {forcedSeq.SecondMove.DieValue}");
            }
            
            OnTurnStarted?.Invoke();
            return _gameState.DiceRoll;
        }
        
        /// <summary>
        /// Attempt to make a move - validates and enforces rules
        /// </summary>
        public bool TryMakeMove(int fromPoint, int toPoint, int dieIndex)
        {
            int dieValue = _gameState.DiceRoll[dieIndex];
            
            // Get all valid sequences
            var sequences = _moveGenerator.GetValidMoveSequences(_gameState);
            
            // Check if this move is valid
            var matchingSeq = sequences.FirstOrDefault(s => 
                s.FirstMove.FromPoint == fromPoint && 
                s.FirstMove.ToPoint == toPoint &&
                s.FirstMove.DieIndex == dieIndex);
            
            if (matchingSeq == null)
            {
                // Check if it's a second move
                matchingSeq = sequences.FirstOrDefault(s =>
                    s.CanPlayBoth &&
                    s.SecondMove.FromPoint == fromPoint &&
                    s.SecondMove.ToPoint == toPoint &&
                    s.SecondMove.DieIndex == dieIndex);
            }
            
            if (matchingSeq == null)
            {
                Debug.LogError($"Invalid move: {fromPoint} to {toPoint} with die {dieValue}");
                return false;
            }
            
            // Check forced move rule
            if (!ValidateForcedMoveRule(sequences, dieIndex))
            {
                return false;
            }
            
            // Execute the move
            ExecuteMove(fromPoint, toPoint, dieIndex);
            
            // After move, check if more moves available
            CheckMoveExhaustion();
            
            return true;
        }
        
        /// <summary>
        /// Validate forced move rule: Must play higher die if only one possible
        /// </summary>
        private bool ValidateForcedMoveRule(List<MoveSequence> sequences, int attemptedDieIndex)
        {
            var availableDice = GetAvailableDice();
            
            if (availableDice.Count < 2)
                return true; // Only one die, no choice
            
            int attemptedDie = _gameState.DiceRoll[attemptedDieIndex];
            int otherDieIndex = attemptedDieIndex == 0 ? 1 : 0;
            int otherDie = _gameState.DiceRoll[otherDieIndex];
            
            // Check what can be played with each die
            bool canPlayAttempted = sequences.Any(s => s.FirstMove.DieIndex == attemptedDieIndex);
            bool canPlayOther = sequences.Any(s => s.FirstMove.DieIndex == otherDieIndex);
            
            if (canPlayAttempted && canPlayOther)
            {
                // Both playable - check if order matters
                var seqWithAttemptedFirst = sequences.FirstOrDefault(s => 
                    s.FirstMove.DieIndex == attemptedDieIndex && s.CanPlayBoth);
                var seqWithOtherFirst = sequences.FirstOrDefault(s => 
                    s.FirstMove.DieIndex == otherDieIndex && s.CanPlayBoth);
                
                if (seqWithAttemptedFirst == null && seqWithOtherFirst != null)
                {
                    // Playing attempted first blocks the other die - FORBIDDEN
                    OnForcedMove?.Invoke($"Cannot play {attemptedDie} first - would block {otherDie}. Must play {otherDie} first.");
                    return false;
                }
                
                // Both orders work, or attempted works - allowed
                return true;
            }
            
            if (!canPlayAttempted && canPlayOther)
            {
                // Cannot play attempted, must play other
                OnForcedMove?.Invoke($"Cannot play {attemptedDie}. Must play {otherDie}.");
                return false;
            }
            
            if (canPlayAttempted && !canPlayOther)
            {
                // Can only play attempted - FORCED
                return true;
            }
            
            return false; // Neither playable
        }
        
        /// <summary>
        /// Check if no more moves available and auto-end turn
        /// </summary>
        private void CheckMoveExhaustion()
        {
            var sequences = _moveGenerator.GetValidMoveSequences(_gameState);
            
            if (sequences.Count == 0)
            {
                // No legal moves remaining
                Debug.Log("No legal moves remaining - ending turn");
                EndTurn();
                return;
            }
            
            // Check if any moves can be made with remaining dice
            bool canMakeMove = sequences.Any(s => s.IsComplete || s.IsPartial);
            
            if (!canMakeMove)
            {
                Debug.Log("Cannot make any more moves - ending turn");
                EndTurn();
            }
        }
        
        /// <summary>
        /// Execute a move
        /// </summary>
        private void ExecuteMove(int from, int to, int dieIndex)
        {
            var player = _gameState.CurrentTurn;
            
            // Remove from source
            _gameState.Board.RemoveChecker(from, player);
            
            // Add to destination or bear off
            if (to == 0)
            {
                _gameState.Board.BearOff[player]++;
            }
            else
            {
                _gameState.Board.AddChecker(to, player);
            }
            
            // Mark die used
            _gameState.DiceUsed[dieIndex] = true;
            
            // Check head rule
            if (_headValidator.IsMovingFromHead(from, player))
            {
                _headValidator.MarkHeadMoved(_gameState);
            }
            
            // Record move
            var move = new Move(_gameState.TurnNumber, player.ToString(), 
                _gameState.DiceRoll, from, to, _gameState.DiceRoll[dieIndex]);
            _gameState.RecordMove(move);
            
            // Check for win
            CheckWinCondition();
        }
        
        /// <summary>
        /// Check if game has been won
        /// </summary>
        private void CheckWinCondition()
        {
            var winResult = _winDetector.CheckWin(_gameState);
            
            if (winResult != null)
            {
                // Game won - record in match
                int opponentBearOff = (winResult.Winner == PlayerColor.White) 
                    ? _gameState.Board.BearOff[PlayerColor.Black]
                    : _gameState.Board.BearOff[PlayerColor.White];
                
                _matchState.RecordGameWin(winResult.Winner, winResult.WinType, opponentBearOff);
                
                _gameState.DeclareWinner(winResult.Winner, winResult.WinType);
                OnGameEnded?.Invoke(winResult);
                
                // Check if match is over
                if (_matchState.Status == MatchStatus.Completed)
                {
                    HandleMatchEnd();
                }
                else
                {
                    // Start next game
                    StartNewGame();
                }
            }
        }
        
        /// <summary>
        /// End current turn
        /// </summary>
        public void EndTurn()
        {
            _gameState.EndTurn();
            OnTurnEnded?.Invoke();
            
            // Trigger AI if needed
            if (_gameState.CurrentTurn == PlayerColor.Black)
            {
                // AI turn
            }
        }
        
        /// <summary>
        /// Get the other die value
        /// </summary>
        private int GetOtherDieValue(int dieValue)
        {
            if (_gameState.DiceRoll[0] == dieValue)
                return _gameState.DiceRoll[1];
            return _gameState.DiceRoll[0];
        }
        
        /// <summary>
        /// Get available dice indices
        /// </summary>
        private List<int> GetAvailableDice()
        {
            var dice = new List<int>();
            if (!_gameState.DiceUsed[0]) dice.Add(0);
            if (!_gameState.DiceUsed[1]) dice.Add(1);
            return dice;
        }
        
        /// <summary>
        /// Handle match end
        /// </summary>
        private void HandleMatchEnd()
        {
            Debug.Log($"Match ended! Winner: {_matchState.MatchWinner}");
            Debug.Log($"Final score: {_matchState.GetMatchScoreDisplay()}");
        }
    }
}