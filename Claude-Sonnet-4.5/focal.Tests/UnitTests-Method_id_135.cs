using Xunit;

namespace focal.Tests
{
    public class Method_id_135Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMatrixDimensionReadsRowAndColumnCorrectly() { int row = 0; int col = 0; int n = 1; var input = new StringReader("5\n3\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); Method_id_135.matrixDimension(ref row, ref col, n); Assert.Equal(5, row); Assert.Equal(3, col); }
[Fact] internal void TestMatrixDimensionWithZeroValues() { int row = 0; int col = 0; int n = 2; var input = new StringReader("0\n0\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); Method_id_135.matrixDimension(ref row, ref col, n); Assert.Equal(0, row); Assert.Equal(0, col); }
[Fact] internal void TestMatrixDimensionWithLargeValues() { int row = 0; int col = 0; int n = 1; var input = new StringReader("32767\n32767\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); Method_id_135.matrixDimension(ref row, ref col, n); Assert.Equal(32767, row); Assert.Equal(32767, col); }
[Fact] internal void TestMatrixDimensionWithNegativeValues() { int row = 0; int col = 0; int n = 3; var input = new StringReader("-5\n-3\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); Method_id_135.matrixDimension(ref row, ref col, n); Assert.Equal(-5, row); Assert.Equal(-3, col); }
[Fact] internal void TestMatrixDimensionOutputsCorrectPrompts() { int row = 0; int col = 0; int n = 2; var input = new StringReader("4\n6\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); Method_id_135.matrixDimension(ref row, ref col, n); string outputText = output.ToString(); Assert.Contains("Enter the number of Rows for Matrix2", outputText); Assert.Contains("Enter the number of Columns for Matrix2", outputText); }
[Fact] internal void TestMatrixDimensionWithMatrixNumberZero() { int row = 0; int col = 0; int n = 0; var input = new StringReader("10\n20\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); Method_id_135.matrixDimension(ref row, ref col, n); Assert.Equal(10, row); Assert.Equal(20, col); Assert.Contains("Enter the number of Rows for Matrix0", output.ToString()); }

    }
}
