using Xunit;

namespace focal.Tests
{
    public class Method_id_482Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintGridTwoByTwoOutputsExpected() { var instance = new Method_id_482(); var grid = new string[,] { { "a", "b" }, { "c", "d" } }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { instance.PrintGrid(grid); } finally { Console.SetOut(originalOut); } var expected = Environment.NewLine + "a b " + Environment.NewLine + "c d " + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestPrintGridEmptyGridOutputsOnlyTwoNewLines() { var instance = new Method_id_482(); var grid = new string[0, 0]; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { instance.PrintGrid(grid); } finally { Console.SetOut(originalOut); } var expected = Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestPrintGridZeroColumnsOutputsEmptyRows() { var instance = new Method_id_482(); var grid = new string[2, 0]; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { instance.PrintGrid(grid); } finally { Console.SetOut(originalOut); } var expected = Environment.NewLine + Environment.NewLine + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestPrintGridSingleElementWithNullValue() { var instance = new Method_id_482(); var grid = new string[1, 1] { { null } }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { instance.PrintGrid(grid); } finally { Console.SetOut(originalOut); } var expected = Environment.NewLine + " " + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestPrintGridNullGridThrowsNullReferenceException() { var instance = new Method_id_482(); var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Assert.Throws<NullReferenceException>(() => instance.PrintGrid(null)); } finally { Console.SetOut(originalOut); } }

    }
}
