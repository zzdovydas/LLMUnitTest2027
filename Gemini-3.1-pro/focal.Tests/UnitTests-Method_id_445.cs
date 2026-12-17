using Xunit;

namespace focal.Tests
{
    public class Method_id_445Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchJaggedMatrixTargetExistsReturnsTrue() { int[][] mat = new int[][] { new int[] { 1, 3, 5, 7 }, new int[] { 10, 11, 16, 20 }, new int[] { 23, 30, 34, 60 } }; int target = 3; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixTargetDoesNotExistReturnsFalse() { int[][] mat = new int[][] { new int[] { 1, 3, 5, 7 }, new int[] { 10, 11, 16, 20 }, new int[] { 23, 30, 34, 60 } }; int target = 13; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixTargetSmallerThanAllReturnsFalse() { int[][] mat = new int[][] { new int[] { 1, 3, 5, 7 }, new int[] { 10, 11, 16, 20 }, new int[] { 23, 30, 34, 60 } }; int target = 0; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixTargetLargerThanAllReturnsFalse() { int[][] mat = new int[][] { new int[] { 1, 3, 5, 7 }, new int[] { 10, 11, 16, 20 }, new int[] { 23, 30, 34, 60 } }; int target = 99; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] public void SearchJaggedMatrixOneElementTargetExistsReturnsTrue() { int[][] mat = new int[][] { new int[] { 5 } }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] public void SearchJaggedMatrixOneElementTargetDoesNotExistReturnsFalse() { int[][] mat = new int[][] { new int[] { 5 } }; int target = 10; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }

    }
}
