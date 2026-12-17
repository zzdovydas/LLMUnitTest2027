using Xunit;

namespace focal.Tests
{
    public class Method_id_425Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_425.BinarySearchIterative(arr, 1)); Assert.NotNull(exception); }
[Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int result = Method_id_425.BinarySearchIterative(arr, 42); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementMatchReturnsZero() { int[] arr = new int[] { 7 }; int result = Method_id_425.BinarySearchIterative(arr, 7); Assert.Equal(0, result); }
[Fact] public void TestSingleElementTargetBelowReturnsMinusOne() { int[] arr = new int[] { 7 }; int result = Method_id_425.BinarySearchIterative(arr, 6); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementTargetAboveReturnsMinusOne() { int[] arr = new int[] { 7 }; int result = Method_id_425.BinarySearchIterative(arr, 8); Assert.Equal(-1, result); }
[Fact] public void TestMiddleElementReturnsItsIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 5); Assert.Equal(2, result); }
[Fact] public void TestFirstElementReturnsZero() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 1); Assert.Equal(0, result); }
[Fact] public void TestLastElementReturnsLastIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 9); Assert.Equal(4, result); }
[Fact] public void TestMissingValueBelowRangeReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 0); Assert.Equal(-1, result); }
[Fact] public void TestMissingValueAboveRangeReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 10); Assert.Equal(-1, result); }
[Fact] public void TestMissingValueBetweenElementsReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 4); Assert.Equal(-1, result); }
[Fact] public void TestIntegerBoundaryValuesReturnCorrectIndices() { int[] arr = new int[] { int.MinValue, -1, 0, int.MaxValue }; int minimumIndex = Method_id_425.BinarySearchIterative(arr, int.MinValue); int maximumIndex = Method_id_425.BinarySearchIterative(arr, int.MaxValue); Assert.Equal(0, minimumIndex); Assert.Equal(3, maximumIndex); }

    }
}
