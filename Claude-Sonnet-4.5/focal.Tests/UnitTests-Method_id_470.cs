using Xunit;

namespace focal.Tests
{
    public class Method_id_470Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPartitionWithSingleElement() { int[] array = new int[] { 5 }; int result = Method_id_470.partition(array, 0, 0); Assert.Equal(1, result); Assert.Equal(5, array[0]); }
[Fact] internal void TestPartitionWithTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; int result = Method_id_470.partition(array, 0, 1); Assert.True(result >= 0 && result <= 2); Assert.True(array[0] <= array[1]); }
[Fact] internal void TestPartitionWithTwoElementsNeedSwap() { int[] array = new int[] { 2, 1 }; int result = Method_id_470.partition(array, 0, 1); Assert.True(result >= 0 && result <= 2); }
[Fact] internal void TestPartitionWithThreeElementsSorted() { int[] array = new int[] { 1, 2, 3 }; int result = Method_id_470.partition(array, 0, 2); Assert.True(result >= 1 && result <= 3); }
[Fact] internal void TestPartitionWithThreeElementsReverseSorted() { int[] array = new int[] { 3, 2, 1 }; int result = Method_id_470.partition(array, 0, 2); Assert.True(result >= 0 && result <= 3); }
[Fact] internal void TestPartitionWithAllSameElements() { int[] array = new int[] { 5, 5, 5, 5, 5 }; int result = Method_id_470.partition(array, 0, 4); Assert.Equal(5, result); Assert.All(array, item => Assert.Equal(5, item)); }
[Fact] internal void TestPartitionWithUnsortedArray() { int[] array = new int[] { 3, 7, 8, 5, 2, 1, 9, 5, 4 }; int result = Method_id_470.partition(array, 0, 8); Assert.True(result >= 0 && result <= 9); }
[Fact] internal void TestPartitionWithSubrangeLeftHalf() { int[] array = new int[] { 9, 5, 3, 7, 2, 8, 1, 6, 4 }; int result = Method_id_470.partition(array, 0, 4); Assert.True(result >= 0 && result <= 5); }
[Fact] internal void TestPartitionWithSubrangeRightHalf() { int[] array = new int[] { 1, 2, 3, 9, 7, 5, 8, 6, 4 }; int result = Method_id_470.partition(array, 3, 8); Assert.True(result >= 3 && result <= 9); }
[Fact] internal void TestPartitionWithNegativeNumbers() { int[] array = new int[] { -3, -1, -5, -2, -4 }; int result = Method_id_470.partition(array, 0, 4); Assert.True(result >= 0 && result <= 5); }
[Fact] internal void TestPartitionWithMixedPositiveAndNegative() { int[] array = new int[] { -5, 3, -2, 7, -1, 4 }; int result = Method_id_470.partition(array, 0, 5); Assert.True(result >= 0 && result <= 6); }
[Fact] internal void TestPartitionWithDuplicateElements() { int[] array = new int[] { 4, 2, 7, 2, 9, 2, 1 }; int result = Method_id_470.partition(array, 0, 6); Assert.True(result >= 0 && result <= 7); }
[Fact] internal void TestPartitionEnsuresElementsPartitioned() { int[] array = new int[] { 6, 2, 8, 4, 10, 1, 3 }; int pivotIndex = Method_id_470.partition(array, 0, 6); int pivot = array[(0 + 6) / 2]; for (int i = 0; i < pivotIndex; i++) { Assert.True(array[i] <= pivot || i >= pivotIndex); } for (int i = pivotIndex; i <= 6; i++) { Assert.True(array[i] >= pivot || i < pivotIndex); } }
[Fact] internal void TestPartitionWithLargeArray() { int[] array = new int[] { 50, 30, 20, 10, 40, 60, 70, 80, 90, 100 }; int result = Method_id_470.partition(array, 0, 9); Assert.True(result >= 0 && result <= 10); }
[Fact] internal void TestPartitionReturnsCorrectPivotPosition() { int[] array = new int[] { 5, 3, 7, 2, 8, 1, 9 }; int result = Method_id_470.partition(array, 0, 6); Assert.True(result > 0 && result < 7); }

    }
}
