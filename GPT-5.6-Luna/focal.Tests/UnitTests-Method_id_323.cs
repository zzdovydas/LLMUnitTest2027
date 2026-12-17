using Xunit;

namespace focal.Tests
{
    public class Method_id_323Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DecomposeThrowsForNonSquareMatrix() { var source = new double[,] { { 1d, 2d, 3d }, { 4d, 5d, 6d } }; var exception = Assert.Throws<System.ArgumentException>(() => Method_id_323.Decompose(source)); Assert.Equal("Source matrix is not square shaped.", exception.Message); }
[Fact] public void DecomposeThrowsNullReferenceExceptionForNullMatrix() { double[,] source = null; Assert.Throws<System.NullReferenceException>(() => Method_id_323.Decompose(source)); }
[Fact] public void DecomposeReturnsEmptyMatricesForEmptyMatrix() { var source = new double[0, 0]; var result = Method_id_323.Decompose(source); Assert.Equal(0, result.L.GetLength(0)); Assert.Equal(0, result.L.GetLength(1)); Assert.Equal(0, result.U.GetLength(0)); Assert.Equal(0, result.U.GetLength(1)); }
[Fact] public void DecomposeReturnsUnitLowerAndOriginalValueForOneByOneMatrix() { var source = new double[,] { { 7d } }; var result = Method_id_323.Decompose(source); Assert.Equal(1d, result.L[0, 0]); Assert.Equal(7d, result.U[0, 0]); }
[Fact] public void DecomposeComputesLowerAndUpperMatricesForThreeByThreeMatrix() { var source = new double[,] { { 2d, 3d, 4d }, { 4d, 11d, 14d }, { 6d, 29d, 43d } }; var result = Method_id_323.Decompose(source); Assert.Equal(1d, result.L[0, 0]); Assert.Equal(0d, result.L[0, 1]); Assert.Equal(0d, result.L[0, 2]); Assert.Equal(2d, result.L[1, 0]); Assert.Equal(1d, result.L[1, 1]); Assert.Equal(0d, result.L[1, 2]); Assert.Equal(3d, result.L[2, 0]); Assert.Equal(4d, result.L[2, 1]); Assert.Equal(1d, result.L[2, 2]); Assert.Equal(2d, result.U[0, 0]); Assert.Equal(3d, result.U[0, 1]); Assert.Equal(4d, result.U[0, 2]); Assert.Equal(0d, result.U[1, 0]); Assert.Equal(5d, result.U[1, 1]); Assert.Equal(6d, result.U[1, 2]); Assert.Equal(0d, result.U[2, 0]); Assert.Equal(0d, result.U[2, 1]); Assert.Equal(7d, result.U[2, 2]); }
[Fact] public void DecomposeHandlesSingularMatrixWithoutThrowing() { var source = new double[,] { { 1d, 2d }, { 2d, 4d } }; var result = Method_id_323.Decompose(source); Assert.Equal(1d, result.L[0, 0]); Assert.Equal(0d, result.L[0, 1]); Assert.Equal(2d, result.L[1, 0]); Assert.Equal(1d, result.L[1, 1]); Assert.Equal(1d, result.U[0, 0]); Assert.Equal(2d, result.U[0, 1]); Assert.Equal(0d, result.U[1, 0]); Assert.Equal(0d, result.U[1, 1]); }

    }
}
