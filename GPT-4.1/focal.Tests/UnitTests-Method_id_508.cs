using Xunit;

namespace focal.Tests
{
    public class Method_id_508Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMultiplicationOfCompatibleMatricesReturnsExpectedResult() { var method = new Method_id_508(); long[,] a = new long[,] { { 1, 2 }, { 3, 4 } }; long[,] b = new long[,] { { 5, 6 }, { 7, 8 } }; long d = 0L; var result = method.MulMatrix(a, b, d); Assert.Equal(19, result[0,0]); Assert.Equal(22, result[0,1]); Assert.Equal(43, result[1,0]); Assert.Equal(50, result[1,1]); }
[Fact] public void TestSingleElementMatricesReturnsProduct() { var method = new Method_id_508(); long[,] a = new long[,] { { 2 } }; long[,] b = new long[,] { { 3 } }; long d = 5L; var result = method.MulMatrix(a, b, d); Assert.Equal(6, result[0,0]); }
[Fact] public void TestRectangularMatrixMultiplicationReturnsExpectedResult() { var method = new Method_id_508(); long[,] a = new long[,] { { 1, 2, 3 }, { 4, 5, 6 } }; long[,] b = new long[,] { { 7, 8 }, { 9, 10 }, { 11, 12 } }; long d = 0L; var result = method.MulMatrix(a, b, d); Assert.Equal(58, result[0,0]); Assert.Equal(64, result[0,1]); Assert.Equal(139, result[1,0]); Assert.Equal(154, result[1,1]); }
[Fact] public void TestZeroElementInInputMatricesReturnsZeroInProduct() { var method = new Method_id_508(); long[,] a = new long[,] { { 0, 0 }, { 0, 0 } }; long[,] b = new long[,] { { 0, 0 }, { 0, 0 } }; long d = 0L; var result = method.MulMatrix(a, b, d); Assert.Equal(0, result[0,0]); Assert.Equal(0, result[0,1]); Assert.Equal(0, result[1,0]); Assert.Equal(0, result[1,1]); }
[Fact] public void TestNonSquareMatrixMultiplication() { var method = new Method_id_508(); long[,] a = new long[,] { { 2, 3 } }; long[,] b = new long[,] { { 4 }, { 5 } }; long d = 1L; var result = method.MulMatrix(a, b, d); Assert.Equal(23, result[0,0]); }
[Fact] public void TestEmptyMatricesThrowsException() { var method = new Method_id_508(); long[,] a = new long[0,0]; long[,] b = new long[0,0]; long d = 0L; Assert.Throws<IndexOutOfRangeException>(() => method.MulMatrix(a, b, d)); }

    }
}
