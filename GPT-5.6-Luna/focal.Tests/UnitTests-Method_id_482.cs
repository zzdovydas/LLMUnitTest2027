using Xunit;

namespace focal.Tests
{
    public class Method_id_482Tests
    {
        // Generated tests will be inserted below.
        [Fact] void PrintGridWritesCellsInRowOrder() { var sut = new Method_id_482(); var grid = new string[2, 3] { { "a", "b", "c" }, { "1", "2", "3" } }; var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { sut.PrintGrid(grid); var expected = System.Environment.NewLine + "a b c " + System.Environment.NewLine + "1 2 3 " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }
[Fact] void PrintGridHandlesGridWithNoRows() { var sut = new Method_id_482(); var grid = new string[0, 0]; var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { sut.PrintGrid(grid); var expected = System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }
[Fact] void PrintGridHandlesRowsWithNoColumns() { var sut = new Method_id_482(); var grid = new string[2, 0]; var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { sut.PrintGrid(grid); var expected = System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }
[Fact] void PrintGridWritesNullAndEmptyCells() { var sut = new Method_id_482(); var grid = new string[1, 3] { { null, "", "x y" } }; var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { sut.PrintGrid(grid); var expected = System.Environment.NewLine + "  x y " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }
[Fact] void PrintGridThrowsForNullGrid() { var sut = new Method_id_482(); var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { Assert.Throws<System.NullReferenceException>(() => sut.PrintGrid(null)); Assert.Equal(System.Environment.NewLine, writer.ToString()); } finally { System.Console.SetOut(originalOutput); writer.Dispose(); } }

    }
}
