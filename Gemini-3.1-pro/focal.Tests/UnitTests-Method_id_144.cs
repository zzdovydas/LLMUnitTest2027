using Xunit;

namespace focal.Tests
{
    public class Method_id_144Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOutputMatrix2x2PrintsCorrectly() { var originalOut = Console.Out; try { using (var stringWriter = new System.IO.StringWriter()) { Console.SetOut(stringWriter); int[,] matrix = new int[,] { { 1, 2 }, { 3, 4 } }; Method_id_144.OutputMatrix(in matrix); var expected = $" 1 2{Environment.NewLine} 3 4{Environment.NewLine}{Environment.NewLine}"; Assert.Equal(expected, stringWriter.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestOutputMatrix1x3PrintsCorrectly() { var originalOut = Console.Out; try { using (var stringWriter = new System.IO.StringWriter()) { Console.SetOut(stringWriter); int[,] matrix = new int[,] { { 5, 6, 7 } }; Method_id_144.OutputMatrix(in matrix); var expected = $" 5 6 7{Environment.NewLine}{Environment.NewLine}"; Assert.Equal(expected, stringWriter.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestOutputMatrixEmptyPrintsOnlyNewLine() { var originalOut = Console.Out; try { using (var stringWriter = new System.IO.StringWriter()) { Console.SetOut(stringWriter); int[,] matrix = new int[0, 0]; Method_id_144.OutputMatrix(in matrix); var expected = Environment.NewLine; Assert.Equal(expected, stringWriter.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestOutputMatrixRowsNoColumnsPrintsNewLines() { var originalOut = Console.Out; try { using (var stringWriter = new System.IO.StringWriter()) { Console.SetOut(stringWriter); int[,] matrix = new int[2, 0]; Method_id_144.OutputMatrix(in matrix); var expected = $"{Environment.NewLine}{Environment.NewLine}{Environment.NewLine}"; Assert.Equal(expected, stringWriter.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestOutputMatrixNullThrowsNullReferenceException() { int[,] matrix = null; Assert.Throws<NullReferenceException>(() => Method_id_144.OutputMatrix(in matrix)); }

    }
}
