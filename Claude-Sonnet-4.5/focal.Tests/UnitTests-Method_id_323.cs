using Xunit;

namespace focal.Tests
{
    public class Method_id_323Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNonSquareMatrixThrowsArgumentException() { var source = new double[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } }; Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); }
[Fact] public void TestNonSquareMatrixWithMoreRowsThrowsArgumentException() { var source = new double[3, 2] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); }
[Fact] public void Test1x1MatrixDecomposition() { var source = new double[1, 1] { { 5.0 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(5.0, result.U[0, 0]); }
[Fact] public void Test2x2MatrixDecomposition() { var source = new double[2, 2] { { 4, 3 }, { 6, 3 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(0.0, result.L[0, 1]); Assert.Equal(1.5, result.L[1, 0]); Assert.Equal(1.0, result.L[1, 1]); Assert.Equal(4.0, result.U[0, 0]); Assert.Equal(3.0, result.U[0, 1]); Assert.Equal(0.0, result.U[1, 0]); Assert.Equal(-1.5, result.U[1, 1]); }
[Fact] public void Test3x3MatrixDecomposition() { var source = new double[3, 3] { { 2, -1, -2 }, { -4, 6, 3 }, { -4, -2, 8 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(0.0, result.L[0, 1]); Assert.Equal(0.0, result.L[0, 2]); Assert.Equal(-2.0, result.L[1, 0]); Assert.Equal(1.0, result.L[1, 1]); Assert.Equal(0.0, result.L[1, 2]); Assert.Equal(-2.0, result.L[2, 0]); Assert.Equal(-1.0, result.L[2, 1]); Assert.Equal(1.0, result.L[2, 2]); Assert.Equal(2.0, result.U[0, 0]); Assert.Equal(-1.0, result.U[0, 1]); Assert.Equal(-2.0, result.U[0, 2]); Assert.Equal(0.0, result.U[1, 0]); Assert.Equal(4.0, result.U[1, 1]); Assert.Equal(-1.0, result.U[1, 2]); Assert.Equal(0.0, result.U[2, 0]); Assert.Equal(0.0, result.U[2, 1]); Assert.Equal(3.0, result.U[2, 2]); }
[Fact] public void TestMatrixWithZeroElements() { var source = new double[2, 2] { { 0, 1 }, { 2, 3 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(0.0, result.L[0, 1]); Assert.Equal(1.0, result.L[1, 1]); Assert.Equal(0.0, result.U[0, 0]); Assert.Equal(1.0, result.U[0, 1]); Assert.Equal(0.0, result.U[1, 0]); }
[Fact] public void TestIdentityMatrix() { var source = new double[3, 3] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(1.0, result.L[1, 1]); Assert.Equal(1.0, result.L[2, 2]); Assert.Equal(1.0, result.U[0, 0]); Assert.Equal(1.0, result.U[1, 1]); Assert.Equal(1.0, result.U[2, 2]); }
[Fact] public void TestLowerTriangularMatrix() { var source = new double[3, 3] { { 1, 0, 0 }, { 2, 3, 0 }, { 4, 5, 6 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(2.0, result.L[1, 0]); Assert.Equal(1.0, result.L[1, 1]); Assert.Equal(4.0, result.L[2, 0]); Assert.Equal(1.0, result.U[0, 0]); Assert.Equal(0.0, result.U[0, 1]); Assert.Equal(0.0, result.U[0, 2]); Assert.Equal(3.0, result.U[1, 1]); }
[Fact] public void TestUpperTriangularMatrix() { var source = new double[3, 3] { { 1, 2, 3 }, { 0, 4, 5 }, { 0, 0, 6 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1.0, result.L[0, 0]); Assert.Equal(1.0, result.L[1, 1]); Assert.Equal(1.0, result.L[2, 2]); Assert.Equal(1.0, result.U[0, 0]); Assert.Equal(2.0, result.U[0, 1]); Assert.Equal(3.0, result.U[0, 2]); Assert.Equal(4.0, result.U[1, 1]); Assert.Equal(5.0, result.U[1, 2]); Assert.Equal(6.0, result.U[2, 2]); }

    }
}
