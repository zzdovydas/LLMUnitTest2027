using Xunit;

namespace focal.Tests
{
    public class Method_id_323Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDecomposeNonSquareMatrixThrowsArgumentException() { double[,] source = { {1.0, 2.0, 3.0}, {4.0, 5.0, 6.0} }; var ex = Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); Assert.Equal("Source matrix is not square shaped.", ex.Message); }
[Fact] public void TestDecomposeSmallSquareMatrixCorrectly() { double[,] source = { {2.0, 1.0}, {4.0, 3.0} }; (double[,] L, double[,] U) result = Method_id_323.Decompose(source); double[,] expectedL = { {1.0, 0.0}, {2.0, 1.0} }; double[,] expectedU = { {2.0, 1.0}, {0.0, 1.0} }; for (int i = 0; i < 2; i++) { for (int j = 0; j < 2; j++) { Assert.Equal(expectedL[i, j], result.L[i, j], 10); Assert.Equal(expectedU[i, j], result.U[i, j], 10); } } }
[Fact] public void TestDecomposeIdentityMatrixReturnsIdentity() { double[,] source = { {1.0, 0.0, 0.0}, {0.0, 1.0, 0.0}, {0.0, 0.0, 1.0} }; (double[,] L, double[,] U) result = Method_id_323.Decompose(source); double[,] expectedL = { {1.0, 0.0, 0.0}, {0.0, 1.0, 0.0}, {0.0, 0.0, 1.0} }; double[,] expectedU = { {1.0, 0.0, 0.0}, {0.0, 1.0, 0.0}, {0.0, 0.0, 1.0} }; for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) { Assert.Equal(expectedL[i, j], result.L[i, j], 10); Assert.Equal(expectedU[i, j], result.U[i, j], 10); } } }
[Fact] public void TestDecomposeOneByOneMatrixCorrectly() { double[,] source = { {7.0} }; (double[,] L, double[,] U) result = Method_id_323.Decompose(source); double[,] expectedL = { {1.0} }; double[,] expectedU = { {7.0} }; Assert.Equal(expectedL[0, 0], result.L[0, 0], 10); Assert.Equal(expectedU[0, 0], result.U[0, 0], 10); }
[Fact] public void TestDecomposeLargerComplexMatrixCorrectly() { double[,] source = { {2.0, -1.0, 0.0}, {-1.0, 2.0, -1.0}, {0.0, -1.0, 2.0} }; (double[,] L, double[,] U) result = Method_id_323.Decompose(source); double[,] expectedL = { {1.0, 0.0, 0.0}, {-0.5, 1.0, 0.0}, {0.0, -0.6666666666666666, 1.0} }; double[,] expectedU = { {2.0, -1.0, 0.0}, {0.0, 1.5, -1.0}, {0.0, 0.0, 1.3333333333333333} }; for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) { Assert.Equal(expectedL[i, j], result.L[i, j], 10); Assert.Equal(expectedU[i, j], result.U[i, j], 10); } } }

    }
}
