using Xunit;

namespace focal.Tests
{
    public class Method_id_138Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementMatrixReturnsTransposed() { int[,] input = new int[1, 1] { { 5 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(5, result[0, 0]); }
[Fact] public void TestSquareMatrixReturnsCorrectTranspose() { int[,] input = new int[2, 2] { { 1, 2 }, { 3, 4 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(3, result[0, 1]); Assert.Equal(2, result[1, 0]); Assert.Equal(4, result[1, 1]); }
[Fact] public void TestRectangularMatrixRowsGreaterThanColumnsReturnsTranspose() { int[,] input = new int[3, 2] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(2, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(3, result[0, 1]); Assert.Equal(5, result[0, 2]); Assert.Equal(2, result[1, 0]); Assert.Equal(4, result[1, 1]); Assert.Equal(6, result[1, 2]); }
[Fact] public void TestRectangularMatrixColumnsGreaterThanRowsReturnsTranspose() { int[,] input = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(4, result[0, 1]); Assert.Equal(2, result[1, 0]); Assert.Equal(5, result[1, 1]); Assert.Equal(3, result[2, 0]); Assert.Equal(6, result[2, 1]); }
[Fact] public void TestMatrixWithZerosReturnsTranspose() { int[,] input = new int[2, 2] { { 0, 0 }, { 0, 0 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(0, result[0, 1]); Assert.Equal(0, result[1, 0]); Assert.Equal(0, result[1, 1]); }
[Fact] public void TestMatrixWithNegativeValuesReturnsTranspose() { int[,] input = new int[2, 2] { { -1, -2 }, { -3, -4 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(2, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(-1, result[0, 0]); Assert.Equal(-3, result[0, 1]); Assert.Equal(-2, result[1, 0]); Assert.Equal(-4, result[1, 1]); }
[Fact] public void TestLargerMatrixReturnsCorrectTranspose() { int[,] input = new int[3, 3] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(4, result[0, 1]); Assert.Equal(7, result[0, 2]); Assert.Equal(2, result[1, 0]); Assert.Equal(5, result[1, 1]); Assert.Equal(8, result[1, 2]); Assert.Equal(3, result[2, 0]); Assert.Equal(6, result[2, 1]); Assert.Equal(9, result[2, 2]); }
[Fact] public void TestSingleRowMatrixReturnsTranspose() { int[,] input = new int[1, 3] { { 1, 2, 3 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(3, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[1, 0]); Assert.Equal(3, result[2, 0]); }
[Fact] public void TestSingleColumnMatrixReturnsTranspose() { int[,] input = new int[3, 1] { { 1 }, { 2 }, { 3 } }; int[,] result = Method_id_138.Transpose(in input); Assert.Equal(1, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(1, result[0, 0]); Assert.Equal(2, result[0, 1]); Assert.Equal(3, result[0, 2]); }

    }
}
