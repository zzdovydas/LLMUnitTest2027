using Xunit;

namespace focal.Tests
{
    public class Method_id_425Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetFoundAtMiddleIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int num = 5; int expected = 2; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestTargetFoundAtFirstIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int num = 1; int expected = 0; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestTargetFoundAtLastIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int num = 9; int expected = 4; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int num = 4; int expected = -1; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestTargetLessThanFirstElementReturnsMinusOne() { int[] arr = new int[] { 10, 20, 30 }; int num = 5; int expected = -1; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestTargetGreaterThanLastElementReturnsMinusOne() { int[] arr = new int[] { 10, 20, 30 }; int num = 35; int expected = -1; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int num = 5; int expected = -1; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementArrayTargetFound() { int[] arr = new int[] { 42 }; int num = 42; int expected = 0; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementArrayTargetNotFound() { int[] arr = new int[] { 42 }; int num = 10; int expected = -1; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestEvenLengthArrayTargetFoundLeftHalf() { int[] arr = new int[] { 2, 4, 6, 8 }; int num = 4; int expected = 1; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestEvenLengthArrayTargetFoundRightHalf() { int[] arr = new int[] { 2, 4, 6, 8 }; int num = 6; int expected = 2; int result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(expected, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; int num = 5; Action act = () => Method_id_425.BinarySearchIterative(arr, num); Assert.Throws<NullReferenceException>(act); }

    }
}
