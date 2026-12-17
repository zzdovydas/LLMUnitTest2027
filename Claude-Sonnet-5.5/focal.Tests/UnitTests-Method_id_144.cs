using Xunit;

namespace focal.Tests
{
    public class Method_id_144Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOutputMatrixTwoByTwoWritesExpectedOutput() { var matrix = new int[,] { { 1, 2 }, { 3, 4 } }; var originalOut = Console.Out; using var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_144.OutputMatrix(in matrix); } finally { Console.SetOut(originalOut); } var expected = " 1 2" + Environment.NewLine + " 3 4" + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestOutputMatrixSingleElementWritesExpectedOutput() { var matrix = new int[,] { { 5 } }; var originalOut = Console.Out; using var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_144.OutputMatrix(in matrix); } finally { Console.SetOut(originalOut); } var expected = " 5" + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestOutputMatrixEmptyMatrixWritesOnlyBlankLine() { var matrix = new int[0, 0]; var originalOut = Console.Out; using var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_144.OutputMatrix(in matrix); } finally { Console.SetOut(originalOut); } Assert.Equal(Environment.NewLine, writer.ToString()); }
[Fact] public void TestOutputMatrixZeroColumnsWritesBlankLinePerRow() { var matrix = new int[2, 0]; var originalOut = Console.Out; using var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_144.OutputMatrix(in matrix); } finally { Console.SetOut(originalOut); } var expected = Environment.NewLine + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestOutputMatrixNegativeValuesWritesExpectedOutput() { var matrix = new int[,] { { -1, 0, 7 } }; var originalOut = Console.Out; using var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_144.OutputMatrix(in matrix); } finally { Console.SetOut(originalOut); } var expected = " -1 0 7" + Environment.NewLine + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestOutputMatrixNullMatrixThrowsNullReferenceException() { int[,] matrix = null; Assert.Throws<NullReferenceException>(() => Method_id_144.OutputMatrix(in matrix)); }

    }
}
