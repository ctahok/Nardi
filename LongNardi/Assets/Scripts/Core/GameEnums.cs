namespace LongNardi.Core
{
    /// <summary>
    /// Player colors in Long Nardi
    /// </summary>
    public enum PlayerColor
    {
        White,
        Black
    }

    /// <summary>
    /// Current status of a game
    /// </summary>
    public enum GameStatus
    {
        WaitingForPlayers,
        InProgress,
        Completed,
        Abandoned
    }

    /// <summary>
    /// Type of victory achieved
    /// Design Decision: Simplified scoring - Normal (1x), Mars (3x), Oin removed
    /// </summary>
    public enum WinType
    {
        None,
        Normal,  // 1x - opponent has borne off at least 1 checker
        Mars     // 3x - opponent has 0 checkers borne off (increased from 2x per design decision)
    }

    /// <summary>
    /// Game constants for Long Nardi
    /// </summary>
    public static class GameConstants
    {
        // Board configuration
        public const int TOTAL_POINTS = 24;
        public const int CHECKERS_PER_PLAYER = 15;
        
        // Head positions (1-indexed as per traditional notation)
        public const int HEAD_WHITE = 24;  // White starts here
        public const int HEAD_BLACK = 12;  // Black starts here
        
        // Home quadrants (1-indexed)
        public const int HOME_WHITE_START = 1;
        public const int HOME_WHITE_END = 6;
        public const int HOME_BLACK_START = 13;
        public const int HOME_BLACK_END = 18;
        
        // ELO constants
        public const int INITIAL_ELO = 1200;
        public const int K_FACTOR = 32;
        public const float MARS_MULTIPLIER = 1.5f;  // Results in 3x point gain (1.5 * 2)
        
        // Game rules
        public const int MAX_DICE_VALUE = 6;
        public const int DICE_COUNT = 2;
        public const int BRIDGE_LENGTH = 6;  // Cannot block 6 consecutive points
        
        // Timing
        public const float DICE_SETTLE_TIMEOUT = 3.0f;
        public const int TURN_TIME_SECONDS = 60;
        public const int RECONNECT_TIMEOUT_SECONDS = 30;
        
        // Opening doubles that allow 2 head moves
        public static readonly int[] HEAD_EXCEPTION_DOUBLES = { 6, 4, 3 };
    }
}
