using Xunit;

namespace focal.Tests
{
    public class Method_id_392Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInsertionSortEmptyArray() { int[] array = new int[0]; int[] expected = new int[0]; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); Assert.Empty(result); }
[Fact] public void TestInsertionSortSingleElementArray() { int[] array = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortAlreadySortedArray() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortReverseSortedArray() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortArrayWithDuplicates() { int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortArrayWithNegativeNumbers() { int[] array = new int[] { -3, -1, -4, -2 }; int[] expected = new int[] { -4, -3, -2, -1 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortArrayWithMixedNumbers() { int[] array = new int[] { 0, -5, 3, 1, -2 }; int[] expected = new int[] { -5, -2, 0, 1, 3 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortGeneralCase() { int[] array = new int[] { 12, 11, 13, 5, 6 }; int[] expected = new int[] { 5, 6, 11, 12, 13 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestInsertionSortTwoElementsUnsorted() { int[] array = new int[] { 2, 1 }; int[] expected = new int[] { 1, 2 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(expected, result); }

    }
}
