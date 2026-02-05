using System;
using System.Collections.Generic;
using System.Linq;

namespace LongNardi.Core
{
    /// <summary>
    /// Represents a single point on the board
    /// </summary>
    [Serializable]
    public class Point
    {
        public PlayerColor? Occupant { get; set; }
        public int Count { get; set; }

        public Point()
        {
            Occupant = null;
            Count = 0;
        }

        public Point(PlayerColor? occupant, int count)
        {
            Occupant = occupant;
            Count = count;
        }

        public bool IsEmpty => Count == 0;
        /// <summary>
        /// Check if point is blocked for a player
        /// CORRECTED: Any opponent checker (1+) blocks the point (not 2+)
        /// </summary>
        public bool IsBlocked(PlayerColor byPlayer) => Occupant.HasValue && Occupant.Value != byPlayer && Count >= 1;

        public Point Clone()
        {
            return new Point(Occupant, Count);
        }
    }

    /// <summary>
    /// Complete board state for Long Nardi
    /// Points are 0-indexed internally (0-23), but game uses 1-indexed (1-24)
    /// </summary>
    [Serializable]
    public class BoardState
    {
        private Point[] _points;
        
        // Bar should always be 0 in Long Nardi (no hitting)
        public Dictionary<PlayerColor, int> Bar { get; private set; }
        
        // Checkers that have been borne off
        public Dictionary<PlayerColor, int> BearOff { get; private set; }

        public BoardState()
        {
            _points = new Point[GameConstants.TOTAL_POINTS];
            for (int i = 0; i < GameConstants.TOTAL_POINTS; i++)
            {
                _points[i] = new Point();
            }
            
            Bar = new Dictionary<PlayerColor, int>
            {
                { PlayerColor.White, 0 },
                { PlayerColor.Black, 0 }
            };
            
            BearOff = new Dictionary<PlayerColor, int>
            {
                { PlayerColor.White, 0 },
                { PlayerColor.Black, 0 }
            };
        }

        /// <summary>
        /// Get point by 1-indexed position (1-24)
        /// </summary>
        public Point GetPoint(int position)
        {
            ValidatePosition(position);
            return _points[position - 1];
        }

        /// <summary>
        /// Set point by 1-indexed position (1-24)
        /// </summary>
        public void SetPoint(int position, Point point)
        {
            ValidatePosition(position);
            _points[position - 1] = point;
        }

        /// <summary>
        /// Get count of checkers at position for a specific color
        /// </summary>
        public int GetCheckerCount(int position, PlayerColor color)
        {
            var point = GetPoint(position);
            if (point.Occupant == color)
                return point.Count;
            return 0;
        }

        /// <summary>
        /// Check if a point is blocked for a player
        /// </summary>
        public bool IsPointBlocked(int position, PlayerColor byPlayer)
        {
            return GetPoint(position).IsBlocked(byPlayer);
        }

        /// <summary>
        /// Get all positions with checkers for a player
        /// </summary>
        public IEnumerable<int> GetPlayerPositions(PlayerColor player)
        {
            for (int i = 1; i <= GameConstants.TOTAL_POINTS; i++)
            {
                var point = GetPoint(i);
                if (point.Occupant == player && point.Count > 0)
                    yield return i;
            }
        }

        /// <summary>
        /// Check if all checkers are in home quadrant (ready to bear off)
        /// </summary>
        public bool AllCheckersInHome(PlayerColor player)
        {
            int checkersInHome = 0;
            int homeStart, homeEnd;
            
            if (player == PlayerColor.White)
            {
                homeStart = GameConstants.HOME_WHITE_START;
                homeEnd = GameConstants.HOME_WHITE_END;
            }
            else
            {
                homeStart = GameConstants.HOME_BLACK_START;
                homeEnd = GameConstants.HOME_BLACK_END;
            }

            // Count checkers in home
            for (int i = homeStart; i <= homeEnd; i++)
            {
                checkersInHome += GetCheckerCount(i, player);
            }
            
            // Add borne off checkers
            checkersInHome += BearOff[player];
            
            return checkersInHome == GameConstants.CHECKERS_PER_PLAYER;
        }

        /// <summary>
        /// Create initial board position for Long Nardi
        /// White: 15 checkers on point 24 (Head)
        /// Black: 15 checkers on point 12 (Head)
        /// </summary>
        public static BoardState InitialPosition()
        {
            var state = new BoardState();
            
            // White starts with all checkers on point 24
            state.SetPoint(GameConstants.HEAD_WHITE, 
                new Point(PlayerColor.White, GameConstants.CHECKERS_PER_PLAYER));
            
            // Black starts with all checkers on point 12
            state.SetPoint(GameConstants.HEAD_BLACK, 
                new Point(PlayerColor.Black, GameConstants.CHECKERS_PER_PLAYER));
            
            return state;
        }

        /// <summary>
        /// Create a deep copy of the board state
        /// </summary>
        public BoardState Clone()
        {
            var clone = new BoardState();
            
            for (int i = 1; i <= GameConstants.TOTAL_POINTS; i++)
            {
                clone.SetPoint(i, GetPoint(i).Clone());
            }
            
            clone.Bar[PlayerColor.White] = Bar[PlayerColor.White];
            clone.Bar[PlayerColor.Black] = Bar[PlayerColor.Black];
            clone.BearOff[PlayerColor.White] = BearOff[PlayerColor.White];
            clone.BearOff[PlayerColor.Black] = BearOff[PlayerColor.Black];
            
            return clone;
        }

        private void ValidatePosition(int position)
        {
            if (position < 1 || position > GameConstants.TOTAL_POINTS)
                throw new ArgumentOutOfRangeException(nameof(position), 
                    $"Position must be between 1 and {GameConstants.TOTAL_POINTS}");
        }
    }
}
