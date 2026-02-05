using System;
using System.Collections.Generic;
using LongNardi.Core;
using LongNardi.Rules;

namespace LongNardi.Core
{
    /// <summary>
    /// Event arguments for game events
    /// </summary>
    public class MoveEventArgs : EventArgs
    {
        public Move Move { get; set; }
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class TurnEventArgs : EventArgs
    {
        public PlayerColor Player { get; set; }
        public int[] DiceRoll { get; set; }
    }

    public class GameEndEventArgs : EventArgs
    {
        public GameResult Result { get; set; }
    }

    /// <summary>
    /// Main game controller orchestrating all Long Nardi logic
    /// </summary>
    public class GameController
    {
        private GameState _gameState;
        private readonly MoveValidator _moveValidator;
        private readonly LegalMoveGenerator _legalMoveGenerator;
        private readonly BridgeRuleValidator _bridgeValidator;
        private readonly WinDetector _winDetector;
        private readonly Random _random;

        // Events
        public event EventHandler<MoveEventArgs> OnMoveMade;
        public event EventHandler<MoveEventArgs> OnMoveRejected;
        public event EventHandler<TurnEventArgs> OnTurnStarted;
        public event EventHandler<TurnEventArgs> OnTurnEnded;
        public event EventHandler<GameEndEventArgs> OnGameEnded;

        public GameState State => _gameState;

        public GameController()
        {
            _moveValidator = new MoveValidator();
            _legalMoveGenerator = new LegalMoveGenerator();
            _bridgeValidator = new BridgeRuleValidator();
            _winDetector = new WinDetector();
            _random = new Random();
        }

        /// <summary>
        /// Initialize a new game
        /// </summary>
        public void NewGame(PlayerInfo white, PlayerInfo black)
        {
            _gameState = new GameState
            {
                WhitePlayer = white,
                BlackPlayer = black,
                Board = BoardState.InitialPosition(),
                Status = GameStatus.InProgress,
                CurrentTurn = PlayerColor.White,
                IsFirstTurn = true,
                TurnNumber = 1
            };
        }

        /// <summary>
        /// Roll dice for current turn
        /// </summary>
        public int[] RollDice()
        {
            _gameState.DiceRoll[0] = _random.Next(1, 7);
            _gameState.DiceRoll[1] = _random.Next(1, 7);
            _gameState.DiceUsed[0] = false;
            _gameState.DiceUsed[1] = false;
            _gameState.HeadMovedThisTurn = false;

            OnTurnStarted?.Invoke(this, new TurnEventArgs
            {
                Player = _gameState.CurrentTurn,
                DiceRoll = _gameState.DiceRoll
            });

            return _gameState.DiceRoll;
        }

        /// <summary>
        /// Roll dice with server-provided seed (for multiplayer)
        /// </summary>
        public int[] RollDice(int seed)
        {
            var seededRandom = new Random(seed);
            _gameState.DiceRoll[0] = seededRandom.Next(1, 7);
            _gameState.DiceRoll[1] = seededRandom.Next(1, 7);
            _gameState.DiceUsed[0] = false;
            _gameState.DiceUsed[1] = false;
            _gameState.HeadMovedThisTurn = false;

            OnTurnStarted?.Invoke(this, new TurnEventArgs
            {
                Player = _gameState.CurrentTurn,
                DiceRoll = _gameState.DiceRoll
            });

            return _gameState.DiceRoll;
        }

        /// <summary>
        /// Attempt to make a move
        /// </summary>
        public bool TryMove(int fromPoint, int toPoint, int dieValue)
        {
            // Create move record
            var move = new Move(
                _gameState.TurnNumber,
                _gameState.GetCurrentPlayer().UserId,
                (int[])_gameState.DiceRoll.Clone(),
                fromPoint,
                toPoint,
                dieValue
            );

            // Validate move
            var validation = _moveValidator.ValidateMove(_gameState, fromPoint, toPoint, dieValue);
            if (!validation.IsValid)
            {
                OnMoveRejected?.Invoke(this, new MoveEventArgs
                {
                    Move = move,
                    IsValid = false,
                    ErrorMessage = validation.ErrorMessage
                });
                return false;
            }

            // Check bridge rule
            var bridgeValidation = _bridgeValidator.ValidateMove(_gameState.Board, move, _gameState.CurrentTurn);
            if (!bridgeValidation.IsValid)
            {
                OnMoveRejected?.Invoke(this, new MoveEventArgs
                {
                    Move = move,
                    IsValid = false,
                    ErrorMessage = bridgeValidation.ErrorMessage
                });
                return false;
            }

            // Execute move
            MoveExecutor.Execute(_gameState, move);

            OnMoveMade?.Invoke(this, new MoveEventArgs
            {
                Move = move,
                IsValid = true
            });

            // Check for win
            var result = _winDetector.CheckWin(_gameState);
            if (result != null)
            {
                EndGame(result);
            }

            return true;
        }

        /// <summary>
        /// Get all legal moves for current player
        /// </summary>
        public List<(int from, int to, int die)> GetLegalMoves()
        {
            return _legalMoveGenerator.GetLegalMoves(_gameState);
        }

        /// <summary>
        /// Get legal destination points for a specific source point
        /// </summary>
        public List<int> GetLegalDestinations(int fromPoint)
        {
            var legalMoves = GetLegalMoves();
            var destinations = new List<int>();

            foreach (var move in legalMoves)
            {
                if (move.from == fromPoint && !destinations.Contains(move.to))
                {
                    destinations.Add(move.to);
                }
            }

            return destinations;
        }

        /// <summary>
        /// Try to move a checker (simplified API for UI)
        /// </summary>
        public bool TryMoveChecker(int fromPoint, int toPoint)
        {
            // Determine which die value to use based on the distance
            var legalMoves = GetLegalMoves();
            
            foreach (var move in legalMoves)
            {
                if (move.from == fromPoint && move.to == toPoint)
                {
                    return TryMove(fromPoint, toPoint, move.die);
                }
            }

            return false;
        }

        /// <summary>
        /// Reset game to initial state
        /// </summary>
        public void ResetGame()
        {
            if (_gameState != null)
            {
                _gameState.Board = BoardState.InitialPosition();
                _gameState.CurrentTurn = PlayerColor.White;
                _gameState.TurnNumber = 1;
                _gameState.HeadMovedThisTurn = false;
                _gameState.IsFirstTurn = true;
                _gameState.MoveHistory.Clear();
            }
        }

        /// <summary>
        /// Current player
        /// </summary>
        public PlayerColor CurrentPlayer => _gameState?.CurrentTurn ?? PlayerColor.White;

        /// <summary>
        /// End current turn and switch to other player
        /// </summary>
        public void EndTurn()
        {
            // After first turn, clear the flag
            if (_gameState.IsFirstTurn)
            {
                _gameState.IsFirstTurn = false;
            }

            // Switch player
            _gameState.CurrentTurn = _gameState.CurrentTurn == PlayerColor.White
                ? PlayerColor.Black
                : PlayerColor.White;

            _gameState.TurnNumber++;
            _gameState.HeadMovedThisTurn = false;

            OnTurnEnded?.Invoke(this, new TurnEventArgs
            {
                Player = _gameState.CurrentTurn,
                DiceRoll = null
            });
        }

        /// <summary>
        /// Check if current turn is complete (all dice used or no moves)
        /// </summary>
        public bool IsTurnComplete()
        {
            var remaining = _gameState.GetRemainingDice();
            if (remaining.Count == 0) return true;

            var legalMoves = GetLegalMoves();
            return legalMoves.Count == 0;
        }

        /// <summary>
        /// End the game with a result
        /// </summary>
        private void EndGame(GameResult result)
        {
            _gameState.Result = result;
            _gameState.Status = GameStatus.Completed;

            OnGameEnded?.Invoke(this, new GameEndEventArgs
            {
                Result = result
            });
        }

        /// <summary>
        /// Forfeit the game (current player loses)
        /// </summary>
        public void Forfeit()
        {
            var winner = _gameState.CurrentTurn == PlayerColor.White
                ? PlayerColor.Black
                : PlayerColor.White;

            EndGame(new GameResult(winner, WinType.Normal));
        }
    }
}
