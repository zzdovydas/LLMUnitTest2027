using Xunit;

namespace focal.Tests
{
    public class Method_id_426Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestFoundElementInMiddleReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 0, arr.Length); Assert.Equal(2, result); }
[Fact] internal void TestFoundElementAtBeginningReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, arr.Length); Assert.Equal(0, result); }
[Fact] internal void TestFoundElementAtEndReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 9, 0, arr.Length); Assert.Equal(4, result); }
[Fact] internal void TestElementNotFoundReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 4, 0, arr.Length); Assert.Equal(-1, result); }
[Fact] internal void TestElementLessThanAllReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 0, 0, arr.Length); Assert.Equal(-1, result); }
[Fact] internal void TestElementGreaterThanAllReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 10, 0, arr.Length); Assert.Equal(-1, result); }
[Fact] internal void TestEmptyRangeReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 2, 2); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementFoundReturnsIndex() { int[] arr = new int[] { 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 0, 1); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementNotFoundReturnsNegativeOne() { int[] arr = new int[] { 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 3, 0, 1); Assert.Equal(-1, result); }
[Fact] internal void TestTwoElementsFoundFirstReturnsIndex() { int[] arr = new int[] { 3, 7 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 3, 0, 2); Assert.Equal(0, result); }
[Fact] internal void TestTwoElementsFoundSecondReturnsIndex() { int[] arr = new int[] { 3, 7 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 7, 0, 2); Assert.Equal(1, result); }
[Fact] internal void TestSearchInLeftHalfReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9, 11, 13 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 3, 0, arr.Length); Assert.Equal(1, result); }
[Fact] internal void TestSearchInRightHalfReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9, 11, 13 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 11, 0, arr.Length); Assert.Equal(5, result); }
[Fact] internal void TestLowGreaterThanHighReturnsNegativeOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 3, 1); Assert.Equal(-1, result); }

    }
}
