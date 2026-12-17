using Xunit;

namespace focal.Tests
{
    public class Method_id_165Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRowWinReturnsMarkedWinner() { var board = new string[] { "X", "X", "X", null, "O", null, "O", null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[1]); Assert.Equal("X!", board[2]); }
[Fact] public void TestSecondRowWinWithFirstRowNullReturnsWinner() { var board = new string[] { null, null, null, "O", "O", "O", null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); }
[Fact] public void TestFirstColumnWinReturnsMarkedWinner() { var board = new string[] { "X", "O", null, "X", "O", null, "X", null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[3]); Assert.Equal("X!", board[6]); }
[Fact] public void TestSecondColumnWinWithFirstColumnNullReturnsWinner() { var board = new string[] { null, "O", null, "X", "O", null, null, "O", "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); }
[Fact] public void TestMainDiagonalWinReturnsMarkedWinner() { var board = new string[] { "X", "O", null, "O", "X", null, null, null, "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[0]); Assert.Equal("X!", board[4]); Assert.Equal("X!", board[8]); }
[Fact] public void TestAntiDiagonalWinReturnsMarkedWinner() { var board = new string[] { "O", null, "X", null, "X", "O", "X", null, "O" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal("X!", board[2]); Assert.Equal("X!", board[4]); Assert.Equal("X!", board[6]); }
[Fact] public void TestDrawBoardReturnsNull() { var board = new string[] { "X", "O", "X", "X", "O", "O", "O", "X", "X" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestEmptyBoardReturnsNull() { var board = new string[] { null, null, null, null, null, null, null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestTwoByTwoBoardRowWin() { var board = new string[] { "X", "X", null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); }

    }
}
