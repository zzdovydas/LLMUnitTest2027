using Xunit;

namespace focal.Tests
{
    public class Method_id_323Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNonSquareMatrixThrowsArgumentException() { var source = new double[2, 3]; var exception = Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); Assert.Equal("Source matrix is not square shaped.", exception.Message); }
[Fact] public void TestValidSquareMatrixReturnsCorrectLUDecomposition() { var source = new double[,] { { 4, 3 }, { 6, 3 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1, result.L[0, 0]); Assert.Equal(0, result.L[0, 1]); Assert.Equal(1.5, result.L[1, 0]); Assert.Equal(1, result.L[1, 1]); Assert.Equal(4, result.U[0, 0]); Assert.Equal(3, result.U[0, 1]); Assert.Equal(0, result.U[1, 0]); Assert.Equal(-1.5, result.U[1, 1]); }
[Fact] public void TestEmptyMatrixReturnsEmptyLU() { var source = new double[0, 0]; var result = Method_id_323.Decompose(source); Assert.Equal(0, result.L.Length); Assert.Equal(0, result.U.Length); }
[Fact] public void TestOneByOneMatrixReturnsCorrectLU() { var source = new double[,] { { 5 } }; var result = Method_id_323.Decompose(source); Assert.Equal(1, result.L[0, 0]); Assert.Equal(5, result.U[0, 0]); }

    }
}
