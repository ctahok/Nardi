using System;
using System.Collections.Generic;

namespace LongNardi.Core
{
    /// <summary>
    /// Player information for a match
    /// </summary>
    [Serializable]
    public class PlayerInfo
    {
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public int EloAtStart { get; set; }
        public PlayerColor Color { get; set; }

        public PlayerInfo() { }

        public PlayerInfo(string userId, string displayName, int elo, PlayerColor color)
        {
            UserId = userId;
            DisplayName = displayName;
            EloAtStart = elo;
            Color = color;
        }
    }

    /// <summary>
    /// Complete game state for Long Nardi
    /// </summary>
    [Serializable]
    public class GameState
    {
        public string MatchId { get; set; }
        public DateTime CreatedAt { get; set; }
        public GameStatus Status { get; set; }
        
        public PlayerInfo WhitePlayer { get; set; }
        public PlayerInfo BlackPlayer { get; set; }
        
        public BoardState Board { get; set; }
        
        public PlayerColor CurrentTurn { get; set; }
        public int[] DiceRoll { get; set; }
        public bool[] DiceUsed { get; set; }
        
        // Head rule tracking - reset each turn
        public bool HeadMovedThisTurn { get; set; }
        
        // Is this the very first turn of the game? (for head rule exception)
        public bool IsFirstTurn { get; set; }
        
        // Move history
        public List<Move> MoveHistory { get; set; }
        
        // Turn counter
        public int TurnNumber { get; set; }
        
        // Result (null if game in progress)
        public GameResult Result { get; set; }

        public GameState()
        {
            MatchId = Guid.NewGuid().ToString();
            CreatedAt = DateTime.UtcNow;
            Status = GameStatus.WaitingForPlayers;
            Board = BoardState.InitialPosition();
            MoveHistory = new List<Move>();
            DiceRoll = new int[2];
            DiceUsed = new bool[2];
            HeadMovedThisTurn = false;
            IsFirstTurn = true;
            TurnNumber = 0;
            CurrentTurn = PlayerColor.White;  // White moves first
        }

        /// <summary>
        /// Get the player info for the current turn
        /// </summary>
        public PlayerInfo GetCurrentPlayer()
        {
            return CurrentTurn == PlayerColor.White ? WhitePlayer : BlackPlayer;
        }

        /// <summary>
        /// Get the player info for the opponent
        /// </summary>
        public PlayerInfo GetOpponent()
        {
            return CurrentTurn == PlayerColor.White ? BlackPlayer : WhitePlayer;
        }

        /// <summary>
        /// Get head position for current player
        /// </summary>
        public int GetHeadPosition(PlayerColor color)
        {
            return color == PlayerColor.White 
                ? GameConstants.HEAD_WHITE 
                : GameConstants.HEAD_BLACK;
        }

        /// <summary>
        /// Check if current dice roll qualifies for head rule exception
        /// (First turn with doubles 6-6, 4-4, or 3-3)
        /// </summary>
        public bool HasHeadRuleException()
        {
            if (!IsFirstTurn) return false;
            if (DiceRoll[0] != DiceRoll[1]) return false;
            
            foreach (var exceptDouble in GameConstants.HEAD_EXCEPTION_DOUBLES)
            {
                if (DiceRoll[0] == exceptDouble) return true;
            }
            return false;
        }

        /// <summary>
        /// Get number of moves available this turn (2 normally, 4 for doubles)
        /// </summary>
        public int GetTotalMoves()
        {
            return DiceRoll[0] == DiceRoll[1] ? 4 : 2;
        }

        /// <summary>
        /// Get remaining dice values that haven't been used
        /// </summary>
        public List<int> GetRemainingDice()
        {
            var remaining = new List<int>();
            
            if (DiceRoll[0] == DiceRoll[1])
            {
                // Doubles - count how many of the 4 moves remain
                int used = (DiceUsed[0] ? 1 : 0) + (DiceUsed[1] ? 1 : 0);
                int movesLeft = 4 - used; // Simplified - track separately in real impl
                for (int i = 0; i < movesLeft && i < 4; i++)
                    remaining.Add(DiceRoll[0]);
            }
            else
            {
                if (!DiceUsed[0]) remaining.Add(DiceRoll[0]);
                if (!DiceUsed[1]) remaining.Add(DiceRoll[1]);
            }
            
            return remaining;
        }

        /// <summary>
        /// Create JSON representation matching PRD schema
        /// </summary>
        public string ToJson()
        {
            // Simplified - use Unity's JsonUtility in production
            return $@"{{
                ""matchId"": ""{MatchId}"",
                ""createdAt"": ""{CreatedAt:O}"",
                ""status"": ""{Status}"",
                ""currentTurn"": ""{CurrentTurn}"",
                ""diceRoll"": [{DiceRoll[0]}, {DiceRoll[1]}],
                ""headMovedThisTurn"": {HeadMovedThisTurn.ToString().ToLower()},
                ""turnNumber"": {TurnNumber}
            }}";
        }
    }

    /// <summary>
    /// Result of a completed game
    /// </summary>
    [Serializable]
    public class GameResult
    {
        public PlayerColor Winner { get; set; }
        public WinType WinType { get; set; }
        public int Points { get; set; }
        public DateTime CompletedAt { get; set; }

        public GameResult(PlayerColor winner, WinType winType)
        {
            Winner = winner;
            WinType = winType;
            Points = winType switch
            {
                WinType.Normal => 1,
                WinType.Mars => 2,
                WinType.Oin => 3,
                _ => 0
            };
            CompletedAt = DateTime.UtcNow;
        }
    }
}
