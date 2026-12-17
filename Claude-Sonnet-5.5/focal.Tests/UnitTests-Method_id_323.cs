using Xunit;

namespace focal.Tests
{
    public class Method_id_323Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNonSquareMatrixThrowsArgumentException() { var source = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } }; Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); }
[Fact] public void TestNonSquareMatrixMoreRowsThrowsArgumentException() { var source = new double[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } }; Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); }
[Fact] public void TestEmptyMatrixReturnsEmptyMatrices() { var source = new double[0, 0]; var (l, u) = Method_id_323.Decompose(source); Assert.Equal(0, l.GetLength(0)); Assert.Equal(0, l.GetLength(1)); Assert.Equal(0, u.GetLength(0)); Assert.Equal(0, u.GetLength(1)); }
[Fact] public void TestSingleElementMatrix() { var source = new double[,] { { 5 } }; var (l, u) = Method_id_323.Decompose(source); Assert.Equal(1.0, l[0, 0]); Assert.Equal(5.0, u[0, 0]); }
[Fact] public void TestTwoByTwoMatrix() { var source = new double[,] { { 4, 3 }, { 6, 3 } }; var (l, u) = Method_id_323.Decompose(source); Assert.Equal(1.0, l[0, 0]); Assert.Equal(0.0, l[0, 1]); Assert.Equal(1.5, l[1, 0], 10); Assert.Equal(1.0, l[1, 1]); Assert.Equal(4.0, u[0, 0]); Assert.Equal(3.0, u[0, 1]); Assert.Equal(0.0, u[1, 0]); Assert.Equal(-1.5, u[1, 1], 10); }
[Fact] public void TestThreeByThreeMatrix() { var source = new double[,] { { 2, -1, -2 }, { -4, 6, 3 }, { -4, -2, 8 } }; var (l, u) = Method_id_323.Decompose(source); var expectedL = new double[,] { { 1, 0, 0 }, { -2, 1, 0 }, { -2, -1, 1 } }; var expectedU = new double[,] { { 2, -1, -2 }, { 0, 4, -1 }, { 0, 0, 3 } }; for (var i = 0; i < 3; i++) { for (var j = 0; j < 3; j++) { Assert.Equal(expectedL[i, j], l[i, j], 10); Assert.Equal(expectedU[i, j], u[i, j], 10); } } }
[Fact] public void TestIdentityMatrixDecomposesToIdentity() { var source = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; var (l, u) = Method_id_323.Decompose(source); for (var i = 0; i < 3; i++) { for (var j = 0; j < 3; j++) { var expected = i == j ? 1.0 : 0.0; Assert.Equal(expected, l[i, j], 10); Assert.Equal(expected, u[i, j], 10); } } }
[Fact] public void TestProductOfLowerAndUpperEqualsSource() { var source = new double[,] { { 4, 3, 2 }, { 2, 4, 1 }, { 1, 2, 5 } }; var (l, u) = Method_id_323.Decompose(source); for (var i = 0; i < 3; i++) { for (var j = 0; j < 3; j++) { double sum = 0; for (var k = 0; k < 3; k++) { sum += l[i, k] * u[k, j]; } Assert.Equal(source[i, j], sum, 10); } } }
[Fact] public void TestZeroPivotProducesNonFiniteLowerValue() { var source = new double[,] { { 0, 1 }, { 1, 1 } }; var (l, u) = Method_id_323.Decompose(source); Assert.True(double.IsInfinity(l[1, 0])); Assert.Equal(0.0, u[0, 0]); }

    }
}
