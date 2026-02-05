using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LongNardi.Core;
using LongNardi.Rules;
using LongNardi.UI;

namespace LongNardi.Testing
{
    /// <summary>
    /// End-to-end solo game test
    /// Task W7-001: End-to-End Solo Game Test
    /// </summary>
    public class SoloGameTest : MonoBehaviour
    {
        [Header("Test Configuration")]
        [SerializeField] private bool _runOnStart = false;
        [SerializeField] private bool _autoPlayGame = true;
        [SerializeField] private float _moveDelaySeconds = 0.5f;

        [Header("References")]
        [SerializeField] private GameController _gameController;
        [SerializeField] private BoardView _boardView;

        // Test state
        private List<string> _testResults = new List<string>();
        private int _totalTests = 0;
        private int _passedTests = 0;
        private int _failedTests = 0;

        private void Start()
        {
            if (_runOnStart)
            {
                StartCoroutine(RunFullTest());
            }
        }

        /// <summary>
        /// Run complete solo game test suite
        /// </summary>
        public IEnumerator RunFullTest()
        {
            Debug.Log("=== SOLO GAME E2E TEST STARTED ===");
            _testResults.Clear();
            _totalTests = 0;
            _passedTests = 0;
            _failedTests = 0;

            // Test 1: Initialization
            yield return TestInitialization();

            // Test 2: Dice Rolling
            yield return TestDiceRolling();

            // Test 3: Basic Moves
            yield return TestBasicMoves();

            // Test 4: Head Rule
            yield return TestHeadRule();

            // Test 5: Blocking
            yield return TestBlocking();

            // Test 6: Move History
            yield return TestMoveHistory();

            // Test 7: Win Detection
            yield return TestWinDetection();

            // Test 8: AI Opponent
            yield return TestAIOpponent();

            // Print results
            PrintTestResults();

            Debug.Log("=== SOLO GAME E2E TEST COMPLETED ===");
            yield return null;
        }

        #region Test Cases

        /// <summary>
        /// Test 1: Game initialization
        /// </summary>
        private IEnumerator TestInitialization()
        {
            StartTest("Game Initialization");

            // Create players
            var whitePlayer = new PlayerInfo("test_white", "White Player", 1200, PlayerColor.White);
            var blackPlayer = new PlayerInfo("test_black", "Black Player", 1200, PlayerColor.Black);

            // Initialize game
            _gameController.NewGame(whitePlayer, blackPlayer);
            yield return new WaitForSeconds(0.1f);

            // Verify initial state
            AssertNotNull(_gameController.State, "GameState should be initialized");
            AssertEquals(PlayerColor.White, _gameController.State.CurrentTurn, "White should go first");
            AssertEquals(0, _gameController.State.TurnNumber, "Turn number should be 0");

            // Verify board state
            AssertEquals(15, _gameController.State.Board.GetCheckerCount(24, PlayerColor.White), 
                "White should have 15 checkers on point 24");
            AssertEquals(15, _gameController.State.Board.GetCheckerCount(12, PlayerColor.Black), 
                "Black should have 15 checkers on point 12");

            EndTest();
        }

        /// <summary>
        /// Test 2: Dice rolling
        /// </summary>
        private IEnumerator TestDiceRolling()
        {
            StartTest("Dice Rolling");

            // Roll dice
            int[] dice = _gameController.RollDice();
            yield return new WaitForSeconds(0.2f);

            // Verify dice values
            AssertTrue(dice[0] >= 1 && dice[0] <= 6, $"Die 1 should be 1-6, got {dice[0]}");
            AssertTrue(dice[1] >= 1 && dice[1] <= 6, $"Die 2 should be 1-6, got {dice[1]}");

            // Verify dice state
            AssertEquals(dice[0], _gameController.State.DiceRoll[0], "Die 1 should match state");
            AssertEquals(dice[1], _gameController.State.DiceRoll[1], "Die 2 should match state");

            EndTest();
        }

        /// <summary>
        /// Test 3: Basic checker moves
        /// </summary>
        private IEnumerator TestBasicMoves()
        {
            StartTest("Basic Moves");

            // Roll dice
            _gameController.RollDice();
            int dieValue = _gameController.State.DiceRoll[0];

            // Attempt move from head (point 24)
            int fromPoint = 24;
            int toPoint = 24 - dieValue;

            bool moveSuccess = _gameController.TryMove(fromPoint, toPoint, dieValue);
            yield return new WaitForSeconds(_moveDelaySeconds);

            // Verify move
            AssertTrue(moveSuccess, $"Move from {fromPoint} to {toPoint} should succeed");
            AssertEquals(14, _gameController.State.Board.GetCheckerCount(24, PlayerColor.White), 
                "White should have 14 checkers on point 24 after move");
            AssertEquals(1, _gameController.State.Board.GetCheckerCount(toPoint, PlayerColor.White), 
                $"White should have 1 checker on point {toPoint}");

            EndTest();
        }

        /// <summary>
        /// Test 4: Head rule enforcement
        /// </summary>
        private IEnumerator TestHeadRule()
        {
            StartTest("Head Rule");

            // Start new game
            var whitePlayer = new PlayerInfo("test_white", "White", 1200, PlayerColor.White);
            var blackPlayer = new PlayerInfo("test_black", "Black", 1200, PlayerColor.Black);
            _gameController.NewGame(whitePlayer, blackPlayer);

            // Roll non-exception dice (e.g., 5-3)
            _gameController.State.DiceRoll = new int[] { 5, 3 };
            _gameController.State.DiceUsed = new bool[] { false, false };
            _gameController.State.HeadMovedThisTurn = false;

            // First head move - should succeed
            bool firstMove = _gameController.TryMove(24, 19, 5);
            AssertTrue(firstMove, "First head move should succeed");
            AssertTrue(_gameController.State.HeadMovedThisTurn, "HeadMovedThisTurn should be true");

            // Second head move - should fail
            bool secondMove = _gameController.TryMove(24, 21, 3);
            AssertFalse(secondMove, "Second head move should fail (head rule)");

            EndTest();
            yield return null;
        }

        /// <summary>
        /// Test 5: Blocking rules
        /// </summary>
        private IEnumerator TestBlocking()
        {
            StartTest("Blocking");

            // Setup: Place 2 black checkers on point 20
            _gameController.State.Board.SetPoint(20, new Point(PlayerColor.Black, 2));

            // Roll dice
            _gameController.State.DiceRoll = new int[] { 4, 3 };
            _gameController.State.CurrentTurn = PlayerColor.White;

            // Try to land on blocked point
            bool blockedMove = _gameController.TryMove(24, 20, 4);
            AssertFalse(blockedMove, "Move to blocked point should fail");

            // Try to land on point with 1 opponent checker (should succeed - no hitting)
            _gameController.State.Board.SetPoint(21, new Point(PlayerColor.Black, 1));
            bool coexistMove = _gameController.TryMove(24, 21, 3);
            AssertTrue(coexistMove, "Move to point with 1 opponent checker should succeed (no hitting)");

            EndTest();
            yield return null;
        }

        /// <summary>
        /// Test 6: Move history recording
        /// </summary>
        private IEnumerator TestMoveHistory()
        {
            StartTest("Move History");

            int initialHistoryCount = _gameController.State.MoveHistory.Count;

            // Make a move
            _gameController.State.DiceRoll = new int[] { 5, 3 };
            _gameController.State.CurrentTurn = PlayerColor.White;
            _gameController.TryMove(24, 19, 5);

            yield return new WaitForSeconds(0.1f);

            // Verify history
            AssertEquals(initialHistoryCount + 1, _gameController.State.MoveHistory.Count, 
                "Move history should have one more entry");

            Move lastMove = _gameController.State.MoveHistory[_gameController.State.MoveHistory.Count - 1];
            AssertEquals(24, lastMove.FromPoint, "Move should be from point 24");
            AssertEquals(19, lastMove.ToPoint, "Move should be to point 19");
            AssertEquals(5, lastMove.DieUsed, "Die used should be 5");

            EndTest();
        }

        /// <summary>
        /// Test 7: Win detection
        /// </summary>
        private IEnumerator TestWinDetection()
        {
            StartTest("Win Detection");

            // Setup: White bears off all 15 checkers
            _gameController.State.Board = new BoardState();
            _gameController.State.Board.BearOff[PlayerColor.White] = 15;
            _gameController.State.Board.BearOff[PlayerColor.Black] = 5;

            // Check win
            var winDetector = new WinDetector();
            var result = winDetector.CheckWin(_gameController.State);

            // Verify
            AssertNotNull(result, "Win should be detected");
            AssertEquals(PlayerColor.White, result.Winner, "White should win");
            AssertEquals(WinType.Normal, result.WinType, "Should be Normal win");

            // Test Mars
            _gameController.State.Board.BearOff[PlayerColor.Black] = 0;
            result = winDetector.CheckWin(_gameController.State);
            AssertEquals(WinType.Mars, result.WinType, "Should be Mars win");

            EndTest();
            yield return null;
        }

        /// <summary>
        /// Test 8: AI opponent
        /// </summary>
        private IEnumerator TestAIOpponent()
        {
            StartTest("AI Opponent");

            // Create AI player
            var humanPlayer = new PlayerInfo("human", "Human", 1200, PlayerColor.White);
            var aiPlayer = new PlayerInfo("ai", "AI", 1200, PlayerColor.Black);

            _gameController.NewGame(humanPlayer, aiPlayer);

            // Let AI make a move
            _gameController.State.CurrentTurn = PlayerColor.Black;
            _gameController.RollDice();

            // Get legal moves for AI
            var legalMoves = _gameController.GetLegalMoves();
            AssertTrue(legalMoves.Count > 0, "AI should have legal moves");

            // AI makes first legal move
            if (legalMoves.Count > 0)
            {
                var aiMove = legalMoves[0];
                bool success = _gameController.TryMove(aiMove.from, aiMove.to, aiMove.die);
                AssertTrue(success, "AI move should succeed");
            }

            EndTest();
            yield return null;
        }

        #endregion

        #region Test Assertions

        private void StartTest(string testName)
        {
            _totalTests++;
            Debug.Log($"\n--- Test: {testName} ---");
        }

        private void EndTest()
        {
            Debug.Log("--- Test Complete ---");
        }

        private void AssertTrue(bool condition, string message)
        {
            if (condition)
            {
                _passedTests++;
                _testResults.Add($"✓ PASS: {message}");
                Debug.Log($"✓ {message}");
            }
            else
            {
                _failedTests++;
                _testResults.Add($"✗ FAIL: {message}");
                Debug.LogError($"✗ {message}");
            }
        }

        private void AssertFalse(bool condition, string message)
        {
            AssertTrue(!condition, message);
        }

        private void AssertEquals<T>(T expected, T actual, string message)
        {
            bool equal = EqualityComparer<T>.Default.Equals(expected, actual);
            if (equal)
            {
                _passedTests++;
                _testResults.Add($"✓ PASS: {message}");
                Debug.Log($"✓ {message}");
            }
            else
            {
                _failedTests++;
                _testResults.Add($"✗ FAIL: {message} (Expected: {expected}, Actual: {actual})");
                Debug.LogError($"✗ {message} (Expected: {expected}, Actual: {actual})");
            }
        }

        private void AssertNotNull(object obj, string message)
        {
            AssertTrue(obj != null, message);
        }

        #endregion

        #region Results

        private void PrintTestResults()
        {
            Debug.Log("\n========================================");
            Debug.Log("SOLO GAME E2E TEST RESULTS");
            Debug.Log("========================================");
            Debug.Log($"Total Tests: {_totalTests}");
            Debug.Log($"Passed: {_passedTests}");
            Debug.Log($"Failed: {_failedTests}");
            Debug.Log($"Success Rate: {(_passedTests * 100f / _totalTests):F1}%");
            Debug.Log("========================================");

            if (_failedTests == 0)
            {
                Debug.Log("✓ ALL TESTS PASSED!");
            }
            else
            {
                Debug.LogWarning($"✗ {_failedTests} TEST(S) FAILED");
            }

            Debug.Log("\nDetailed Results:");
            foreach (var result in _testResults)
            {
                Debug.Log(result);
            }
        }

        /// <summary>
        /// Get test results as formatted string
        /// </summary>
        public string GetTestReport()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("SOLO GAME E2E TEST REPORT");
            sb.AppendLine("========================");
            sb.AppendLine($"Total Tests: {_totalTests}");
            sb.AppendLine($"Passed: {_passedTests}");
            sb.AppendLine($"Failed: {_failedTests}");
            sb.AppendLine($"Success Rate: {(_passedTests * 100f / _totalTests):F1}%");
            sb.AppendLine();
            sb.AppendLine("Details:");
            foreach (var result in _testResults)
            {
                sb.AppendLine(result);
            }
            return sb.ToString();
        }

        #endregion

        /// <summary>
        /// Manual test trigger from inspector
        /// </summary>
        [ContextMenu("Run Solo Game Test")]
        public void RunTest()
        {
            StartCoroutine(RunFullTest());
        }
    }
}
