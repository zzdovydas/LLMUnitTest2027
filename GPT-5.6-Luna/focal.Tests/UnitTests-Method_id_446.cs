using Xunit;

namespace focal.Tests
{
    public class Method_id_446Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Search2DMatrixReturnsTrueWhenTargetIsFoundInTheMiddle() { var matrix = new int[,] { { 1, 3, 5 }, { 7, 9, 11 }, { 13, 15, 17 } }; var result = Method_id_446.Search2DMatrix(matrix, 9); Assert.True(result); }
[Fact] public void Search2DMatrixReturnsFalseWhenTargetIsBelowTheSmallestValue() { var matrix = new int[,] { { 1, 3, 5 }, { 7, 9, 11 }, { 13, 15, 17 } }; var result = Method_id_446.Search2DMatrix(matrix, 0); Assert.False(result); }
[Fact] public void Search2DMatrixReturnsFalseWhenTargetIsAboveTheLargestValue() { var matrix = new int[,] { { 1, 3, 5 }, { 7, 9, 11 }, { 13, 15, 17 } }; var result = Method_id_446.Search2DMatrix(matrix, 18); Assert.False(result); }
[Fact] public void Search2DMatrixReturnsFalseWhenTargetIsAbsentBetweenValues() { var matrix = new int[,] { { 1, 3, 5 }, { 7, 9, 11 }, { 13, 15, 17 } }; var result = Method_id_446.Search2DMatrix(matrix, 8); Assert.False(result); }
[Fact] public void Search2DMatrixReturnsTrueWhenTargetIsTheFirstValue() { var matrix = new int[,] { { 1, 3, 5 }, { 7, 9, 11 }, { 13, 15, 17 } }; var result = Method_id_446.Search2DMatrix(matrix, 1); Assert.True(result); }
[Fact] public void Search2DMatrixReturnsTrueWhenTargetIsTheLastValue() { var matrix = new int[,] { { 1, 3, 5 }, { 7, 9, 11 }, { 13, 15, 17 } }; var result = Method_id_446.Search2DMatrix(matrix, 17); Assert.True(result); }
[Fact] public void Search2DMatrixHandlesRectangularMatrix() { var matrix = new int[,] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 } }; var result = Method_id_446.Search2DMatrix(matrix, 6); Assert.True(result); }
[Fact] public void Search2DMatrixReturnsTrueForSingleElementMatrix() { var matrix = new int[,] { { 42 } }; var result = Method_id_446.Search2DMatrix(matrix, 42); Assert.True(result); }
[Fact] public void Search2DMatrixReturnsFalseForSingleElementMatrix() { var matrix = new int[,] { { 42 } }; var result = Method_id_446.Search2DMatrix(matrix, 41); Assert.False(result); }
[Fact] public void Search2DMatrixReturnsFalseForEmptyMatrix() { var matrix = new int[0, 0]; var result = Method_id_446.Search2DMatrix(matrix, 1); Assert.False(result); }
[Fact] public void Search2DMatrixThrowsForNullMatrix() { int[,] matrix = null; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_446.Search2DMatrix(matrix, 1)); Assert.NotNull(exception); }

    }
}
