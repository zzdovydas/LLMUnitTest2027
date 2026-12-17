using Xunit;

namespace focal.Tests
{
    public class Method_id_163Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetXOLocationWithPerfectSquareBoardFindsNullAtFirstPosition() { var board = new string[] { null, "X", "O", "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(0, result); }
[Fact] public void TestGetXOLocationWithNullInMiddlePosition() { var board = new string[] { "X", "O", null, "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(2, result); }
[Fact] public void TestGetXOLocationNavigateLeftAndSelectNull() { var board = new string[] { "X", null, "O", "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.LeftArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(1, result); }
[Fact] public void TestGetXOLocationNavigateRightAndSelectNull() { var board = new string[] { null, "X", null, "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.RightArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(2, result); }
[Fact] public void TestGetXOLocationNavigateUpAndSelectNull() { var board = new string[] { "X", "O", "X", "O", null, "X", "O", "X", "O" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.UpArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(4, result); }
[Fact] public void TestGetXOLocationNavigateDownAndSelectNull() { var board = new string[] { null, "O", "X", "O", "X", "X", "O", "X", "O" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.DownArrow, ConsoleKey.DownArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(0, result); }
[Fact] public void TestGetXOLocationWithSpacebarKey() { var board = new string[] { null, "X", "O", "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.Spacebar }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(0, result); }
[Fact] public void TestGetXOLocationNavigateLeftAtBoundary() { var board = new string[] { null, "X", "O", "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.LeftArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(0, result); }
[Fact] public void TestGetXOLocationNavigateRightAtBoundary() { var board = new string[] { "X", null, "O", "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.RightArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(1, result); }
[Fact] public void TestGetXOLocationNavigateUpAtBoundary() { var board = new string[] { null, "O", "X", "O" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.UpArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(0, result); }
[Fact] public void TestGetXOLocationNavigateDownAtBoundary() { var board = new string[] { "X", "O", null, "O" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.DownArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(2, result); }
[Fact] public void TestGetXOLocationWithNonNullCellIgnoresEnter() { var board = new string[] { "X", null, "O", "X" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.Enter, ConsoleKey.RightArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(1, result); }
[Fact] public void TestGetXOLocationWith9ElementBoard() { var board = new string[] { "X", "O", "X", "O", null, "X", "O", "X", "O" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(4, result); }
[Fact] public void TestGetXOLocationWithComplexNavigation() { var board = new string[] { "X", "O", "X", "O", "X", null, "O", "X", "O" }; var mockConsole = new MockConsoleInput(new[] { ConsoleKey.RightArrow, ConsoleKey.DownArrow, ConsoleKey.Enter }); int result = Method_id_163.GetXOLocation(board); Assert.Equal(5, result); }

    }
}
