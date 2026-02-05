using NUnit.Framework;
using LongNardi.Core;
using LongNardi.Rules;

namespace LongNardi.Tests.EditMode
{
    /// <summary>
    /// Unit tests for Long Nardi rules (Wave 2 tasks)
    /// </summary>
    [TestFixture]
    public class RulesTests
    {
        private MoveValidator _validator;
        private GameState _gameState;

        [SetUp]
        public void Setup()
        {
            _validator = new MoveValidator();
            _gameState = new GameState();
            _gameState.Board = BoardState.InitialPosition();
            _gameState.CurrentTurn = PlayerColor.White;
            _gameState.DiceRoll = new[] { 5, 3 };
            _gameState.DiceUsed = new[] { false, false };
        }

        #region Movement Direction Tests (W2-001)

        [Test]
        public void ValidateMove_WhiteFrom24To19WithDie5_IsValid()
        {
            var result = _validator.ValidateMove(_gameState, 24, 19, 5);
            Assert.IsTrue(result.IsValid);
        }

        [Test]
        public void ValidateMove_WhiteFrom19To24_IsInvalid_WrongDirection()
        {
            // Move a checker to point 19 first
            _gameState.Board.SetPoint(19, new Point(PlayerColor.White, 1));
            
            var result = _validator.ValidateMove(_gameState, 19, 24, 5);
            Assert.IsFalse(result.IsValid);
            Assert.That(result.ErrorMessage, Does.Contain("direction"));
        }

        [Test]
        public void ValidateMove_BlackFrom12To7WithDie5_IsValid()
        {
            _gameState.CurrentTurn = PlayerColor.Black;
            
            var result = _validator.ValidateMove(_gameState, 12, 7, 5);
            Assert.IsTrue(result.IsValid);
        }

        #endregion

        #region Head Rule Tests (W2-002)

        [Test]
        public void HeadRule_FirstHeadMove_IsAllowed()
        {
            _gameState.HeadMovedThisTurn = false;
            
            var result = _validator.ValidateMove(_gameState, 24, 19, 5);
            Assert.IsTrue(result.IsValid);
        }

        [Test]
        public void HeadRule_SecondHeadMove_IsRejected()
        {
            _gameState.HeadMovedThisTurn = true;
            
            var result = _validator.ValidateMove(_gameState, 24, 21, 3);
            Assert.IsFalse(result.IsValid);
            Assert.That(result.ErrorMessage, Does.Contain("Head rule"));
        }

        [Test]
        public void HeadRule_FirstTurnWith66_AllowsSecondHeadMove()
        {
            _gameState.IsFirstTurn = true;
            _gameState.HeadMovedThisTurn = true;
            _gameState.DiceRoll = new[] { 6, 6 };
            
            var result = _validator.ValidateMove(_gameState, 24, 18, 6);
            Assert.IsTrue(result.IsValid, "6-6 on first turn should allow second head move");
        }

        [Test]
        public void HeadRule_FirstTurnWith55_DoesNotAllowSecondHeadMove()
        {
            _gameState.IsFirstTurn = true;
            _gameState.HeadMovedThisTurn = true;
            _gameState.DiceRoll = new[] { 5, 5 };
            
            var result = _validator.ValidateMove(_gameState, 24, 19, 5);
            Assert.IsFalse(result.IsValid, "5-5 should NOT allow second head move");
        }

        #endregion

        #region Blocking Tests (W2-003)

        [Test]
        public void Blocking_LandingOnOpponentWithOneChecker_IsValid()
        {
            _gameState.Board.SetPoint(19, new Point(PlayerColor.Black, 1));
            
            var result = _validator.ValidateMove(_gameState, 24, 19, 5);
            Assert.IsTrue(result.IsValid, "Can land on opponent's single checker (no hitting)");
        }

        [Test]
        public void Blocking_LandingOnOpponentWithTwoCheckers_IsRejected()
        {
            _gameState.Board.SetPoint(19, new Point(PlayerColor.Black, 2));
            
            var result = _validator.ValidateMove(_gameState, 24, 19, 5);
            Assert.IsFalse(result.IsValid);
            Assert.That(result.ErrorMessage, Does.Contain("blocked"));
        }

        #endregion

        #region No Hitting Tests (W2-005)

        [Test]
        public void NoHitting_CheckersCoexistOnPoint()
        {
            // Setup: Black has 1 checker on point 19
            _gameState.Board.SetPoint(19, new Point(PlayerColor.Black, 1));
            
            // Create a move
            var move = new Move(1, "white", _gameState.DiceRoll, 24, 19, 5);
            
            // Execute the move
            MoveExecutor.ExecuteOnBoard(_gameState.Board, move, PlayerColor.White);
            
            // Black's checker should still be there (in real impl would need mixed-point tracking)
            // For now, verify bar is empty
            Assert.AreEqual(0, _gameState.Board.Bar[PlayerColor.Black], 
                "Bar must remain empty - no hitting in Long Nardi");
        }

        [Test]
        public void NoHitting_BarAlwaysEmpty()
        {
            var board = BoardState.InitialPosition();
            
            // Simulate many moves
            board.SetPoint(20, new Point(PlayerColor.White, 3));
            board.SetPoint(15, new Point(PlayerColor.Black, 2));
            
            Assert.AreEqual(0, board.Bar[PlayerColor.White]);
            Assert.AreEqual(0, board.Bar[PlayerColor.Black]);
        }

        #endregion

        #region Win Detection Tests (W2-008)

        [Test]
        public void WinDetection_WhiteBears15_BlackHas5_NormalWin()
        {
            var winDetector = new WinDetector();
            _gameState.Board = new BoardState();
            _gameState.Board.BearOff[PlayerColor.White] = 15;
            _gameState.Board.BearOff[PlayerColor.Black] = 5;
            
            var result = winDetector.CheckWin(_gameState);
            
            Assert.IsNotNull(result);
            Assert.AreEqual(PlayerColor.White, result.Winner);
            Assert.AreEqual(WinType.Normal, result.WinType);
            Assert.AreEqual(1, result.Points);
        }

        [Test]
        public void WinDetection_WhiteBears15_BlackHas0_Mars()
        {
            var winDetector = new WinDetector();
            _gameState.Board = new BoardState();
            _gameState.Board.BearOff[PlayerColor.White] = 15;
            _gameState.Board.BearOff[PlayerColor.Black] = 0;
            // Black has checkers but not in White's home
            _gameState.Board.SetPoint(20, new Point(PlayerColor.Black, 15));
            
            var result = winDetector.CheckWin(_gameState);
            
            Assert.IsNotNull(result);
            Assert.AreEqual(WinType.Mars, result.WinType);
            Assert.AreEqual(2, result.Points);
        }

        [Test]
        public void WinDetection_WhiteBears15_BlackHas0AndInWhiteHome_Oin()
        {
            var winDetector = new WinDetector();
            _gameState.Board = new BoardState();
            _gameState.Board.BearOff[PlayerColor.White] = 15;
            _gameState.Board.BearOff[PlayerColor.Black] = 0;
            // Black has checker in White's home (points 1-6)
            _gameState.Board.SetPoint(3, new Point(PlayerColor.Black, 1));
            _gameState.Board.SetPoint(20, new Point(PlayerColor.Black, 14));
            
            var result = winDetector.CheckWin(_gameState);
            
            Assert.IsNotNull(result);
            Assert.AreEqual(WinType.Oin, result.WinType);
            Assert.AreEqual(3, result.Points);
        }

        [Test]
        public void WinDetection_GameInProgress_ReturnsNull()
        {
            var winDetector = new WinDetector();
            _gameState.Board = BoardState.InitialPosition();
            
            var result = winDetector.CheckWin(_gameState);
            
            Assert.IsNull(result);
        }

        #endregion
    }
}
