using Xunit;

namespace focal.Tests
{
    public class Method_id_165Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRowWinReturnsWinnerWithIndicators() { string[] board = {"X", "X", "X", null, null, null, null, null, null}; string[] expected = {"X!", "X!", "X!", null, null, null, null, null, null}; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(expected, board); }
[Fact] public void TestColumnWinReturnsWinnerWithIndicators() { string[] board = {"O", null, null, "O", null, null, "O", null, null}; string[] expected = {"O!", null, null, "O!", null, null, "O!", null, null}; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal(expected, board); }
[Fact] public void TestTopLeftBottomRightDiagonalWinReturnsWinnerWithIndicators() { string[] board = {"X", null, null, null, "X", null, null, null, "X"}; string[] expected = {"X!", null, null, null, "X!", null, null, null, "X!"}; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(expected, board); }
[Fact] public void TestTopRightBottomLeftDiagonalWinReturnsWinnerWithIndicators() { string[] board = {null, null, "O", null, "O", null, "O", null, null}; string[] expected = {null, null, "O!", null, "O!", null, "O!", null, null}; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal(expected, board); }
[Fact] public void TestNoWinnerReturnsNull() { string[] board = {"X", "O", "X", "O", "X", "O", "O", "X", "O"}; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestFirstWinPriorityRowOverColumn() { string[] board = {"X", "X", "X", "X", null, null, "X", null, null}; string[] expectedRowWin = {"X!", "X!", "X!", "X", null, null, "X", null, null}; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(expectedRowWin, board); }
[Fact] public void TestDifferentSymbolsNoWinReturnsNull() { string[] board = {"X", "O", "X", "O", "X", "O", "O", "X", "O"}; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestNullEntriesInRowDontWin() { string[] board = {null, null, null, null, null, null, null, null, null}; var result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestNullInColumnDoesNotAffectOtherWins() { string[] board = {null, null, "O", null, "O", null, "O", null, null}; string[] expected = {null, null, "O!", null, "O!", null, "O!", null, null}; var result = Method_id_165.WhoWins(board); Assert.Equal("O!", result); Assert.Equal(expected, board); }
[Fact] public void TestThreeByThreeCustomSymbolsWin() { string[] board = {"A", "A", "A", null, null, null, null, null, null}; string[] expected = {"A!", "A!", "A!", null, null, null, null, null, null}; var result = Method_id_165.WhoWins(board); Assert.Equal("A!", result); Assert.Equal(expected, board); }

    }
}
