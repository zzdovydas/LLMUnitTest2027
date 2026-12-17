using Xunit;

namespace focal.Tests
{
    public class Method_id_165Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestWinningRowMarksAndReturnsRow() { var board = new[] { "X", "X", "X", null, "O", null, null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(new[] { "X!", "X!", "X!", null, "O", null, null, null, null }, board); }
[Fact] public void TestRowsSkipNullAndContinueAfterMismatch() { var board = new[] { null, "X", "X", "O", "X", "X", null, null, null }; var result = Method_id_165.WhoWins(board); Assert.Null(result); Assert.Equal(new[] { null, "X", "X", "O", "X", "X", null, null, null }, board); }
[Fact] public void TestWinningColumnMarksAndReturnsColumn() { var board = new[] { "X", "O", null, "X", "O", null, "X", null, "O" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(new[] { "X!", "O", null, "X!", "O", null, "X!", null, "O" }, board); }
[Fact] public void TestColumnsHandleNullAndMismatchesWithoutWinner() { var board = new[] { null, "X", "O", null, "X", "O", null, "X", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); Assert.Equal(new[] { null, "X", "O", null, "X", "O", null, "X", "O" }, board); }
[Fact] public void TestWinningMainDiagonalMarksAndReturnsDiagonal() { var board = new[] { "X", "O", null, "O", "X", null, null, null, "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(new[] { "X!", "O", null, "O", "X!", null, null, null, "X!" }, board); }
[Fact] public void TestMainDiagonalMismatchFallsThroughToOtherDiagonal() { var board = new[] { "X", "O", "O", "O", "O", "X", "X", "X", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); Assert.Equal(new[] { "X", "O", "O", "O", "O", "X", "X", "X", "O" }, board); }
[Fact] public void TestWinningAntiDiagonalMarksAndReturnsDiagonal() { var board = new[] { "O", "X", "X", "O", "X", "O", "X", "O", "O" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(new[] { "O", "X!", "X", "O", "X!", "O", "X", "O", "O!" }, board); }
[Fact] public void TestAntiDiagonalMismatchReturnsNull() { var board = new[] { "X", "O", "O", "O", "X", "X", "O", "X", "O" }; var result = Method_id_165.WhoWins(board); Assert.Null(result); Assert.Equal(new[] { "X", "O", "O", "O", "X", "X", "O", "X", "O" }, board); }
[Fact] public void TestSingleNullCellReturnsNull() { var board = new string[] { null }; var result = Method_id_165.WhoWins(board); Assert.Null(result); Assert.Equal(new string[] { null }, board); }
[Fact] public void TestSingleMarkedCellReturnsMarkedValue() { var board = new[] { "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(new[] { "X!" }, board); }
[Fact] public void TestNonSquareLengthUsesTruncatedDimension() { var board = new[] { "X", "O", "X", "X", "O", "X", "X" }; var result = Method_id_165.WhoWins(board); Assert.Equal("X!", result); Assert.Equal(new[] { "X!", "O", "X", "X!", "O", "X", "X" }, board); }
[Fact] public void TestNullBoardThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_165.WhoWins(null)); }

    }
}
