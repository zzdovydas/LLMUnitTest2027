using Xunit;

namespace focal.Tests
{
    public class Method_id_426Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMiddleElementFoundReturnsMiddleIndex() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 3, 0, 4); Assert.Equal(2, result); }
[Fact] public void TestFirstElementFoundAfterGoingLeftReturnsZero() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, 4); Assert.Equal(0, result); }
[Fact] public void TestLastElementFoundAfterGoingRightReturnsLastIndex() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 0, 5); Assert.Equal(4, result); }
[Fact] public void TestLowEqualsHighReturnsMinusOne() { int[] arr = new int[] { 1, 2, 3 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, 0); Assert.Equal(-1, result); }
[Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, 0); Assert.Equal(-1, result); }
[Fact] public void TestLowGreaterThanHighReturnsMinusOne() { int[] arr = new int[] { 1, 2, 3 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 2, 2, 1); Assert.Equal(-1, result); }
[Fact] public void TestNumberGreaterThanAllElementsReturnsMinusOne() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 10, 0, 4); Assert.Equal(-1, result); }
[Fact] public void TestNumberSmallerThanAllElementsReturnsMinusOne() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 0, 0, 4); Assert.Equal(-1, result); }
[Fact] public void TestNumberBetweenElementsReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 4, 0, 4); Assert.Equal(-1, result); }

    }
}
