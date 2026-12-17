using Xunit;

namespace focal.Tests
{
    public class Method_id_165Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRowWinReturnsWinnerAndMarksBoard() { string[] board = new string[] { "X", "X", "X", "O", "O", null, null, null, null }; string result = Method_id_165.WhoWins(board); Assert.Equal("X", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[1]); Assert.Equal("X!", board[2]); }
[Fact] public void TestColumnWinReturnsWinnerAndMarksBoard() { string[] board = new string[] { "O", "X", null, null, "X", "O", null, "X", null }; string result = Method_id_165.WhoWins(board); Assert.Equal("X", result); Assert.Equal("X!", board[1]); Assert.Equal("X!", board[4]); Assert.Equal("X!", board[7]); }
[Fact] public void TestTopLeftBottomRightDiagonalWinReturnsWinnerAndMarksBoard() { string[] board = new string[] { "O", null, null, null, "O", null, "X", "X", "O" }; string result = Method_id_165.WhoWins(board); Assert.Equal("O", result); Assert.Equal("O!", board[0]); Assert.Equal("O!", board[4]); Assert.Equal("O!", board[8]); }
[Fact] public void TestTopRightBottomLeftDiagonalWinReturnsWinnerAndMarksBoard() { string[] board = new string[] { "X", null, "O", null, "O", null, "O", "X", "X" }; string result = Method_id_165.WhoWins(board); Assert.Equal("O", result); Assert.Equal("O!", board[2]); Assert.Equal("O!", board[4]); Assert.Equal("O!", board[6]); }
[Fact] public void TestNoWinnerReturnsNull() { string[] board = new string[] { "X", "O", "X", "X", "O", "O", "O", "X", "X" }; string result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestEmptyBoardReturnsNull() { string[] board = new string[] { null, null, null, null, null, null, null, null, null }; string result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestSingleCellBoardWin() { string[] board = new string[] { "X" }; string result = Method_id_165.WhoWins(board); Assert.Equal("X", result); Assert.Equal("X!", board[0]); }
[Fact] public void TestMixedNullAndValueNoWinnerReturnsNull() { string[] board = new string[] { "X", null, "X", null, "O", null, "X", null, null }; string result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestWinOnLastRow() { string[] board = new string[] { "O", "X", "O", null, null, null, "X", "X", "X" }; string result = Method_id_165.WhoWins(board); Assert.Equal("X", result); Assert.Equal("X!", board[6]); Assert.Equal("X!", board[7]); Assert.Equal("X!", board[8]); }
[Fact] public void TestWinOnLastColumn() { string[] board = new string[] { "O", "X", "O", null, null, "O", "X", "X", "O" }; string result = Method_id_165.WhoWins(board); Assert.Equal("O", result); Assert.Equal("O!", board[2]); Assert.Equal("O!", board[5]); Assert.Equal("O!", board[8]); }
[Fact] public void TestZeroLengthBoardReturnsNull() { string[] board = new string[0]; string result = Method_id_165.WhoWins(board); Assert.Null(result); }

    }
}
