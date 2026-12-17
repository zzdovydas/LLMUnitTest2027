using Xunit;

namespace focal.Tests
{
    public class Method_id_425Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestFindElementInMiddleReturnsCorrectIndex() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_425.BinarySearchIterative(arr, 3); Assert.Equal(2, result); }
[Fact] internal void TestFindElementAtStartReturnsZero() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_425.BinarySearchIterative(arr, 1); Assert.Equal(0, result); }
[Fact] internal void TestFindElementAtEndReturnsLastIndex() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_425.BinarySearchIterative(arr, 5); Assert.Equal(4, result); }
[Fact] internal void TestElementNotFoundReturnsMinusOne() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_425.BinarySearchIterative(arr, 6); Assert.Equal(-1, result); }
[Fact] internal void TestElementSmallerThanAllReturnsMinusOne() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_425.BinarySearchIterative(arr, 0); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementArrayFoundReturnsZero() { int[] arr = new int[] {5}; int result = Method_id_425.BinarySearchIterative(arr, 5); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayNotFoundReturnsMinusOne() { int[] arr = new int[] {5}; int result = Method_id_425.BinarySearchIterative(arr, 3); Assert.Equal(-1, result); }
[Fact] internal void TestTwoElementArrayFirstElementReturnsZero() { int[] arr = new int[] {1, 3}; int result = Method_id_425.BinarySearchIterative(arr, 1); Assert.Equal(0, result); }
[Fact] internal void TestTwoElementArraySecondElementReturnsOne() { int[] arr = new int[] {1, 3}; int result = Method_id_425.BinarySearchIterative(arr, 3); Assert.Equal(1, result); }
[Fact] internal void TestTwoElementArrayNotFoundReturnsMinusOne() { int[] arr = new int[] {1, 3}; int result = Method_id_425.BinarySearchIterative(arr, 2); Assert.Equal(-1, result); }
[Fact] internal void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[] {}; int result = Method_id_425.BinarySearchIterative(arr, 1); Assert.Equal(-1, result); }
[Fact] internal void TestLargeArrayElementFoundReturnsCorrectIndex() { int[] arr = new int[] {1, 5, 10, 15, 20, 25, 30, 35, 40}; int result = Method_id_425.BinarySearchIterative(arr, 25); Assert.Equal(5, result); }
[Fact] internal void TestLargeArrayElementNotFoundReturnsMinusOne() { int[] arr = new int[] {1, 5, 10, 15, 20, 25, 30, 35, 40}; int result = Method_id_425.BinarySearchIterative(arr, 22); Assert.Equal(-1, result); }
[Fact] internal void TestNegativeNumbersFoundReturnsCorrectIndex() { int[] arr = new int[] {-10, -5, 0, 5, 10}; int result = Method_id_425.BinarySearchIterative(arr, -5); Assert.Equal(1, result); }
[Fact] internal void TestNegativeNumbersNotFoundReturnsMinusOne() { int[] arr = new int[] {-10, -5, 0, 5, 10}; int result = Method_id_425.BinarySearchIterative(arr, -7); Assert.Equal(-1, result); }

    }
}
