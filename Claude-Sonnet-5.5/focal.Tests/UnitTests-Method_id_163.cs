using Xunit;

namespace focal.Tests
{
    public class Method_id_163Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBoardWithNullCellThrowsWhenConsoleInputUnavailable() { var board = new string[] { "X", null, "O", "X", "O", "X", "O", "X", "O" }; Assert.ThrowsAny<Exception>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestBoardWithoutNullCellThrowsWhenConsoleInputUnavailable() { var board = new string[] { "X", "O", "X", "O", "X", "O", "O", "X", "O" }; Assert.ThrowsAny<Exception>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestEmptyBoardThrowsWhenConsoleInputUnavailable() { var board = new string[0]; Assert.ThrowsAny<Exception>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestAllNullBoardThrowsWhenConsoleInputUnavailable() { var board = new string[9]; Assert.ThrowsAny<Exception>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestNullBoardThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_163.GetXOLocation(null)); }
[Fact] public void TestSingleCellNullBoardThrowsWhenConsoleInputUnavailable() { var board = new string[1]; Assert.ThrowsAny<Exception>(() => Method_id_163.GetXOLocation(board)); }

    }
}
