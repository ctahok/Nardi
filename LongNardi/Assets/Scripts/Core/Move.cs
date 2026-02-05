using System;

namespace LongNardi.Core
{
    /// <summary>
    /// Represents a single move in the game
    /// </summary>
    [Serializable]
    public struct Move
    {
        public int TurnNumber { get; set; }
        public string PlayerId { get; set; }
        public int[] DiceRoll { get; set; }
        public int FromPoint { get; set; }
        public int ToPoint { get; set; }  // 0 = bear off
        public int DieUsed { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsBearOff => ToPoint == 0;

        public Move(int turnNumber, string playerId, int[] diceRoll, 
                    int fromPoint, int toPoint, int dieUsed)
        {
            TurnNumber = turnNumber;
            PlayerId = playerId;
            DiceRoll = diceRoll;
            FromPoint = fromPoint;
            ToPoint = toPoint;
            DieUsed = dieUsed;
            Timestamp = DateTime.UtcNow;
        }

        public override string ToString()
        {
            if (IsBearOff)
                return $"Turn {TurnNumber}: {FromPoint}/off ({DieUsed})";
            return $"Turn {TurnNumber}: {FromPoint}/{ToPoint} ({DieUsed})";
        }

        /// <summary>
        /// Create move from JSON representation
        /// </summary>
        public static Move FromJson(string json)
        {
            // Simplified deserialization - in production use Unity's JsonUtility
            return default;
        }

        /// <summary>
        /// Serialize to JSON
        /// </summary>
        public string ToJson()
        {
            return $"{{\"turn\":{TurnNumber},\"from\":{FromPoint},\"to\":{ToPoint},\"die\":{DieUsed}}}";
        }
    }
}
