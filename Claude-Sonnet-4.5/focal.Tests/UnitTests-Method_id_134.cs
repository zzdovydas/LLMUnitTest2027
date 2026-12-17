using Xunit;

namespace focal.Tests
{
    public class Method_id_134Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPopulateMatrixValidInput() { var input = new StringReader("1.5\n2.5\n3.5\n4.5\n"); var output = new StringWriter(); Console.SetIn(input); Console.SetOut(output); double[,] matrix = new double[2, 2]; double[,] result = Method_id_134.populateMatrix(matrix, 2, 2, 1); Assert.Equal(1.5, result[0, 0]); Assert.Equal(2.5, result[0, 1]); Assert.Equal(3.5, result[1, 0]); Assert.Equal(4.5, result[1, 1]); }
[Fact] public void TestPopulateMatrixSingleElement() { var input = new StringReader("7.3\n"); var output = new StringWriter(); Console.SetIn(input); Console.SetOut(output); double[,] matrix = new double[1, 1]; double[,] result = Method_id_134.populateMatrix(matrix, 1, 1, 2); Assert.Equal(7.3, result[0, 0]); }
[Fact] public void TestPopulateMatrixZeroRowsZeroCols() { var input = new StringReader(""); var output = new StringWriter(); Console.SetIn(input); Console.SetOut(output); double[,] matrix = new double[0, 0]; double[,] result = Method_id_134.populateMatrix(matrix, 0, 0, 3); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void TestPopulateMatrixLargerMatrix() { var input = new StringReader("1\n2\n3\n4\n5\n6\n"); var output = new StringWriter(); Console.SetIn(input); Console.SetOut(output); double[,] matrix = new double[3, 2]; double[,] result = Method_id_134.populateMatrix(matrix, 3, 2, 4); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(3, result[1, 0]); Assert.Equal(4, result[1, 1]); Assert.Equal(5, result[2, 0]); Assert.Equal(6, result[2, 1]); }
[Fact] public void TestPopulateMatrixNegativeNumbers() { var input = new StringReader("-1.5\n-2.5\n-3.5\n-4.5\n"); var output = new StringWriter(); Console.SetIn(input); Console.SetOut(output); double[,] matrix = new double[2, 2]; double[,] result = Method_id_134.populateMatrix(matrix, 2, 2, 5); Assert.Equal(-1.5, result[0, 0]); Assert.Equal(-2.5, result[0, 1]); Assert.Equal(-3.5, result[1, 0]); Assert.Equal(-4.5, result[1, 1]); }
[Fact] public void TestPopulateMatrixWritesCorrectOutput() { var input = new StringReader("1\n2\n3\n4\n"); var output = new StringWriter(); Console.SetIn(input); Console.SetOut(output); double[,] matrix = new double[2, 2]; Method_id_134.populateMatrix(matrix, 2, 2, 1); string outputStr = output.ToString(); Assert.Contains("Enter the elements in Matrix 1", outputStr); Assert.Contains("Matrix1 is:", outputStr); Assert.Contains("1", outputStr); Assert.Contains("2", outputStr); Assert.Contains("3", outputStr); Assert.Contains("4", outputStr); }

    }
}
