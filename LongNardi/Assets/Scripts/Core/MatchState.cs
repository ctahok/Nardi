using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LongNardi.Core
{
    /// <summary>
    /// Match State Manager - Best of 3 Games with Progressive Scoring
    /// 
    /// Scoring System:
    /// - Game 1 win: 1 point
    /// - Game 2 win (consecutive): 2 points  
    /// - Game 3 win (consecutive): 3 points (MARS)
    /// - Maximum: 6 points (3-0 sweep)
    /// 
    /// MARS Types:
    /// - Normal MARS: Win game 3, opponent has ≥1 borne off
    /// - In-House MARS: Win game 3, opponent has 0 borne off (perfect game)
    /// 
    /// Match ends after 3 games, player with most points wins
    /// </summary>
    public class MatchState
    {
        public string MatchId { get; set; }
        public PlayerInfo WhitePlayer { get; set; }
        public PlayerInfo BlackPlayer { get; set; }
        
        // Match progress
        public int CurrentGameNumber { get; set; } // 1, 2, or 3
        public List<GameResult> GameHistory { get; set; }
        
        // Scoring
        public int WhiteMatchScore { get; set; }
        public int BlackMatchScore { get; set; }
        
        // Streak tracking (consecutive wins within match)
        public int WhiteConsecutiveWins { get; set; }
        public int BlackConsecutiveWins { get; set; }
        
        // Match status
        public MatchStatus Status { get; set; }
        public PlayerColor? MatchWinner { get; set; }
        public MarsType? MarsResult { get; set; }
        
        // Events
        public event Action<PlayerColor, int> OnGameWin; // Player, points awarded
        public event Action<PlayerColor, MarsType> OnMars; // Player, Mars type
        public event Action<PlayerColor> OnMatchWin; // Match winner
        
        public MatchState()
        {
            GameHistory = new List<GameResult>();
            CurrentGameNumber = 1;
            Status = MatchStatus.InProgress;
        }
        
        /// <summary>
        /// Record a game win and calculate match score
        /// </summary>
        public void RecordGameWin(PlayerColor winner, WinType winType, int opponentBearOff)
        {
            // Calculate points based on consecutive wins
            int pointsAwarded;
            bool isMars = false;
            MarsType? marsType = null;
            
            if (winner == PlayerColor.White)
            {
                WhiteConsecutiveWins++;
                BlackConsecutiveWins = 0; // Reset opponent streak
                
                pointsAwarded = CalculatePoints(WhiteConsecutiveWins);
                WhiteMatchScore += pointsAwarded;
                
                // Check for Mars (3rd consecutive win)
                if (WhiteConsecutiveWins == 3)
                {
                    isMars = true;
                    marsType = (opponentBearOff == 0) ? MarsType.InHouseMars : MarsType.NormalMars;
                    MarsResult = marsType;
                    OnMars?.Invoke(winner, marsType.Value);
                }
            }
            else // Black wins
            {
                BlackConsecutiveWins++;
                WhiteConsecutiveWins = 0; // Reset opponent streak
                
                pointsAwarded = CalculatePoints(BlackConsecutiveWins);
                BlackMatchScore += pointsAwarded;
                
                // Check for Mars (3rd consecutive win)
                if (BlackConsecutiveWins == 3)
                {
                    isMars = true;
                    marsType = (opponentBearOff == 0) ? MarsType.InHouseMars : MarsType.NormalMars;
                    MarsResult = marsType;
                    OnMars?.Invoke(winner, marsType.Value);
                }
            }
            
            // Record game result
            var result = new GameResult(winner, winType)
            {
                GameNumber = CurrentGameNumber,
                PointsAwarded = pointsAwarded,
                IsMars = isMars,
                MarsType = marsType,
                OpponentBearOff = opponentBearOff
            };
            GameHistory.Add(result);
            
            OnGameWin?.Invoke(winner, pointsAwarded);
            
            // Advance game number
            CurrentGameNumber++;
            
            // Check if match is complete
            if (CurrentGameNumber > 3 || IsMatchDecided())
            {
                EndMatch();
            }
        }
        
        /// <summary>
        /// Calculate points based on consecutive win number
        /// 1st win: 1 point, 2nd win: 2 points, 3rd win: 3 points
        /// </summary>
        private int CalculatePoints(int consecutiveWins)
        {
            return consecutiveWins; // 1, 2, or 3
        }
        
        /// <summary>
        /// Check if match winner is already decided before game 3
        /// </summary>
        private bool IsMatchDecided()
        {
            // After 2 games, if one player has 2 wins (3+ points), they can't be caught
            if (CurrentGameNumber == 3) // After completing game 2
            {
                if (WhiteConsecutiveWins == 2 && BlackMatchScore == 0)
                    return true; // White has 3 points, Black has 0, max Black can get is 3 (tie)
                if (BlackConsecutiveWins == 2 && WhiteMatchScore == 0)
                    return true; // Black has 3 points, White has 0
            }
            
            // Actually in best-of-3, we play all 3 games for scoring purposes
            // Match is decided after game 3
            return false;
        }
        
        /// <summary>
        /// End the match and determine winner
        /// </summary>
        private void EndMatch()
        {
            Status = MatchStatus.Completed;
            
            if (WhiteMatchScore > BlackMatchScore)
            {
                MatchWinner = PlayerColor.White;
            }
            else if (BlackMatchScore > WhiteMatchScore)
            {
                MatchWinner = PlayerColor.Black;
            }
            else
            {
                // Tie - rare but possible (e.g., alternating wins: 1+0 vs 0+1 after 2 games, both get 3 in game 3)
                MatchWinner = null; // Draw
            }
            
            OnMatchWin?.Invoke(MatchWinner ?? PlayerColor.White); // Default to white on draw for now
        }
        
        /// <summary>
        /// Get current match score display
        /// </summary>
        public string GetMatchScoreDisplay()
        {
            return $"{WhitePlayer.DisplayName}: {WhiteMatchScore} - {BlackPlayer.DisplayName}: {BlackMatchScore}";
        }
        
        /// <summary>
        /// Get streak display for UI
        /// </summary>
        public string GetStreakDisplay(PlayerColor player)
        {
            int streak = (player == PlayerColor.White) ? WhiteConsecutiveWins : BlackConsecutiveWins;
            if (streak == 0) return "";
            if (streak == 1) return "●";
            if (streak == 2) return "●● (Mars opportunity!)";
            return "●●● MARS!";
        }
        
        /// <summary>
        /// Reset for new match
        /// </summary>
        public void ResetMatch()
        {
            CurrentGameNumber = 1;
            WhiteMatchScore = 0;
            BlackMatchScore = 0;
            WhiteConsecutiveWins = 0;
            BlackConsecutiveWins = 0;
            GameHistory.Clear();
            Status = MatchStatus.InProgress;
            MatchWinner = null;
            MarsResult = null;
        }
    }
    
    /// <summary>
    /// Extended Game Result with match information
    /// </summary>
    public class GameResult
    {
        public PlayerColor Winner { get; set; }
        public WinType WinType { get; set; }
        public int GameNumber { get; set; }
        public int PointsAwarded { get; set; }
        public bool IsMars { get; set; }
        public MarsType? MarsType { get; set; }
        public int OpponentBearOff { get; set; }
        
        public GameResult(PlayerColor winner, WinType type)
        {
            Winner = winner;
            WinType = type;
        }
    }
    
    public enum MatchStatus
    {
        InProgress,
        Completed
    }
    
    public enum MarsType
    {
        NormalMars,    // 3rd consecutive win, opponent has ≥1 borne off
        InHouseMars    // 3rd consecutive win, opponent has 0 borne off
    }
}