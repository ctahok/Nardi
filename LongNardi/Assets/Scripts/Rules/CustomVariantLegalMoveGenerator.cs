using System.Collections.Generic;
using System.Linq;
using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// CUSTOM VARIANT: Legal Move Generator with Skip-Intermediate Rule
    /// 
    /// This is a house rule variation that allows moving the total of both dice
    /// WITHOUT checking intermediate landing points.
    /// 
    /// Traditional Rule (NOT this):
    /// - Roll 3:5, move 8 total
    /// - Must check point at distance 3 AND point at distance 5
    /// - All intermediate points must be open
    /// 
    /// CUSTOM VARIANT (THIS):
    /// - Roll 3:5, move 8 total  
    /// - Only check destination at distance 8
    /// - Skip checking intermediates (points 3 and 5)
    /// - Makes game more casual and accessible
    /// </summary>
    public class CustomVariantLegalMoveGenerator
    {
        private readonly MoveValidator _validator;
        
        public CustomVariantLegalMoveGenerator()
        {
            _validator = new MoveValidator();
        }
        
        /// <summary>
        /// Get all legal moves including custom variant moves
        /// </summary>
        public List<CustomMove> GetLegalMoves(GameState gameState)
        {
            var moves = new List<CustomMove>();
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            // Get available dice
            var availableDice = GetAvailableDice(gameState);
            
            if (availableDice.Count == 0)
                return moves;
            
            // Case 1: Single die moves
            foreach (var die in availableDice)
            {
                moves.AddRange(GetSingleDieMoves(gameState, die));
            }
            
            // Case 2: CUSTOM VARIANT - Total of both dice (skip intermediates)
            if (availableDice.Count >= 2)
            {
                int totalDistance = availableDice[0].Value + availableDice[1].Value;
                moves.AddRange(GetTotalMoveSkippingIntermediates(gameState, totalDistance));
            }
            
            // Handle doubles (4 moves of same value)
            if (availableDice.Count == 4) // Doubles
            {
                int dieValue = availableDice[0].Value;
                
                // Also allow 2x distance (using 2 dice)
                moves.AddRange(GetTotalMoveSkippingIntermediates(gameState, dieValue * 2));
                
                // Also allow 3x distance (using 3 dice)
                moves.AddRange(GetTotalMoveSkippingIntermediates(gameState, dieValue * 3));
                
                // Also allow 4x distance (using all 4 dice)
                moves.AddRange(GetTotalMoveSkippingIntermediates(gameState, dieValue * 4));
            }
            
            return moves.Distinct().ToList();
        }
        
        /// <summary>
        /// Get moves for a single die value
        /// </summary>
        private List<CustomMove> GetSingleDieMoves(GameState gameState, DieMove die)
        {
            var moves = new List<CustomMove>();
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            for (int from = 1; from <= 24; from++)
            {
                if (board.GetCheckerCount(from, player) > 0)
                {
                    int to = CalculateDestination(from, die.Value, player);
                    
                    if (IsValidSingleMove(gameState, from, to, die.Value))
                    {
                        moves.Add(new CustomMove
                        {
                            FromPoint = from,
                            ToPoint = to,
                            DieValue = die.Value,
                            DieIndex = die.Index,
                            MoveType = MoveType.SingleDie,
                            Description = $"{from} → {to} (die {die.Value})"
                        });
                    }
                }
            }
            
            return moves;
        }
        
        /// <summary>
        /// CUSTOM VARIANT: Get moves using total distance, skipping intermediate checks
        /// </summary>
        private List<CustomMove> GetTotalMoveSkippingIntermediates(GameState gameState, int totalDistance)
        {
            var moves = new List<CustomMove>();
            var player = gameState.CurrentTurn;
            var board = gameState.Board;
            
            for (int from = 1; from <= 24; from++)
            {
                if (board.GetCheckerCount(from, player) > 0)
                {
                    int to = CalculateDestination(from, totalDistance, player);
                    
                    // CUSTOM: Only check destination, skip intermediates
                    if (IsValidDestinationOnly(gameState, from, to, totalDistance))
                    {
                        moves.Add(new CustomMove
                        {
                            FromPoint = from,
                            ToPoint = to,
                            DieValue = totalDistance,
                            DieIndex = -1, // Indicates using multiple dice
                            MoveType = MoveType.TotalSkipIntermediate,
                            Description = $"{from} → {to} (total {totalDistance}, skip intermediates)"
                        });
                    }
                }
            }
            
            return moves;
        }
        
        /// <summary>
        /// Validate single die move (normal rules)
        /// </summary>
        private bool IsValidSingleMove(GameState gameState, int from, int to, int dieValue)
        {
            var player = gameState.CurrentTurn;
            
            // Must have checker at source
            if (gameState.Board.GetCheckerCount(from, player) <= 0)
                return false;
            
            // Head rule check
            if (IsHeadMove(from, player))
            {
                if (!CanMoveFromHead(gameState))
                    return false;
            }
            
            // Check destination blocked (ANY opponent checker blocks)
            if (to >= 1 && to <= 24)
            {
                var opponent = player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
                if (gameState.Board.GetCheckerCount(to, opponent) >= 1)
                    return false;
            }
            
            // Check if distance matches
            int expectedDest = CalculateDestination(from, dieValue, player);
            if (to != expectedDest)
                return false;
            
            return true;
        }
        
        /// <summary>
        /// CUSTOM: Only check destination point (skip intermediates)
        /// </summary>
        private bool IsValidDestinationOnly(GameState gameState, int from, int to, int totalDistance)
        {
            var player = gameState.CurrentTurn;
            
            // Must have checker at source
            if (gameState.Board.GetCheckerCount(from, player) <= 0)
                return false;
            
            // Head rule - but only count as one head move even for total
            if (IsHeadMove(from, player))
            {
                if (!CanMoveFromHead(gameState))
                    return false;
            }
            
            // CUSTOM: Only check destination point, NOT intermediates
            if (to >= 1 && to <= 24)
            {
                var opponent = player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
                // Any opponent checker blocks destination
                if (gameState.Board.GetCheckerCount(to, opponent) >= 1)
                    return false;
            }
            else if (to == 0)
            {
                // Bearing off - check home quadrant rules
                if (!CanBearOffTotal(gameState, from, totalDistance, player))
                    return false;
            }
            
            // Check if destination matches expected
            int expectedDest = CalculateDestination(from, totalDistance, player);
            if (to != expectedDest)
                return false;
            
            return true;
        }
        
        /// <summary>
        /// Check if can bear off with total distance
        /// </summary>
        private bool CanBearOffTotal(GameState gameState, int from, int totalDistance, PlayerColor player)
        {
            // Must be in home quadrant
            if (from > 6) return false;
            
            // Check all checkers are home
            for (int i = 7; i <= 24; i++)
            {
                if (gameState.Board.GetCheckerCount(i, player) > 0)
                    return false;
            }
            
            // For total moves, more lenient bearing off
            // Can bear off if within range
            if (from <= totalDistance)
                return true;
            
            return false;
        }
        
        /// <summary>
        /// Calculate destination point
        /// </summary>
        private int CalculateDestination(int from, int distance, PlayerColor player)
        {
            int dest = from - distance;
            if (dest <= 0) return 0; // Bear off
            return dest;
        }
        
        /// <summary>
        /// Check if moving from head position
        /// </summary>
        private bool IsHeadMove(int from, PlayerColor player)
        {
            return (player == PlayerColor.White && from == 24) ||
                   (player == PlayerColor.Black && from == 12);
        }
        
        /// <summary>
        /// Check if can move from head
        /// </summary>
        private bool CanMoveFromHead(GameState gameState)
        {
            // Simplified - check head rule logic
            if (!gameState.HeadMovedThisTurn)
                return true;
            
            // First turn exception
            if (gameState.IsFirstTurn && 
                gameState.DiceRoll[0] == gameState.DiceRoll[1] &&
                (gameState.DiceRoll[0] == 6 || gameState.DiceRoll[0] == 4 || gameState.DiceRoll[0] == 3))
            {
                return true; // Can move second checker
            }
            
            return false;
        }
        
        /// <summary>
        /// Get available dice
        /// </summary>
        private List<DieMove> GetAvailableDice(GameState gameState)
        {
            var dice = new List<DieMove>();
            
            if (!gameState.DiceUsed[0])
                dice.Add(new DieMove { Value = gameState.DiceRoll[0], Index = 0 });
            
            if (!gameState.DiceUsed[1])
                dice.Add(new DieMove { Value = gameState.DiceRoll[1], Index = 1 });
            
            // Doubles = 4 moves
            if (gameState.DiceRoll[0] == gameState.DiceRoll[1] && dice.Count == 2)
            {
                dice.Add(new DieMove { Value = gameState.DiceRoll[0], Index = 0 });
                dice.Add(new DieMove { Value = gameState.DiceRoll[1], Index = 1 });
            }
            
            return dice;
        }
        
        /// <summary>
        /// Check if any legal moves available
        /// </summary>
        public bool HasLegalMoves(GameState gameState)
        {
            return GetLegalMoves(gameState).Count > 0;
        }
    }
    
    /// <summary>
    /// Custom move with variant type
    /// </summary>
    public class CustomMove
    {
        public int FromPoint { get; set; }
        public int ToPoint { get; set; }
        public int DieValue { get; set; }
        public int DieIndex { get; set; }
        public MoveType MoveType { get; set; }
        public string Description { get; set; }
        
        public bool IsTotalMove => MoveType == MoveType.TotalSkipIntermediate;
    }
    
    public enum MoveType
    {
        SingleDie,              // Normal single die move
        TotalSkipIntermediate   // CUSTOM: Total of dice, skipping intermediate points
    }
}