using Xunit;

namespace focal.Tests
{
    public class Method_id_365Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroSizesReturnsSingleElementMatrix() { var result = Method_id_365.InitializeDistanceArray(0, 0); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0,0]); }
[Fact] public void TestNonZeroLeftZeroRightInitializesFirstColumnOnly() { var result = Method_id_365.InitializeDistanceArray(3, 0); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); for (int i = 0; i < 4; i++) { Assert.Equal(i, result[i, 0]); } }
[Fact] public void TestZeroLeftNonZeroRightInitializesFirstRowOnly() { var result = Method_id_365.InitializeDistanceArray(0, 2); Assert.Equal(1, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); for (int j = 0; j < 3; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestNonZeroLeftNonZeroRightInitializesRowsAndColumns() { var result = Method_id_365.InitializeDistanceArray(2, 2); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); for (int i = 0; i < 3; i++) { Assert.Equal(i, result[i, 0]); } for (int j = 0; j < 3; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestMatrixValuesAfterInitializationNoOverwriteInBody() { var result = Method_id_365.InitializeDistanceArray(2, 1); Assert.Equal(3, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(0, result[1, 1]); Assert.Equal(0, result[2, 1]); }

    }
}
