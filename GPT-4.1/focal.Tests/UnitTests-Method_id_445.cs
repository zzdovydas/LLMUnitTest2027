using Xunit;

namespace focal.Tests
{
    public class Method_id_445Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchJaggedMatrixSingleElementMatchReturnsTrue() { int[][] mat = new int[][] { new int[] {5} }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixSingleElementNoMatchReturnsFalse() { int[][] mat = new int[][] { new int[] {5} }; int target = 2; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixFirstElementMatchReturnsTrue() { int[][] mat = new int[][] { new int[] {1, 2}, new int[] {3, 4} }; int target = 1; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixLastElementMatchReturnsTrue() { int[][] mat = new int[][] { new int[] {1, 2}, new int[] {3, 4} }; int target = 4; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixMiddleElementMatchReturnsTrue() { int[][] mat = new int[][] { new int[] {1, 2}, new int[] {3, 4} }; int target = 3; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixTargetNotPresentReturnsFalse() { int[][] mat = new int[][] { new int[] {1, 2}, new int[] {3, 4} }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixTargetLessThanAllReturnsFalse() { int[][] mat = new int[][] { new int[] {2, 3}, new int[] {4, 5} }; int target = 1; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixTargetGreaterThanAllReturnsFalse() { int[][] mat = new int[][] { new int[] {2, 3}, new int[] {4, 5} }; int target = 6; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixValueEqualsTargetButNotFirstMid() { int[][] mat = new int[][] { new int[] {3, 5, 8}, new int[] {10, 12, 14} }; int target = 10; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixValueGreaterThanTargetAdjustsHigh() { int[][] mat = new int[][] { new int[] {1, 5, 8}, new int[] {10, 12, 14} }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixThrowsOnNullMatrix() { int[][] mat = null; Assert.Throws<NullReferenceException>(() => Method_id_445.SearchJaggedMatrix(mat, 5)); }
[Fact] public void SearchJaggedMatrixThrowsOnMatrixWithNoRows() { int[][] mat = new int[0][]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_445.SearchJaggedMatrix(mat, 5)); }
[Fact] public void SearchJaggedMatrixThrowsOnFirstRowEmpty() { int[][] mat = new int[][] { new int[0] }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_445.SearchJaggedMatrix(mat, 5)); }

    }
}
