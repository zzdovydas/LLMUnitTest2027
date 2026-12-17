using Xunit;

namespace focal.Tests
{
    public class Method_id_164Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDrawBoardTwoByTwoOutputsGrid() { var board = new string[] { "X", "O", "O", "X" }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_164.DrawBoard(board); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.Contains(" X | O ", output); Assert.Contains(" O | X ", output); Assert.Contains("---|---", output); }
[Fact] public void TestDrawBoardNullCellsRenderedAsSpace() { var board = new string[] { null, null, null, null }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_164.DrawBoard(board); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.Contains("    |   ", output); Assert.Contains("---|---", output); }
[Fact] public void TestDrawBoardMultiCharacterCellUsesFirstCharacter() { var board = new string[] { "XY", "O", "O", "X" }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_164.DrawBoard(board); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.Contains(" X | O ", output); Assert.DoesNotContain("XY", output); }
[Fact] public void TestDrawBoardSingleCellHasNoSeparators() { var board = new string[] { "X" }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_164.DrawBoard(board); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.Contains(" X ", output); Assert.DoesNotContain("---", output); Assert.DoesNotContain("|", output); }
[Fact] public void TestDrawBoardThreeByThreeOutputsTwoSeparatorRows() { var board = new string[] { "X", "O", "X", "O", "X", "O", "X", "O", "X" }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_164.DrawBoard(board); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); var separatorCount = output.Split(new string[] { "---|---|---" }, StringSplitOptions.None).Length - 1; Assert.Equal(2, separatorCount); }
[Fact] public void TestDrawBoardEmptyArrayWritesOnlyBlankLines() { var board = new string[0]; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_164.DrawBoard(board); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.Equal(2, output.Split(new string[] { Environment.NewLine }, StringSplitOptions.None).Length - 1); Assert.DoesNotContain("|", output); }
[Fact] public void TestDrawBoardEmptyStringCellThrowsIndexOutOfRangeException() { var board = new string[] { "", "O", "O", "X" }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Assert.Throws<IndexOutOfRangeException>(() => Method_id_164.DrawBoard(board)); } finally { Console.SetOut(originalOut); } }

    }
}
