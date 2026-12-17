using Xunit;

namespace focal.Tests
{
    public class Method_id_164Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DrawBoardEmptyBoard() { string[] board = new string[0]; string expectedOutput = "\n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }
[Fact] public void DrawBoardOneByOneBoardSingleChar() { string[] board = new string[] { "X" }; string expectedOutput = "\n   \n X \n   \n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }
[Fact] public void DrawBoardOneByOneBoardNullChar() { string[] board = new string[] { null }; string expectedOutput = "\n   \n   \n   \n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }
[Fact] public void DrawBoardTwoByTwoBoardSingleChars() { string[] board = new string[] { "1", "2", "3", "4" }; string expectedOutput = "\n   |   \n 1 | 2 \n   |   \n---|---\n   |   \n 3 | 4 \n   |   \n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }
[Fact] public void DrawBoardTwoByTwoBoardWithMultiCharAndNull() { string[] board = new string[] { null, "ABC", "3", "4" }; string expectedOutput = "\n   |   \n   | A \n   |   \n---|---\n   |   \n 3 | 4 \n   |   \n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }
[Fact] public void DrawBoardThreeByThreeBoard() { string[] board = new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9" }; string expectedOutput = "\n   |   |   \n 1 | 2 | 3 \n   |   |   \n---|---|---\n   |   |   \n 4 | 5 | 6 \n   |   |   \n---|---|---\n   |   |   \n 7 | 8 | 9 \n   |   |   \n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }
[Fact] public void DrawBoardNonPerfectSquareLengthBoard() { string[] board = new string[] { "A", "B" }; string expectedOutput = "\n   \n A \n   \n\n"; using (var consoleOutput = new ConsoleOutputCapture()) { Method_id_164.DrawBoard(board); Assert.Equal(expectedOutput, consoleOutput.GetOutput()); } }

    }
}
