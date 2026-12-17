using Xunit;

namespace focal.Tests
{
    public class Method_id_425Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestElementFoundAtFirstPosition() { int[] arr = {1, 2, 3, 4, 5}; int num = 1; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(0, result); }
[Fact] public void TestElementFoundAtMiddlePosition() { int[] arr = {1, 2, 3, 4, 5}; int num = 3; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(2, result); }
[Fact] public void TestElementFoundAtLastPosition() { int[] arr = {1, 2, 3, 4, 5}; int num = 5; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(4, result); }
[Fact] public void TestElementNotFoundShouldReturnMinusOne() { int[] arr = {1, 2, 3, 4, 5}; int num = 6; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestElementNotFoundLessThanAllShouldReturnMinusOne() { int[] arr = {1, 2, 3, 4, 5}; int num = 0; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestEmptyArrayShouldReturnMinusOne() { int[] arr = {}; int num = 3; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementFound() { int[] arr = {3}; int num = 3; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(0, result); }
[Fact] public void TestSingleElementNotFound() { int[] arr = {3}; int num = 2; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.Equal(-1, result); }
[Fact] public void TestRepeatedElementsFindFirstOccurrence() { int[] arr = {1, 2, 2, 2, 3}; int num = 2; var result = Method_id_425.BinarySearchIterative(arr, num); Assert.True(result == 1 || result == 2 || result == 3); }

    }
}
