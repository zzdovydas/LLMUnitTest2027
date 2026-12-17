using Xunit;

namespace focal.Tests
{
    public class Method_id_474Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDisplayGridTwoByTwoOutputsExpected() { var instance = new Method_id_474(); var grid = new int[,] { { 1, 2 }, { 3, 4 } }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { instance.DisplayGrid(grid); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + "1 2 " + System.Environment.NewLine + "3 4 " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestDisplayGridEmptyGridOutputsTwoNewLines() { var instance = new Method_id_474(); var grid = new int[0, 0]; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { instance.DisplayGrid(grid); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestDisplayGridSingleElementOutputsExpected() { var instance = new Method_id_474(); var grid = new int[,] { { 5 } }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { instance.DisplayGrid(grid); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + "5 " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestDisplayGridRowsWithZeroColumnsOutputsBlankLines() { var instance = new Method_id_474(); var grid = new int[2, 0]; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { instance.DisplayGrid(grid); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestDisplayGridNullGridThrowsNullReferenceException() { var instance = new Method_id_474(); var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { Assert.Throws<NullReferenceException>(() => instance.DisplayGrid(null)); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void TestDisplayGridNegativeNumbersOutputsExpected() { var instance = new Method_id_474(); var grid = new int[,] { { -1, 0, 7 } }; var originalOut = System.Console.Out; var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); try { instance.DisplayGrid(grid); } finally { System.Console.SetOut(originalOut); } var expected = System.Environment.NewLine + "-1 0 7 " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, writer.ToString()); }

    }
}
