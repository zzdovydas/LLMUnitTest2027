using Xunit;

namespace focal.Tests
{
    public class Method_id_482Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrintGridEmptyGridPrintsNewLinesOnly() { var originalOut = System.Console.Out; try { var obj = new Method_id_482(); var input = new string[0, 0]; using (var sw = new System.IO.StringWriter()) { System.Console.SetOut(sw); obj.PrintGrid(input); var result = sw.ToString(); var expected = System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, result); } } finally { System.Console.SetOut(originalOut); } }
[Fact] public void PrintGridValidGridPrintsCorrectly() { var originalOut = System.Console.Out; try { var obj = new Method_id_482(); var input = new string[,] { { "1", "2" }, { "3", "4" } }; using (var sw = new System.IO.StringWriter()) { System.Console.SetOut(sw); obj.PrintGrid(input); var result = sw.ToString(); var expected = System.Environment.NewLine + "1 2 " + System.Environment.NewLine + "3 4 " + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, result); } } finally { System.Console.SetOut(originalOut); } }
[Fact] public void PrintGridEmptyInnerGridPrintsCorrectly() { var originalOut = System.Console.Out; try { var obj = new Method_id_482(); var input = new string[2, 0]; using (var sw = new System.IO.StringWriter()) { System.Console.SetOut(sw); obj.PrintGrid(input); var result = sw.ToString(); var expected = System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine; Assert.Equal(expected, result); } } finally { System.Console.SetOut(originalOut); } }
[Fact] public void PrintGridNullInputThrowsNullReferenceException() { var obj = new Method_id_482(); Assert.Throws<System.NullReferenceException>(() => obj.PrintGrid(null)); }

    }
}
