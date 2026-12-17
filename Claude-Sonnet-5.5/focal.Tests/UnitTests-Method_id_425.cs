using Xunit;

namespace focal.Tests
{
    public class Method_id_425Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int result = Method_id_425.BinarySearchIterative(arr, 5); Assert.Equal(-1, result); }
[Fact] public void TestElementFoundInMiddle() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 5); Assert.Equal(2, result); }
[Fact] public void TestElementFoundInLeftHalf() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 1); Assert.Equal(0, result); }
[Fact] public void TestElementFoundInRightHalf() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 9); Assert.Equal(4, result); }
[Fact] public void TestElementSmallerThanAllReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 0); Assert.Equal(-1, result); }
[Fact] public void TestElementLargerThanAllReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 10); Assert.Equal(-1, result); }
[Fact] public void TestElementMissingBetweenValuesReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_425.BinarySearchIterative(arr, 4); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementFound() { int[] arr = new int[] { 4 }; int result = Method_id_425.BinarySearchIterative(arr, 4); Assert.Equal(0, result); }
[Fact] public void TestSingleElementNotFound() { int[] arr = new int[] { 4 }; int result = Method_id_425.BinarySearchIterative(arr, 5); Assert.Equal(-1, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_425.BinarySearchIterative(null, 1)); }

    }
}
