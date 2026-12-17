using Xunit;

namespace focal.Tests
{
    public class Method_id_445Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetFoundAtMiddleReturnsTrue() { int[][] mat = new int[][] { new int[] {1, 3, 5}, new int[] {7, 9, 11}, new int[] {13, 15, 17} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 9); Assert.True(result); }
[Fact] public void TestTargetSmallerThanMiddleFoundReturnsTrue() { int[][] mat = new int[][] { new int[] {1, 3, 5}, new int[] {7, 9, 11}, new int[] {13, 15, 17} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 1); Assert.True(result); }
[Fact] public void TestTargetLargerThanMiddleFoundReturnsTrue() { int[][] mat = new int[][] { new int[] {1, 3, 5}, new int[] {7, 9, 11}, new int[] {13, 15, 17} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 17); Assert.True(result); }
[Fact] public void TestTargetNotPresentReturnsFalse() { int[][] mat = new int[][] { new int[] {1, 3, 5}, new int[] {7, 9, 11}, new int[] {13, 15, 17} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 8); Assert.False(result); }
[Fact] public void TestTargetLessThanAllReturnsFalse() { int[][] mat = new int[][] { new int[] {1, 3, 5}, new int[] {7, 9, 11} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 0); Assert.False(result); }
[Fact] public void TestTargetGreaterThanAllReturnsFalse() { int[][] mat = new int[][] { new int[] {1, 3, 5}, new int[] {7, 9, 11} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 100); Assert.False(result); }
[Fact] public void TestSingleElementFoundReturnsTrue() { int[][] mat = new int[][] { new int[] {5} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 5); Assert.True(result); }
[Fact] public void TestSingleElementNotFoundReturnsFalse() { int[][] mat = new int[][] { new int[] {5} }; bool result = Method_id_445.SearchJaggedMatrix(mat, 3); Assert.False(result); }
[Fact] public void TestEmptyMatrixThrowsIndexOutOfRangeException() { int[][] mat = new int[0][]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_445.SearchJaggedMatrix(mat, 1)); }
[Fact] public void TestEmptyFirstRowReturnsFalse() { int[][] mat = new int[][] { new int[0] }; Assert.Throws<DivideByZeroException>(() => Method_id_445.SearchJaggedMatrix(mat, 1)); }
[Fact] public void TestNullMatrixThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_445.SearchJaggedMatrix(null, 1)); }

    }
}
