using Xunit;

namespace focal.Tests
{
    public class Method_id_165Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestWhoWinsReturnsNullForBoardWithNoWinner() { string[] board = new string[] { "X", "O", "X", "O", "X", "O", "O", "X", "O" }; string result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestWhoWinsReturnsNullForFullBoardNoWinner() { string[] board = new string[] { "X", "O", "X", "O", "X", "X", "O", "X", "O" }; string result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestWhoWinsReturnsNullWhenAllPotentialWinningLinesStartWithNull() { string[] board = new string[] { null, "O", "X", null, "X", "O", null, "O", "X" }; string result = Method_id_165.WhoWins(board); Assert.Null(result); }
[Fact] public void TestWhoWinsThrowsNullReferenceExceptionForNullBoard() { string[] board = null; Assert.Throws<NullReferenceException>(() => Method_id_165.WhoWins(board)); }

    }
}
