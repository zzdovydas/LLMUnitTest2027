using Xunit;

namespace focal.Tests
{
    public class Method_id_164Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyBoardWritesOnlyOuterLines() { var board = System.Array.Empty<string>(); var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); string output = null; try { System.Console.SetOut(writer); Method_id_164.DrawBoard(board); output = writer.ToString(); } finally { System.Console.SetOut(originalOut); } Assert.Equal(System.Environment.NewLine + System.Environment.NewLine, output); }
[Fact] void TestSingleNullCellWritesBlankCell() { var board = new string[] { null }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); string output = null; try { System.Console.SetOut(writer); Method_id_164.DrawBoard(board); output = writer.ToString(); } finally { System.Console.SetOut(originalOut); } Assert.Equal(System.Environment.NewLine + "    \n   \n   " + System.Environment.NewLine + System.Environment.NewLine, output); }
[Fact] void TestTwoByTwoBoardWritesSeparatorsAndCells() { var board = new string[] { "X", "Long", null, "O" }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); string output = null; try { System.Console.SetOut(writer); Method_id_164.DrawBoard(board); output = writer.ToString(); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + "    |   \n X | L \n   |   " + System.Environment.NewLine + " ---|---" + System.Environment.NewLine + "    |   \n   | O \n   |   " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, output); }
[Fact] void TestNonSquareBoardUsesOnlyFirstCompleteRegion() { var board = new string[] { "A", "B", "C" }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); string output = null; try { System.Console.SetOut(writer); Method_id_164.DrawBoard(board); output = writer.ToString(); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + "    \n A \n   " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, output); }
[Fact] void TestNullBoardThrowsNullReferenceException() { string[] board = null; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_164.DrawBoard(board)); Assert.NotNull(exception); }
[Fact] void TestEmptyCellThrowsIndexOutOfRangeException() { var board = new string[] { "" }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.IndexOutOfRangeException exception = null; try { System.Console.SetOut(writer); exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_164.DrawBoard(board)); } finally { System.Console.SetOut(originalOut); } Assert.NotNull(exception); }

    }
}
