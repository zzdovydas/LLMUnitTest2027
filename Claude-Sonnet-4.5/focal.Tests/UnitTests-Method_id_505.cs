using Xunit;

namespace focal.Tests
{
    public class Method_id_505Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestTargetFoundAtBeginning() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_505.Search(arr, 1); Assert.Equal(0, result); }
[Fact] internal void TestTargetFoundAtMiddle() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_505.Search(arr, 3); Assert.Equal(2, result); }
[Fact] internal void TestTargetFoundAtEnd() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_505.Search(arr, 5); Assert.Equal(4, result); }
[Fact] internal void TestTargetNotFoundReturnsNegativeOne() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_505.Search(arr, 6); Assert.Equal(-1, result); }
[Fact] internal void TestTargetSmallerThanAllElementsReturnsNegativeOne() { int[] arr = new int[] {10, 20, 30, 40, 50}; int result = Method_id_505.Search(arr, 5); Assert.Equal(-1, result); }
[Fact] internal void TestTargetLargerThanAllElementsReturnsNegativeOne() { int[] arr = new int[] {1, 2, 3, 4, 5}; int result = Method_id_505.Search(arr, 10); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementArrayTargetFound() { int[] arr = new int[] {5}; int result = Method_id_505.Search(arr, 5); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayTargetNotFound() { int[] arr = new int[] {5}; int result = Method_id_505.Search(arr, 3); Assert.Equal(-1, result); }
[Fact] internal void TestTwoElementArrayTargetFoundFirst() { int[] arr = new int[] {1, 2}; int result = Method_id_505.Search(arr, 1); Assert.Equal(0, result); }
[Fact] internal void TestTwoElementArrayTargetFoundSecond() { int[] arr = new int[] {1, 2}; int result = Method_id_505.Search(arr, 2); Assert.Equal(1, result); }
[Fact] internal void TestTwoElementArrayTargetNotFound() { int[] arr = new int[] {1, 2}; int result = Method_id_505.Search(arr, 3); Assert.Equal(-1, result); }
[Fact] internal void TestEmptyArrayReturnsNegativeOne() { int[] arr = new int[] {}; int result = Method_id_505.Search(arr, 1); Assert.Equal(-1, result); }
[Fact] internal void TestTargetInLeftHalf() { int[] arr = new int[] {1, 2, 3, 4, 5, 6, 7}; int result = Method_id_505.Search(arr, 2); Assert.Equal(1, result); }
[Fact] internal void TestTargetInRightHalf() { int[] arr = new int[] {1, 2, 3, 4, 5, 6, 7}; int result = Method_id_505.Search(arr, 6); Assert.Equal(5, result); }
[Fact] internal void TestLargeArrayTargetFound() { int[] arr = new int[] {1, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50}; int result = Method_id_505.Search(arr, 25); Assert.Equal(5, result); }
[Fact] internal void TestLargeArrayTargetNotFound() { int[] arr = new int[] {1, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50}; int result = Method_id_505.Search(arr, 27); Assert.Equal(-1, result); }
[Fact] internal void TestNegativeNumbersTargetFound() { int[] arr = new int[] {-10, -5, 0, 5, 10}; int result = Method_id_505.Search(arr, -5); Assert.Equal(1, result); }
[Fact] internal void TestNegativeNumbersTargetNotFound() { int[] arr = new int[] {-10, -5, 0, 5, 10}; int result = Method_id_505.Search(arr, -3); Assert.Equal(-1, result); }

    }
}
