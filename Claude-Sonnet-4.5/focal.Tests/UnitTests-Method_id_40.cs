using Xunit;

namespace focal.Tests
{
    public class Method_id_40Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestInsertionSortWithUnsortedArray() { int[] array = new int[] { 5, 2, 8, 1, 9 }; int[] expected = new int[] { 1, 2, 5, 8, 9 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithSortedArray() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithReverseSortedArray() { int[] array = new int[] { 9, 7, 5, 3, 1 }; int[] expected = new int[] { 1, 3, 5, 7, 9 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithSingleElement() { int[] array = new int[] { 42 }; int[] expected = new int[] { 42 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithTwoElements() { int[] array = new int[] { 5, 3 }; int[] expected = new int[] { 3, 5 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithDuplicateElements() { int[] array = new int[] { 4, 2, 4, 1, 2 }; int[] expected = new int[] { 1, 2, 2, 4, 4 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithNegativeNumbers() { int[] array = new int[] { -5, 3, -1, 0, 2 }; int[] expected = new int[] { -5, -1, 0, 2, 3 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithAllSameElements() { int[] array = new int[] { 7, 7, 7, 7 }; int[] expected = new int[] { 7, 7, 7, 7 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortWithTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; int[] expected = new int[] { 1, 2 }; Method_id_40.InsertionSort(array); Assert.Equal(expected, array); }
[Fact] internal void TestInsertionSortModifiesOriginalArray() { int[] array = new int[] { 3, 1, 2 }; Method_id_40.InsertionSort(array); Assert.True(array[0] <= array[1] && array[1] <= array[2]); }

    }
}
