using Xunit;

namespace focal.Tests
{
    public class Method_id_474Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDisplayGridWithValidGridOutputsCorrectFormat() { var instance = new Method_id_474(); var grid = new int[,] { { 1, 2 }, { 3, 4 } }; var expectedOutput = System.Environment.NewLine + "1 2 " + System.Environment.NewLine + "3 4 " + System.Environment.NewLine + System.Environment.NewLine; var originalOut = System.Console.Out; using (var stringWriter = new System.IO.StringWriter()) { System.Console.SetOut(stringWriter); try { instance.DisplayGrid(grid); Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalOut); } } }
[Fact] public void TestDisplayGridWithEmptyGridOutputsOnlyNewlines() { var instance = new Method_id_474(); var grid = new int[0, 0]; var expectedOutput = System.Environment.NewLine + System.Environment.NewLine; var originalOut = System.Console.Out; using (var stringWriter = new System.IO.StringWriter()) { System.Console.SetOut(stringWriter); try { instance.DisplayGrid(grid); Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalOut); } } }
[Fact] public void TestDisplayGridWithAsymmetricGridOutputsCorrectFormat() { var instance = new Method_id_474(); var grid = new int[,] { { 5, 6, 7 } }; var expectedOutput = System.Environment.NewLine + "5 6 7 " + System.Environment.NewLine + System.Environment.NewLine; var originalOut = System.Console.Out; using (var stringWriter = new System.IO.StringWriter()) { System.Console.SetOut(stringWriter); try { instance.DisplayGrid(grid); Assert.Equal(expectedOutput, stringWriter.ToString()); } finally { System.Console.SetOut(originalOut); } } }
[Fact] public void TestDisplayGridWithNullGridThrowsNullReferenceException() { var instance = new Method_id_474(); Assert.Throws<System.NullReferenceException>(() => instance.DisplayGrid(null)); }

    }
}
