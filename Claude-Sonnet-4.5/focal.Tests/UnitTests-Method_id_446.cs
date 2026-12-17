using Xunit;

namespace focal.Tests
{
    public class Method_id_446Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestTargetFoundAtFirstPosition() { int[,] mat = new int[,] {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int target = 1; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetFoundAtMiddlePosition() { int[,] mat = new int[,] {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int target = 5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetFoundAtLastPosition() { int[,] mat = new int[,] {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int target = 9; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetNotFoundReturnsfalse() { int[,] mat = new int[,] {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int target = 10; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestTargetSmallerThanAllElements() { int[,] mat = new int[,] {{2, 3, 4}, {5, 6, 7}, {8, 9, 10}}; int target = 1; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestSingleElementMatrixFound() { int[,] mat = new int[,] {{5}}; int target = 5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestSingleElementMatrixNotFound() { int[,] mat = new int[,] {{5}}; int target = 3; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestSingleRowMatrixFound() { int[,] mat = new int[,] {{1, 3, 5, 7, 9}}; int target = 7; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestSingleRowMatrixNotFound() { int[,] mat = new int[,] {{1, 3, 5, 7, 9}}; int target = 6; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestSingleColumnMatrixFound() { int[,] mat = new int[,] {{1}, {3}, {5}, {7}, {9}}; int target = 5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestSingleColumnMatrixNotFound() { int[,] mat = new int[,] {{1}, {3}, {5}, {7}, {9}}; int target = 4; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestTargetInFirstRow() { int[,] mat = new int[,] {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int target = 2; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetInLastRow() { int[,] mat = new int[,] {{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}; int target = 8; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestBranchWhenMatElementGreaterThanTarget() { int[,] mat = new int[,] {{1, 3, 5}, {7, 9, 11}, {13, 15, 17}}; int target = 6; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestBranchWhenMatElementLessThanTarget() { int[,] mat = new int[,] {{1, 3, 5}, {7, 9, 11}, {13, 15, 17}}; int target = 12; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestTwoByTwoMatrixTargetFound() { int[,] mat = new int[,] {{1, 2}, {3, 4}}; int target = 3; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTwoByTwoMatrixTargetNotFound() { int[,] mat = new int[,] {{1, 2}, {4, 5}}; int target = 3; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestNegativeNumbers() { int[,] mat = new int[,] {{-10, -5, 0}, {5, 10, 15}, {20, 25, 30}}; int target = -5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestDuplicateElements() { int[,] mat = new int[,] {{1, 2, 2}, {2, 3, 4}, {5, 6, 7}}; int target = 2; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }

    }
}
