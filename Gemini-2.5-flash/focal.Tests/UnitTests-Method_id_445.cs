using Xunit;

namespace focal.Tests
{
    public class Method_id_445Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSearchTargetFoundMiddle() { int[][] mat = new int[][] { new int[] {1, 2, 3}, new int[] {4, 5, 6}, new int[] {7, 8, 9} }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void TestSearchTargetFoundFirstElement() { int[][] mat = new int[][] { new int[] {1, 2, 3}, new int[] {4, 5, 6}, new int[] {7, 8, 9} }; int target = 1; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void TestSearchTargetFoundLastElement() { int[][] mat = new int[][] { new int[] {1, 2, 3}, new int[] {4, 5, 6}, new int[] {7, 8, 9} }; int target = 9; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void TestSearchTargetNotFoundSmallerThanAll() { int[][] mat = new int[][] { new int[] {1, 2, 3}, new int[] {4, 5, 6}, new int[] {7, 8, 9} }; int target = 0; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void TestSearchTargetNotFoundLargerThanAll() { int[][] mat = new int[][] { new int[] {1, 2, 3}, new int[] {4, 5, 6}, new int[] {7, 8, 9} }; int target = 10; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void TestSearchTargetNotFoundMidRange() { int[][] mat = new int[][] { new int[] {1, 3}, new int[] {5, 7} }; int target = 4; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void TestSearchSingleElementMatrixTargetFound() { int[][] mat = new int[][] { new int[] {5} }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void TestSearchSingleElementMatrixTargetNotFound() { int[][] mat = new int[][] { new int[] {5} }; int target = 10; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void TestSearchMatrixOneRowMultipleColumnsTargetFound() { int[][] mat = new int[][] { new int[] {1, 3, 5, 7} }; int target = 3; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void TestSearchMatrixOneRowMultipleColumnsTargetNotFound() { int[][] mat = new int[][] { new int[] {1, 3, 5, 7} }; int target = 4; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void TestSearchMatrixMultipleRowsOneColumnTargetFound() { int[][] mat = new int[][] { new int[] {1}, new int[] {4}, new int[] {7}, new int[] {10} }; int target = 7; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void TestSearchMatrixMultipleRowsOneColumnTargetNotFound() { int[][] mat = new int[][] { new int[] {1}, new int[] {4}, new int[] {7}, new int[] {10} }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void TestSearchNullMatrixThrowsNullReferenceException() { int[][] mat = null; int target = 5; Assert.Throws<NullReferenceException>(() => Method_id_445.SearchJaggedMatrix(mat, target)); }
[Fact] public void TestSearchEmptyOuterMatrixThrowsIndexOutOfRangeException() { int[][] mat = new int[0][]; int target = 5; Assert.Throws<IndexOutOfRangeException>(() => Method_id_445.SearchJaggedMatrix(mat, target)); }
[Fact] public void TestSearchMatrixWithNullInnerArrayThrowsNullReferenceException() { int[][] mat = new int[1][]; mat[0] = null; int target = 5; Assert.Throws<NullReferenceException>(() => Method_id_445.SearchJaggedMatrix(mat, target)); }
[Fact] public void TestSearchMatrixWithEmptyInnerArrayReturnsFalse() { int[][] mat = new int[1][]; mat[0] = new int[0]; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }

    }
}
