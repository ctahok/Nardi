using System.Collections.Generic;
using System.Linq;
using LongNardi.Core;
using LongNardi.Rules;
using UnityEngine;

namespace LongNardi.AI
{
    /// <summary>
    /// AI Controller for Long Nardi
    /// Phase 01: Foundation
    /// Task 1.4: AI Opponent
    /// 
    /// Implements 3 difficulty levels:
    /// - Easy: Random legal moves, occasional mistakes
    /// - Medium: Basic strategy, prefers bearing off
    /// - Hard: Lookahead, optimal blocking and timing
    /// </summary>
    public class AIController
    {
        private readonly LegalMoveGenerator _moveGenerator;
        private readonly MoveValidator _validator;
        private readonly System.Random _random;
        
        public DifficultyLevel Difficulty { get; set; }
        
        public AIController(DifficultyLevel difficulty = DifficultyLevel.Medium)
        {
            Difficulty = difficulty;
            _moveGenerator = new LegalMoveGenerator();
            _validator = new MoveValidator();
            _random = new System.Random();
        }
        
        /// <summary>
        /// Get the best move for the AI
        /// </summary>
        public (int from, int to, int die)? GetBestMove(GameState gameState)
        {
            var legalMoves = _moveGenerator.GetLegalMoves(gameState);
            
            if (legalMoves.Count == 0)
                return null;
            
            return Difficulty switch
            {
                DifficultyLevel.Easy => GetEasyMove(legalMoves, gameState),
                DifficultyLevel.Medium => GetMediumMove(legalMoves, gameState),
                DifficultyLevel.Hard => GetHardMove(legalMoves, gameState),
                _ => GetMediumMove(legalMoves, gameState)
            };
        }
        
        /// <summary>
        /// Easy AI: Random moves with occasional suboptimal choices
        /// </summary>
        private (int from, int to, int die) GetEasyMove(List<(int from, int to, int die)> moves, GameState gameState)
        {
            // 30% chance to make a random (possibly suboptimal) move
            if (_random.Next(100) < 30)
            {
                return moves[_random.Next(moves.Count)];
            }
            
            // Otherwise use basic strategy
            return GetBasicStrategicMove(moves, gameState);
        }
        
        /// <summary>
        /// Medium AI: Basic strategy - prefer bearing off, avoid blocked points
        /// </summary>
        private (int from, int to, int die) GetMediumMove(List<(int from, int to, int die)> moves, GameState gameState)
        {
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            // Score each move
            var scoredMoves = moves.Select(move =>
            {
                int score = 0;
                
                // Priority 1: Bear off (highest priority)
                if (move.to == 0)
                {
                    score += 100;
                }
                
                // Priority 2: Move into home quadrant
                bool isInHome = IsInHomeQuadrant(move.to, player);
                bool wasInHome = IsInHomeQuadrant(move.from, player);
                if (isInHome && !wasInHome)
                {
                    score += 50;
                }
                
                // Priority 3: Escape opponent's home (if trapped)
                bool isInOpponentHome = IsInOpponentHomeQuadrant(move.from, player);
                if (isInOpponentHome)
                {
                    score += 30;
                }
                
                // Priority 4: Build blocks (2+ checkers on point)
                int countAfterMove = board.GetCheckerCount(move.to, player) + 1;
                if (countAfterMove >= 2)
                {
                    score += 20;
                }
                
                // Priority 5: Advance furthest checkers
                if (player == PlayerColor.White)
                {
                    // Prefer moving from higher points (closer to bear-off)
                    score += (24 - move.from) / 2;
                }
                else
                {
                    // Black: prefer moving checkers closer to home
                    int effectiveFrom = move.from <= 12 ? move.from : move.from - 12;
                    score += (12 - effectiveFrom) / 2;
                }
                
                return (move, score);
            }).ToList();
            
            // Sort by score descending
            scoredMoves.Sort((a, b) => b.score.CompareTo(a.score));
            
            // Pick from top 3 moves (adds some variety)
            int topCount = Mathf.Min(3, scoredMoves.Count);
            return scoredMoves[_random.Next(topCount)].move;
        }
        
        /// <summary>
        /// Hard AI: Lookahead, optimal blocking and timing
        /// </summary>
        private (int from, int to, int die) GetHardMove(List<(int from, int to, int die)> moves, GameState gameState)
        {
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            // Score each move with deeper analysis
            var scoredMoves = moves.Select(move =>
            {
                int score = 0;
                
                // Simulate the move
                var simulatedBoard = board.Clone();
                var moveObj = new Move(gameState.TurnNumber, player.ToString(), 
                    gameState.DiceRoll, move.from, move.to, move.die);
                MoveExecutor.ExecuteOnBoard(simulatedBoard, moveObj, player);
                
                // Priority 1: Win the game
                if (simulatedBoard.BearOff[player] >= 15)
                {
                    score += 10000;
                }
                
                // Priority 2: Bear off
                if (move.to == 0)
                {
                    score += 1000;
                    
                    // Bonus for bearing off efficiently (using exact roll when possible)
                    if (move.from == move.die)
                    {
                        score += 100;
                    }
                }
                
                // Priority 3: Complete home quadrant
                bool allInHome = simulatedBoard.AreAllCheckersInHome(player);
                if (allInHome)
                {
                    score += 500;
                }
                
                // Priority 4: Build strong blocks (2+ checkers)
                int countAtDest = simulatedBoard.GetCheckerCount(move.to, player);
                if (countAtDest >= 2)
                {
                    score += 100;
                    
                    // Bonus for building primes (consecutive blocked points)
                    int primeLength = CountConsecutiveBlocked(simulatedBoard, move.to, player);
                    score += primeLength * 50;
                }
                
                // Priority 5: Avoid leaving blots (single checkers)
                var sourcePoint = board.GetPoint(move.from);
                if (sourcePoint.Count == 1)
                {
                    // Moving last checker from point - check if it was safe
                    // In Long Nardi, no hitting, so this is less critical
                    score += 10;
                }
                
                // Priority 6: Race efficiency
                score += CalculateRaceEfficiency(simulatedBoard, player);
                
                // Priority 7: Block opponent's progress
                score += EvaluateBlocking(simulatedBoard, player);
                
                return (move, score);
            }).ToList();
            
            // Sort by score descending
            scoredMoves.Sort((a, b) => b.score.CompareTo(a.score));
            
            // Hard AI picks best move (no randomness)
            return scoredMoves[0].move;
        }
        
        /// <summary>
        /// Basic strategic move selection
        /// </summary>
        private (int from, int to, int die) GetBasicStrategicMove(List<(int from, int to, int die)> moves, GameState gameState)
        {
            // Prefer bearing off, then advancing
            var bearOffMoves = moves.Where(m => m.to == 0).ToList();
            if (bearOffMoves.Count > 0)
            {
                return bearOffMoves[_random.Next(bearOffMoves.Count)];
            }
            
            // Otherwise pick move that advances furthest
            var player = gameState.CurrentTurn;
            if (player == PlayerColor.White)
            {
                // Prefer lower from points (closer to 1)
                moves.Sort((a, b) => b.from.CompareTo(a.from));
            }
            else
            {
                // Black: prefer moving checkers toward home
                moves.Sort((a, b) => a.from.CompareTo(b.from));
            }
            
            return moves[0];
        }
        
        /// <summary>
        /// Check if point is in player's home quadrant
        /// </summary>
        private bool IsInHomeQuadrant(int point, PlayerColor player)
        {
            if (point <= 0 || point > 24) return false;
            
            // Both players bear off at point 1 (counter-clockwise)
            // Home quadrant is points 1-6 for both
            return point >= 1 && point <= 6;
        }
        
        /// <summary>
        /// Check if point is in opponent's home quadrant
        /// </summary>
        private bool IsInOpponentHomeQuadrant(int point, PlayerColor player)
        {
            // In Long Nardi, both players move counter-clockwise toward point 1
            // Opponent's "home" is more nuanced, but we can consider:
            // Points where opponent is close to bearing off
            
            if (player == PlayerColor.White)
            {
                // Black bears off after wrapping: 12→1→24→...→13
                // Points 13-18 are dangerous for White (Black's path)
                return point >= 13 && point <= 18;
            }
            else
            {
                // White comes from 24 down to 1
                // Points 19-24 are where White starts
                return point >= 19 && point <= 24;
            }
        }
        
        /// <summary>
        /// Count consecutive blocked points starting from given point
        /// </summary>
        private int CountConsecutiveBlocked(BoardState board, int startPoint, PlayerColor player)
        {
            int count = 0;
            int point = startPoint;
            
            while (point >= 1 && point <= 24 && board.GetCheckerCount(point, player) >= 2)
            {
                count++;
                point--;
            }
            
            return count;
        }
        
        /// <summary>
        /// Calculate race efficiency (pip count)
        /// </summary>
        private int CalculateRaceEfficiency(BoardState board, PlayerColor player)
        {
            int totalPips = 0;
            
            for (int point = 1; point <= 24; point++)
            {
                int count = board.GetCheckerCount(point, player);
                if (count > 0)
                {
                    // Distance to bear-off (point 0)
                    totalPips += point * count;
                }
            }
            
            // Lower pip count is better (closer to winning)
            // Return negative so lower is higher score
            return -totalPips / 10;
        }
        
        /// <summary>
        /// Evaluate how well position blocks opponent
        /// </summary>
        private int EvaluateBlocking(BoardState board, PlayerColor player)
        {
            int score = 0;
            var opponent = player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
            
            // Count blocked points
            for (int point = 1; point <= 24; point++)
            {
                if (board.GetCheckerCount(point, player) >= 2)
                {
                    // This point blocks opponent
                    if (board.GetCheckerCount(point, opponent) > 0)
                    {
                        score += 25; // Blocking opponent's checker
                    }
                }
            }
            
            return score;
        }
        
        /// <summary>
        /// Determine if AI should double (offer double cube)
        /// </summary>
        public bool ShouldOfferDouble(GameState gameState)
        {
            if (Difficulty == DifficultyLevel.Easy)
                return false; // Easy AI doesn't double
            
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            // Count checkers borne off
            int myBorneOff = board.BearOff[player];
            int opponentBorneOff = board.BearOff[player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White];
            
            // Double if significantly ahead
            if (myBorneOff >= 10 && opponentBorneOff <= 5)
            {
                return true;
            }
            
            // Double if all checkers in home
            if (board.AreAllCheckersInHome(player))
            {
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// Determine if AI should accept a double
        /// </summary>
        public bool ShouldAcceptDouble(GameState gameState)
        {
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            int myBorneOff = board.BearOff[player];
            int opponentBorneOff = board.BearOff[player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White];
            
            // Accept if ahead or close
            if (myBorneOff >= opponentBorneOff)
            {
                return true;
            }
            
            // Accept if not too far behind
            if (opponentBorneOff - myBorneOff <= 3)
            {
                return true;
            }
            
            // Drop if too far behind
            return false;
        }
    }
}