using Xunit;

namespace focal.Tests
{
    public class Method_id_138Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSquareMatrixReturnsTransposedSquareMatrix() { int[,] input = new int[,] { { 1, 2 }, { 3, 4 } }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(3, result[0, 1]); Assert.Equal(2, result[1, 0]); Assert.Equal(4, result[1, 1]); }
[Fact] public void TestRectangularMatrixReturnsTransposedRectangularMatrix() { int[,] input = new int[,] { { 1, 2, 3 }, { 4, 5, 6 } }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(4, result[0, 1]); Assert.Equal(2, result[1, 0]); Assert.Equal(5, result[1, 1]); Assert.Equal(3, result[2, 0]); Assert.Equal(6, result[2, 1]); }
[Fact] public void TestSingleElementMatrixReturnsSameMatrix() { int[,] input = new int[,] { { 42 } }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(42, result[0, 0]); }
[Fact] public void TestEmptyMatrixReturnsEmptyMatrix() { int[,] input = new int[0, 0]; int[,] result = Method_id_138.Transpose(input); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void TestZeroRowsMatrixReturnsZeroColsMatrix() { int[,] input = new int[0, 3]; int[,] result = Method_id_138.Transpose(input); Assert.Equal(3, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void TestZeroColsMatrixReturnsZeroRowsMatrix() { int[,] input = new int[3, 0]; int[,] result = Method_id_138.Transpose(input); Assert.Equal(0, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); }
[Fact] public void TestNegativeElementsReturnsCorrectlyTransposedMatrix() { int[,] input = new int[,] { { -1, -2 }, { -3, -4 } }; int[,] result = Method_id_138.Transpose(input); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(-1, result[0, 0]); Assert.Equal(-3, result[0, 1]); Assert.Equal(-2, result[1, 0]); Assert.Equal(-4, result[1, 1]); }
[Fact] public void TestNullMatrixThrowsNullReferenceException() { int[,] input = null; Assert.Throws<NullReferenceException>(() => Method_id_138.Transpose(input)); }

    }
}
