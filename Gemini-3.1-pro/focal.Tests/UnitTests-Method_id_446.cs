using Xunit;

namespace focal.Tests
{
    public class Method_id_446Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetExistsInMatrixReturnsTrue() { int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } }; int target = 3; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] public void TestTargetDoesNotExistInMatrixReturnsFalse() { int[,] mat = new int[,] { { 1, 3, 5, 7 }, { 10, 11, 16, 20 }, { 23, 30, 34, 60 } }; int target = 13; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] public void TestTargetSmallerThanAllElementsReturnsFalse() { int[,] mat = new int[,] { { 10, 20 }, { 30, 40 } }; int target = 5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] public void TestTargetLargerThanAllElementsReturnsFalse() { int[,] mat = new int[,] { { 10, 20 }, { 30, 40 } }; int target = 50; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] public void TestTargetAtFirstPositionReturnsTrue() { int[,] mat = new int[,] { { 10, 20 }, { 30, 40 } }; int target = 10; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] public void TestTargetAtLastPositionReturnsTrue() { int[,] mat = new int[,] { { 10, 20 }, { 30, 40 } }; int target = 40; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] public void TestTargetInOneByOneMatrixReturnsTrue() { int[,] mat = new int[,] { { 5 } }; int target = 5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.True(result); }
[Fact] public void TestTargetNotInOneByOneMatrixReturnsFalse() { int[,] mat = new int[,] { { 5 } }; int target = 10; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] public void TestEmptyMatrixReturnsFalse() { int[,] mat = new int[0, 0]; int target = 5; bool result = Method_id_446.Search2DMatrix(mat, target); Assert.False(result); }
[Fact] public void TestNullMatrixThrowsNullReferenceException() { int[,] mat = null; int target = 5; Assert.Throws<NullReferenceException>(() => Method_id_446.Search2DMatrix(mat, target)); }

    }
}
