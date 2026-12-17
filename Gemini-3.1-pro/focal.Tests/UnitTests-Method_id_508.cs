using Xunit;

namespace focal.Tests
{
    public class Method_id_508Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSquareMatricesMultiplication() { var instance = new Method_id_508(); long[,] a = new long[,] { { 1, 2 }, { 3, 4 } }; long[,] b = new long[,] { { 5, 6 }, { 7, 8 } }; long d = 0; long[,] expected = new long[,] { { 19, 22 }, { 43, 50 } }; long[,] actual = instance.MulMatrix(a, b, d); Assert.Equal(expected, actual); }
[Fact] public void TestSingleElementMatricesMultiplication() { var instance = new Method_id_508(); long[,] a = new long[,] { { 2 } }; long[,] b = new long[,] { { 3 } }; long d = 0; long[,] expected = new long[,] { { 6 } }; long[,] actual = instance.MulMatrix(a, b, d); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyMatricesMultiplication() { var instance = new Method_id_508(); long[,] a = new long[0, 0]; long[,] b = new long[0, 0]; long d = 0; long[,] expected = new long[0, 0]; long[,] actual = instance.MulMatrix(a, b, d); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeElementMatricesMultiplication() { var instance = new Method_id_508(); long[,] a = new long[,] { { -1, -2 }, { 3, -4 } }; long[,] b = new long[,] { { -5, 6 }, { 7, -8 } }; long d = 0; long[,] expected = new long[,] { { -9, 10 }, { -43, 50 } }; long[,] actual = instance.MulMatrix(a, b, d); Assert.Equal(expected, actual); }
[Fact] public void TestNonSquareMatrixThrowsIndexOutOfRangeException() { var instance = new Method_id_508(); long[,] a = new long[,] { { 1, 2, 3 }, { 4, 5, 6 } }; long[,] b = new long[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; long d = 0; Assert.Throws<IndexOutOfRangeException>(() => instance.MulMatrix(a, b, d)); }

    }
}
