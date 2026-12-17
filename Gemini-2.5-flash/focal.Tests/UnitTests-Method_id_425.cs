using Xunit;

namespace focal.Tests
{
    public class Method_id_425Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsNotFound() { int[] arr = new int[0]; int num = 5; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestElementNotInArraySmallerThanAllReturnsNotFound() { int[] arr = {10, 20, 30, 40, 50}; int num = 5; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestElementNotInArrayLargerThanAllReturnsNotFound() { int[] arr = {10, 20, 30, 40, 50}; int num = 55; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestElementNotInArrayBetweenElementsReturnsNotFound() { int[] arr = {10, 20, 40, 50}; int num = 30; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestElementFoundAtFirstPosition() { int[] arr = {10, 20, 30, 40, 50}; int num = 10; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(0, result); }
[Fact] public void TestElementFoundAtLastPosition() { int[] arr = {10, 20, 30, 40, 50}; int num = 50; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(4, result); }
[Fact] public void TestElementFoundAtMiddlePosition() { int[] arr = {10, 20, 30, 40, 50}; int num = 30; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(2, result); }
[Fact] public void TestSingleElementArrayElementFound() { int[] arr = {100}; int num = 100; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayElementNotFound() { int[] arr = {100}; int num = 50; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestEvenLengthArrayElementFound() { int[] arr = {10, 20, 30, 40}; int num = 20; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(1, result); }
[Fact] public void TestOddLengthArrayElementFound() { int[] arr = {10, 20, 30, 40, 50}; int num = 30; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(2, result); }
[Fact] public void TestArrayWithNegativeNumbersAndZeroElementFound() { int[] arr = {-30, -20, -10, 0, 10, 20, 30}; int num = -10; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(2, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; int num = 5; Assert.Throws<NullReferenceException>(() => Method_id_425.BinarySearchIterative(arr, num)); }

    }
}
