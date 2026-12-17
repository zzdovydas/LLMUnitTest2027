using Xunit;

namespace focal.Tests
{
    public class Method_id_365Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroSizesReturnsSingleElementMatrix() { var result = Method_id_365.InitializeDistanceArray(0, 0); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestPositiveSizesReturnsCorrectDimensions() { var result = Method_id_365.InitializeDistanceArray(3, 5); Assert.Equal(4, result.GetLength(0)); Assert.Equal(6, result.GetLength(1)); }
[Fact] public void TestFirstColumnContainsLeftIndices() { var result = Method_id_365.InitializeDistanceArray(3, 2); for (int i = 0; i <= 3; i++) { Assert.Equal(i, result[i, 0]); } }
[Fact] public void TestFirstRowContainsRightIndices() { var result = Method_id_365.InitializeDistanceArray(2, 4); for (int j = 0; j <= 4; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestInnerCellsAreZero() { var result = Method_id_365.InitializeDistanceArray(3, 3); for (int i = 1; i <= 3; i++) { for (int j = 1; j <= 3; j++) { Assert.Equal(0, result[i, j]); } } }
[Fact] public void TestLeftSizeZeroRightSizePositive() { var result = Method_id_365.InitializeDistanceArray(0, 3); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); for (int j = 0; j <= 3; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestLeftSizePositiveRightSizeZero() { var result = Method_id_365.InitializeDistanceArray(3, 0); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); for (int i = 0; i <= 3; i++) { Assert.Equal(i, result[i, 0]); } }
[Fact] public void TestNegativeLeftSizeThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_365.InitializeDistanceArray(-2, 3)); }
[Fact] public void TestNegativeRightSizeThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_365.InitializeDistanceArray(3, -2)); }

    }
}
