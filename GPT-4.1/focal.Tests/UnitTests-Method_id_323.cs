using Xunit;

namespace focal.Tests
{
    public class Method_id_323Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Decompose_NonSquareMatrix_ThrowsArgumentException() { var source = new double[2, 3]; Assert.Throws<ArgumentException>(() => Method_id_323.Decompose(source)); }
[Fact] public void Decompose_OneByOneMatrix_ReturnsCorrectLU() { var source = new double[,] { { 5.0 } }; var (L, U) = Method_id_323.Decompose(source); Assert.Equal(1.0, L[0,0]); Assert.Equal(5.0, U[0,0]); }
[Fact] public void Decompose_TwoByTwoMatrix_ReturnsCorrectLU() { var source = new double[,] { { 4, 3 }, { 6, 3 } }; var (L, U) = Method_id_323.Decompose(source); Assert.Equal(1.0, L[0, 0]); Assert.Equal(0.0, L[0, 1]); Assert.Equal(1.5, L[1, 0]); Assert.Equal(1.0, L[1, 1]); Assert.Equal(4.0, U[0, 0]); Assert.Equal(3.0, U[0, 1]); Assert.Equal(0.0, U[1, 0]); Assert.Equal(-1.5, U[1, 1]); }
[Fact] public void Decompose_AllZeroMatrix_ReturnsLUWithZerosExceptLDiagonal() { var source = new double[,] { { 0.0, 0.0 }, { 0.0, 0.0 } }; var (L, U) = Method_id_323.Decompose(source); Assert.Equal(1.0, L[0, 0]); Assert.Equal(1.0, L[1, 1]); Assert.Equal(0.0, L[0, 1]); Assert.Equal(0.0, L[1, 0]); Assert.Equal(0.0, U[0, 0]); Assert.Equal(0.0, U[0, 1]); Assert.Equal(0.0, U[1, 0]); Assert.Equal(0.0, U[1, 1]); }
[Fact] public void Decompose_ThreeByThreeIdentityMatrix_ReturnsIdentityLU() { var source = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; var (L, U) = Method_id_323.Decompose(source); for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { if (i == j) { Assert.Equal(1.0, L[i, j]); Assert.Equal(1.0, U[i, j]); } else { Assert.Equal(0.0, L[i, j]); Assert.Equal(0.0, U[i, j]); } } }

    }
}
