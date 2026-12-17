using Xunit;

namespace focal.Tests
{
    public class Method_id_474Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDisplayGridWithEmptyGridWritesBlankLines() { var original = System.Console.Out; var output = new System.IO.StringWriter(); var sut = new Method_id_474(); var grid = new int[0, 0]; System.Console.SetOut(output); sut.DisplayGrid(grid); System.Console.SetOut(original); Assert.Equal(System.Environment.NewLine + System.Environment.NewLine, output.ToString()); }
[Fact] public void TestDisplayGridWithRowsAndNoColumnsWritesOneBlankLinePerRow() { var original = System.Console.Out; var output = new System.IO.StringWriter(); var sut = new Method_id_474(); var grid = new int[2, 0]; System.Console.SetOut(output); sut.DisplayGrid(grid); System.Console.SetOut(original); Assert.Equal(System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine, output.ToString()); }
[Fact] public void TestDisplayGridWithValuesWritesAllValuesInGridFormat() { var original = System.Console.Out; var output = new System.IO.StringWriter(); var sut = new Method_id_474(); var grid = new int[,] { { 1, -2, 0 }, { 30, 400, 5 } }; System.Console.SetOut(output); sut.DisplayGrid(grid); System.Console.SetOut(original); var expected = System.Environment.NewLine + "1 -2 0 " + System.Environment.NewLine + "30 400 5 " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, output.ToString()); }

    }
}
