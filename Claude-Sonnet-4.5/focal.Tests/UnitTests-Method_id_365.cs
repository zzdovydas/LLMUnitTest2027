using Xunit;

namespace focal.Tests
{
    public class Method_id_365Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroSizesReturnsOneByOneMatrix() { var result = Method_id_365.InitializeDistanceArray(0, 0); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestLeftSizeZeroRightSizePositiveInitializesFirstColumn() { var result = Method_id_365.InitializeDistanceArray(0, 5); Assert.Equal(1, result.GetLength(0)); Assert.Equal(6, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); Assert.Equal(4, result[0, 4]); Assert.Equal(5, result[0, 5]); }
[Fact] public void TestRightSizeZeroLeftSizePositiveInitializesFirstRow() { var result = Method_id_365.InitializeDistanceArray(5, 0); Assert.Equal(6, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); Assert.Equal(4, result[4, 0]); Assert.Equal(5, result[5, 0]); }
[Fact] public void TestBothSizesPositiveInitializesMatrixCorrectly() { var result = Method_id_365.InitializeDistanceArray(3, 4); Assert.Equal(4, result.GetLength(0)); Assert.Equal(5, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); Assert.Equal(4, result[0, 4]); }
[Fact] public void TestEqualSizesInitializesSquareMatrix() { var result = Method_id_365.InitializeDistanceArray(5, 5); Assert.Equal(6, result.GetLength(0)); Assert.Equal(6, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(5, result[5, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(5, result[0, 5]); }
[Fact] public void TestSingleSizeLeftInitializesCorrectly() { var result = Method_id_365.InitializeDistanceArray(1, 3); Assert.Equal(2, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); }
[Fact] public void TestSingleSizeRightInitializesCorrectly() { var result = Method_id_365.InitializeDistanceArray(3, 1); Assert.Equal(4, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(3, result[3, 0]); Assert.Equal(1, result[0, 1]); }
[Fact] public void TestLargeSizesInitializesCorrectly() { var result = Method_id_365.InitializeDistanceArray(100, 200); Assert.Equal(101, result.GetLength(0)); Assert.Equal(201, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(100, result[100, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(200, result[0, 200]); }
[Fact] public void TestMatrixInteriorIsZero() { var result = Method_id_365.InitializeDistanceArray(3, 3); Assert.Equal(0, result[1, 1]); Assert.Equal(0, result[1, 2]); Assert.Equal(0, result[2, 1]); Assert.Equal(0, result[2, 2]); Assert.Equal(0, result[3, 3]); }

    }
}
