using Xunit;

namespace focal.Tests
{
    public class Method_id_445Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestTargetFoundAtBeginning() { int[][] mat = new int[][] { new int[] { 1, 2, 3 }, new int[] { 4, 5, 6 }, new int[] { 7, 8, 9 } }; int target = 1; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetFoundAtEnd() { int[][] mat = new int[][] { new int[] { 1, 2, 3 }, new int[] { 4, 5, 6 }, new int[] { 7, 8, 9 } }; int target = 9; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetFoundInMiddle() { int[][] mat = new int[][] { new int[] { 1, 2, 3 }, new int[] { 4, 5, 6 }, new int[] { 7, 8, 9 } }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTargetNotFoundSmallerThanAll() { int[][] mat = new int[][] { new int[] { 1, 2, 3 }, new int[] { 4, 5, 6 }, new int[] { 7, 8, 9 } }; int target = 0; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestTargetNotFoundLargerThanAll() { int[][] mat = new int[][] { new int[] { 1, 2, 3 }, new int[] { 4, 5, 6 }, new int[] { 7, 8, 9 } }; int target = 10; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestTargetNotFoundInMiddleRange() { int[][] mat = new int[][] { new int[] { 1, 3, 5 }, new int[] { 7, 9, 11 }, new int[] { 13, 15, 17 } }; int target = 10; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestSingleElementMatrixTargetFound() { int[][] mat = new int[][] { new int[] { 5 } }; int target = 5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestSingleElementMatrixTargetNotFound() { int[][] mat = new int[][] { new int[] { 5 } }; int target = 3; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestSingleRowMatrixTargetFound() { int[][] mat = new int[][] { new int[] { 1, 2, 3, 4, 5 } }; int target = 3; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestSingleRowMatrixTargetNotFound() { int[][] mat = new int[][] { new int[] { 1, 2, 3, 4, 5 } }; int target = 6; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestSingleColumnMatrixTargetFound() { int[][] mat = new int[][] { new int[] { 1 }, new int[] { 2 }, new int[] { 3 }, new int[] { 4 }, new int[] { 5 } }; int target = 4; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestSingleColumnMatrixTargetNotFound() { int[][] mat = new int[][] { new int[] { 1 }, new int[] { 2 }, new int[] { 3 }, new int[] { 4 }, new int[] { 5 } }; int target = 6; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestMidValEqualsBranchTaken() { int[][] mat = new int[][] { new int[] { 10, 20, 30 }, new int[] { 40, 50, 60 } }; int target = 50; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestMidValGreaterThanTargetBranchTaken() { int[][] mat = new int[][] { new int[] { 10, 20, 30 }, new int[] { 40, 50, 60 } }; int target = 25; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestMidValLessThanTargetBranchTaken() { int[][] mat = new int[][] { new int[] { 10, 20, 30 }, new int[] { 40, 50, 60 } }; int target = 55; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.False(result); }
[Fact] internal void TestTwoElementMatrixTargetFoundFirst() { int[][] mat = new int[][] { new int[] { 1, 2 } }; int target = 1; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestTwoElementMatrixTargetFoundSecond() { int[][] mat = new int[][] { new int[] { 1, 2 } }; int target = 2; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestNegativeNumbers() { int[][] mat = new int[][] { new int[] { -10, -5, 0 }, new int[] { 5, 10, 15 } }; int target = -5; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }
[Fact] internal void TestDuplicateValues() { int[][] mat = new int[][] { new int[] { 1, 2, 2 }, new int[] { 3, 3, 4 } }; int target = 3; bool result = Method_id_445.SearchJaggedMatrix(mat, target); Assert.True(result); }

    }
}
