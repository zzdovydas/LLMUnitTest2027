using Xunit;

namespace focal.Tests
{
    public class Method_id_165Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRowWinFirstRow() { var board = new string[] { "X", "X", "X", "O", "O", null, null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[1]); Assert.Equal("X!", board[2]); }
[Fact] public void TestRowWinSecondRow() { var board = new string[] { "X", "O", "X", "O", "O", "O", null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal("O!", board[3]); Assert.Equal("O!", board[4]); Assert.Equal("O!", board[5]); }
[Fact] public void TestRowWinThirdRow() { var board = new string[] { "X", "O", "X", "O", "X", "O", "X", "X", "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[6]); Assert.Equal("X!", board[7]); Assert.Equal("X!", board[8]); }
[Fact] public void TestColumnWinFirstColumn() { var board = new string[] { "X", "O", null, "X", "O", null, "X", null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[3]); Assert.Equal("X!", board[6]); }
[Fact] public void TestColumnWinSecondColumn() { var board = new string[] { "X", "O", null, "X", "O", null, null, "O", null }; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal("O!", board[1]); Assert.Equal("O!", board[4]); Assert.Equal("O!", board[7]); }
[Fact] public void TestColumnWinThirdColumn() { var board = new string[] { "X", "O", "X", "O", "X", "X", null, null, "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[2]); Assert.Equal("X!", board[5]); Assert.Equal("X!", board[8]); }
[Fact] public void TestDiagonalWinTopLeftToBottomRight() { var board = new string[] { "X", "O", null, "O", "X", null, null, null, "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[4]); Assert.Equal("X!", board[8]); }
[Fact] public void TestDiagonalWinTopRightToBottomLeft() { var board = new string[] { "X", "O", "O", "X", "O", "X", "O", null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal("O!", board[2]); Assert.Equal("O!", board[4]); Assert.Equal("O!", board[6]); }
[Fact] public void TestNoWinnerReturnsNull() { var board = new string[] { "X", "O", "X", "O", "X", "O", "O", "X", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestEmptyBoardReturnsNull() { var board = new string[] { null, null, null, null, null, null, null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestRowWithNullAtStartReturnsNull() { var board = new string[] { null, "X", "X", "O", "O", null, null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestColumnWithNullAtStartReturnsNull() { var board = new string[] { null, "O", "X", "X", "O", "X", "O", "O", "X" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestDiagonalTopLeftWithNullReturnsNull() { var board = new string[] { null, "O", "X", "O", "X", "X", "X", "O", "X" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestDiagonalTopRightWithNullReturnsNull() { var board = new string[] { "X", "O", null, "O", "X", "X", "X", "O", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestRowNotAllSameReturnsNull() { var board = new string[] { "X", "O", "X", "O", "O", null, null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestColumnNotAllSameReturnsNull() { var board = new string[] { "X", "O", "X", "O", "O", "X", "X", "X", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestDiagonalTopLeftNotAllSameReturnsNull() { var board = new string[] { "X", "O", "X", "O", "O", "X", "X", "O", "X" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestDiagonalTopRightNotAllSameReturnsNull() { var board = new string[] { "X", "O", "O", "X", "X", "X", "X", "O", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestSingleCellBoard() { var board = new string[] { "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); }
[Fact] public void TestTwoByTwoBoardRowWin() { var board = new string[] { "X", "X", "O", "O" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[1]); }
[Fact] public void TestTwoByTwoBoardColumnWin() { var board = new string[] { "O", "X", "O", "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal("O!", board[0]); Assert.Equal("O!", board[2]); }
[Fact] public void TestTwoByTwoBoardDiagonalWin() { var board = new string[] { "X", "O", "O", "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[3]); }

    }
}
