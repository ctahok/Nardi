using NUnit.Framework;
using LongNardi.Core;

namespace LongNardi.Tests.EditMode
{
    /// <summary>
    /// Unit tests for BoardState (Task W1-004)
    /// </summary>
    [TestFixture]
    public class BoardStateTests
    {
        [Test]
        public void InitialPosition_WhiteHas15CheckersOnPoint24()
        {
            var board = BoardState.InitialPosition();
            
            Assert.AreEqual(15, board.GetCheckerCount(24, PlayerColor.White));
            Assert.AreEqual(PlayerColor.White, board.GetPoint(24).Occupant);
        }

        [Test]
        public void InitialPosition_BlackHas15CheckersOnPoint12()
        {
            var board = BoardState.InitialPosition();
            
            Assert.AreEqual(15, board.GetCheckerCount(12, PlayerColor.Black));
            Assert.AreEqual(PlayerColor.Black, board.GetPoint(12).Occupant);
        }

        [Test]
        public void InitialPosition_AllOtherPointsEmpty()
        {
            var board = BoardState.InitialPosition();
            
            for (int i = 1; i <= 24; i++)
            {
                if (i != 12 && i != 24)
                {
                    Assert.IsTrue(board.GetPoint(i).IsEmpty, $"Point {i} should be empty");
                }
            }
        }

        [Test]
        public void InitialPosition_BarIsEmpty()
        {
            var board = BoardState.InitialPosition();
            
            Assert.AreEqual(0, board.Bar[PlayerColor.White]);
            Assert.AreEqual(0, board.Bar[PlayerColor.Black]);
        }

        [Test]
        public void InitialPosition_BearOffIsEmpty()
        {
            var board = BoardState.InitialPosition();
            
            Assert.AreEqual(0, board.BearOff[PlayerColor.White]);
            Assert.AreEqual(0, board.BearOff[PlayerColor.Black]);
        }

        [Test]
        public void Clone_CreatesIndependentCopy()
        {
            var original = BoardState.InitialPosition();
            var clone = original.Clone();
            
            // Modify clone
            clone.GetPoint(24).Count = 10;
            
            // Original should be unchanged
            Assert.AreEqual(15, original.GetPoint(24).Count);
            Assert.AreEqual(10, clone.GetPoint(24).Count);
        }

        [Test]
        public void AllCheckersInHome_White_InitialPosition_ReturnsFalse()
        {
            var board = BoardState.InitialPosition();
            
            Assert.IsFalse(board.AllCheckersInHome(PlayerColor.White));
        }

        [Test]
        public void AllCheckersInHome_White_AllInHome_ReturnsTrue()
        {
            var board = new BoardState();
            board.SetPoint(1, new Point(PlayerColor.White, 5));
            board.SetPoint(2, new Point(PlayerColor.White, 5));
            board.SetPoint(3, new Point(PlayerColor.White, 5));
            
            Assert.IsTrue(board.AllCheckersInHome(PlayerColor.White));
        }

        [Test]
        public void IsPointBlocked_OpponentWithTwoCheckers_ReturnsTrue()
        {
            var board = new BoardState();
            board.SetPoint(10, new Point(PlayerColor.Black, 2));
            
            Assert.IsTrue(board.IsPointBlocked(10, PlayerColor.White));
        }

        [Test]
        public void IsPointBlocked_OpponentWithOneChecker_ReturnsFalse()
        {
            var board = new BoardState();
            board.SetPoint(10, new Point(PlayerColor.Black, 1));
            
            Assert.IsFalse(board.IsPointBlocked(10, PlayerColor.White));
        }
    }
}
