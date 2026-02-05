using System.Collections.Generic;
using System.Linq;
using LongNardi.Core;

namespace LongNardi.Rules
{
    /// <summary>
    /// Complete Legal Move Generator with dependency analysis
    /// 
    /// Key insight: Move order matters!
    /// Example: Roll 2:1
    /// - Move 2 first might block the 1
    /// - Move 1 first might open the 2
    /// System must detect dependencies and enforce correct order
    /// 
    /// Algorithm:
    /// 1. Generate all possible first moves (for both dice)
    /// 2. For each first move, check if it enables the second die
    /// 3. Determine valid sequences
    /// 4. If only one sequence works, enforce it
    /// 5. If both work independently, player chooses
    /// </summary>
    public class CompleteLegalMoveGenerator
    {
        private readonly MoveValidator _validator;
        private readonly HeadRuleValidator _headValidator;
        
        public CompleteLegalMoveGenerator()
        {
            _validator = new MoveValidator();
            _headValidator = new HeadRuleValidator();
        }
        
        /// <summary>
        /// Get all valid move sequences for current dice
        /// Returns sequences in order of preference (forced moves first)
        /// </summary>
        public List<MoveSequence> GetValidMoveSequences(GameState state)
        {
            var sequences = new List<MoveSequence>();
            var availableDice = GetAvailableDice(state);
            
            if (availableDice.Count == 0)
                return sequences;
            
            // Case 1: Only one die available
            if (availableDice.Count == 1)
            {
                var die = availableDice[0];
                var moves = GetValidMovesForDie(state, die);
                
                foreach (var move in moves)
                {
                    sequences.Add(new MoveSequence
                    {
                        FirstMove = move,
                        SecondMove = null,
                        IsComplete = true,
                        Reason = "Only one die available"
                    });
                }
                
                return sequences;
            }
            
            // Case 2: Two dice available - check all permutations
            var die1 = availableDice[0];
            var die2 = availableDice[1];
            
            // Try sequence: Die1 first, then Die2
            var seq1 = TrySequence(state, die1, die2);
            if (seq1 != null)
                sequences.Add(seq1);
            
            // Try sequence: Die2 first, then Die1
            var seq2 = TrySequence(state, die2, die1);
            if (seq2 != null)
                sequences.Add(seq2);
            
            // Remove duplicates (same moves in different order)
            sequences = RemoveDuplicateSequences(sequences);
            
            // Mark forced sequences
            if (sequences.Count == 1)
            {
                sequences[0].IsForced = true;
                sequences[0].Reason = "Only valid sequence";
            }
            else if (sequences.Count > 1)
            {
                // Check if one is clearly better (e.g., allows both moves vs only one)
                MarkPreferredSequences(sequences);
            }
            
            return sequences;
        }
        
        /// <summary>
        /// Try a specific sequence: firstDie, then secondDie
        /// Returns null if sequence is impossible
        /// </summary>
        private MoveSequence TrySequence(GameState state, DieMove firstDie, DieMove secondDie)
        {
            var firstMoves = GetValidMovesForDie(state, firstDie);
            
            foreach (var firstMove in firstMoves)
            {
                // Simulate first move
                var simulatedState = SimulateMove(state, firstMove, firstDie.Index);
                
                // Check if second die can now be played
                var secondMoves = GetValidMovesForDie(simulatedState, secondDie);
                
                if (secondMoves.Count > 0)
                {
                    // Valid sequence found
                    foreach (var secondMove in secondMoves)
                    {
                        return new MoveSequence
                        {
                            FirstMove = firstMove,
                            FirstDieIndex = firstDie.Index,
                            SecondMove = secondMove,
                            SecondDieIndex = secondDie.Index,
                            IsComplete = true,
                            IsPartial = false,
                            Reason = $"Play {firstDie.Value} first, then {secondDie.Value}"
                        };
                    }
                }
                else
                {
                    // Can play first but not second - partial sequence
                    return new MoveSequence
                    {
                        FirstMove = firstMove,
                        FirstDieIndex = firstDie.Index,
                        SecondMove = null,
                        SecondDieIndex = -1,
                        IsComplete = false,
                        IsPartial = true,
                        Reason = $"Can only play {firstDie.Value}, not {secondDie.Value}"
                    };
                }
            }
            
            return null; // No valid first move for this die
        }
        
        /// <summary>
        /// Get all valid moves for a specific die
        /// </summary>
        private List<SingleMove> GetValidMovesForDie(GameState state, DieMove die)
        {
            var moves = new List<SingleMove>();
            var player = state.CurrentTurn;
            var board = state.Board;
            
            for (int fromPoint = 1; fromPoint <= 24; fromPoint++)
            {
                if (board.GetCheckerCount(fromPoint, player) > 0)
                {
                    int toPoint = CalculateDestination(fromPoint, die.Value, player);
                    
                    if (IsValidMove(state, fromPoint, toPoint, die.Value))
                    {
                        moves.Add(new SingleMove
                        {
                            FromPoint = fromPoint,
                            ToPoint = toPoint,
                            DieValue = die.Value,
                            DieIndex = die.Index
                        });
                    }
                }
            }
            
            return moves;
        }
        
        /// <summary>
        /// Check if ANY move is possible with remaining dice
        /// If not, turn should auto-end
        /// </summary>
        public bool HasAnyLegalMove(GameState state)
        {
            var sequences = GetValidMoveSequences(state);
            return sequences.Count > 0 && sequences.Any(s => s.IsComplete || s.IsPartial);
        }
        
        /// <summary>
        /// Get available dice that haven't been used
        /// </summary>
        private List<DieMove> GetAvailableDice(GameState state)
        {
            var dice = new List<DieMove>();
            
            if (!state.DiceUsed[0])
                dice.Add(new DieMove { Value = state.DiceRoll[0], Index = 0 });
            
            if (!state.DiceUsed[1])
                dice.Add(new DieMove { Value = state.DiceRoll[1], Index = 1 });
            
            // Handle doubles (4 moves)
            if (state.DiceRoll[0] == state.DiceRoll[1] && dice.Count == 2)
            {
                // Add two more instances for doubles
                dice.Add(new DieMove { Value = state.DiceRoll[0], Index = 0 });
                dice.Add(new DieMove { Value = state.DiceRoll[1], Index = 1 });
            }
            
            return dice;
        }
        
        /// <summary>
        /// Simulate a move to check what becomes available
        /// </summary>
        private GameState SimulateMove(GameState state, SingleMove move, int dieIndex)
        {
            var clone = state.Clone();
            
            // Execute move on clone
            var player = clone.CurrentTurn;
            clone.Board.RemoveChecker(move.FromPoint, player);
            
            if (move.ToPoint == 0)
                clone.Board.BearOff[player]++;
            else
                clone.Board.AddChecker(move.ToPoint, player);
            
            clone.DiceUsed[dieIndex] = true;
            
            // Check head rule
            if (_headValidator.IsMovingFromHead(move.FromPoint, player))
                clone.HeadMovedThisTurn = true;
            
            return clone;
        }
        
        /// <summary>
        /// Validate a single move
        /// </summary>
        private bool IsValidMove(GameState state, int from, int to, int dieValue)
        {
            var player = state.CurrentTurn;
            
            // Basic validation
            if (from < 1 || from > 24) return false;
            if (state.Board.GetCheckerCount(from, player) <= 0) return false;
            
            // Head rule check
            if (_headValidator.IsMovingFromHead(from, player))
            {
                if (!_headValidator.CanMoveFromHead(from, state))
                    return false;
            }
            
            // Calculate destination
            int destination = CalculateDestination(from, dieValue, player);
            if (to != destination) return false;
            
            // Check bearing off
            if (to == 0)
                return CanBearOff(state, from, dieValue, player);
            
            // Check blocking
            if (to >= 1 && to <= 24)
            {
                var opponent = player == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
                if (state.Board.GetCheckerCount(to, opponent) >= 2)
                    return false;
            }
            
            return true;
        }
        
        /// <summary>
        /// Check if bearing off is valid
        /// </summary>
        private bool CanBearOff(GameState state, int fromPoint, int dieValue, PlayerColor player)
        {
            // Must be in home quadrant
            if (fromPoint > 6) return false;
            
            // Check all checkers are home
            for (int i = 7; i <= 24; i++)
            {
                if (state.Board.GetCheckerCount(i, player) > 0)
                    return false;
            }
            
            // Exact roll
            if (fromPoint == dieValue) return true;
            
            // Higher roll: check no checkers on higher points
            if (fromPoint < dieValue)
            {
                for (int i = fromPoint + 1; i <= 6; i++)
                {
                    if (state.Board.GetCheckerCount(i, player) > 0)
                        return false;
                }
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// Calculate destination point
        /// </summary>
        private int CalculateDestination(int fromPoint, int dieValue, PlayerColor player)
        {
            int dest = fromPoint - dieValue;
            if (dest <= 0) return 0; // Bear off
            return dest;
        }
        
        /// <summary>
        /// Remove duplicate sequences
        /// </summary>
        private List<MoveSequence> RemoveDuplicateSequences(List<MoveSequence> sequences)
        {
            var unique = new List<MoveSequence>();
            
            foreach (var seq in sequences)
            {
                bool isDuplicate = unique.Any(u => 
                    u.FirstMove.FromPoint == seq.FirstMove.FromPoint &&
                    u.FirstMove.ToPoint == seq.FirstMove.ToPoint &&
                    (u.SecondMove?.FromPoint ?? -1) == (seq.SecondMove?.FromPoint ?? -1) &&
                    (u.SecondMove?.ToPoint ?? -1) == (seq.SecondMove?.ToPoint ?? -1));
                
                if (!isDuplicate)
                    unique.Add(seq);
            }
            
            return unique;
        }
        
        /// <summary>
        /// Mark which sequences are preferred
        /// </summary>
        private void MarkPreferredSequences(List<MoveSequence> sequences)
        {
            // Prefer complete sequences over partial
            var complete = sequences.Where(s => s.IsComplete).ToList();
            var partial = sequences.Where(s => s.IsPartial).ToList();
            
            if (complete.Count > 0)
            {
                // Have complete sequences - mark partial as less preferred
                foreach (var seq in partial)
                    seq.IsPreferred = false;
                
                // Among complete, mark all as preferred
                foreach (var seq in complete)
                    seq.IsPreferred = true;
            }
            else
            {
                // Only partial sequences available
                // Prefer the one that uses the higher die first
                int maxDieValue = sequences.Max(s => s.FirstMove.DieValue);
                foreach (var seq in sequences)
                {
                    seq.IsPreferred = seq.FirstMove.DieValue == maxDieValue;
                }
            }
        }
    }
    
    /// <summary>
    /// Represents a die and its index
    /// </summary>
    public class DieMove
    {
        public int Value { get; set; }
        public int Index { get; set; }
    }
    
    /// <summary>
    /// Represents a single checker move
    /// </summary>
    public class SingleMove
    {
        public int FromPoint { get; set; }
        public int ToPoint { get; set; } // 0 = bear off
        public int DieValue { get; set; }
        public int DieIndex { get; set; }
    }
    
    /// <summary>
    /// Represents a sequence of moves (first and optional second)
    /// </summary>
    public class MoveSequence
    {
        public SingleMove FirstMove { get; set; }
        public int FirstDieIndex { get; set; }
        public SingleMove SecondMove { get; set; }
        public int SecondDieIndex { get; set; }
        
        public bool IsComplete { get; set; } // Both dice can be played
        public bool IsPartial { get; set; }  // Only first die can be played
        public bool IsForced { get; set; }   // Only valid sequence
        public bool IsPreferred { get; set; } // Recommended sequence
        
        public string Reason { get; set; }
        
        public bool CanPlayBoth => IsComplete && SecondMove != null;
        public bool CanPlayOnlyFirst => IsPartial || SecondMove == null;
    }
}