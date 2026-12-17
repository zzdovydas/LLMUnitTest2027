using Xunit;

namespace focal.Tests
{
    public class Method_id_505Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetFoundInMiddle() { int[] arr = {1, 3, 5, 7, 9}; int target = 5; int expectedIndex = 2; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetFoundAtBeginning() { int[] arr = {1, 3, 5}; int target = 1; int expectedIndex = 0; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetFoundAtEnd() { int[] arr = {1, 3, 5}; int target = 5; int expectedIndex = 2; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetNotFoundEmptyArray() { int[] arr = {}; int target = 5; int expectedIndex = -1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetNotFoundSingleElementArray() { int[] arr = {10}; int target = 5; int expectedIndex = -1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetFoundSingleElementArray() { int[] arr = {10}; int target = 10; int expectedIndex = 0; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetNotFoundSmallerThanFirstElement() { int[] arr = {5, 10, 15}; int target = 1; int expectedIndex = -1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetNotFoundLargerThanLastElement() { int[] arr = {5, 10, 15}; int target = 20; int expectedIndex = -1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetNotFoundBetweenElements() { int[] arr = {5, 10, 15}; int target = 7; int expectedIndex = -1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetFoundInEvenLengthArray() { int[] arr = {2, 4, 6, 8}; int target = 6; int expectedIndex = 2; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestTargetFoundInOddLengthArray() { int[] arr = {2, 4, 6, 8, 10}; int target = 6; int expectedIndex = 2; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestArrayWithNegativeNumbersTargetFound() { int[] arr = {-10, -5, 0, 5, 10}; int target = -5; int expectedIndex = 1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestArrayWithNegativeNumbersTargetNotFound() { int[] arr = {-10, -5, 0, 5, 10}; int target = -7; int expectedIndex = -1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestArrayWithMixedNumbersTargetFound() { int[] arr = {-5, 0, 5, 10}; int target = 0; int expectedIndex = 1; int actualIndex = Method_id_505.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void TestArrayWithDuplicateElementsTargetFound() { int[] arr = {1, 2, 2, 2, 3}; int target = 2; int actualIndex = Method_id_505.Search(arr, target); Assert.True(actualIndex == 1 || actualIndex == 2 || actualIndex == 3); }

    }
}
