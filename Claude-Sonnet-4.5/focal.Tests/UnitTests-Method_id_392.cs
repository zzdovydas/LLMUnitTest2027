using Xunit;

namespace focal.Tests
{
    public class Method_id_392Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { int[] array = new int[0]; int[] result = Method_id_392.insertionSort(array); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { int[] array = new int[] { 5 }; int[] result = Method_id_392.insertionSort(array); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestTwoElementsAlreadySortedReturnsSameOrder() { int[] array = new int[] { 1, 2 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsUnsortedReturnsSortedArray() { int[] array = new int[] { 2, 1 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestMultipleElementsUnsortedReturnsSortedArray() { int[] array = new int[] { 5, 2, 8, 1, 9 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, result); }
[Fact] internal void TestMultipleElementsAlreadySortedReturnsSameArray() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestMultipleElementsReverseSortedReturnsSortedArray() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicateElementsReturnsSortedArray() { int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 5, 6, 9 }, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsSameArray() { int[] array = new int[] { 7, 7, 7, 7, 7 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsSortedArray() { int[] array = new int[] { -5, 3, -1, 7, -9 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { -9, -5, -1, 3, 7 }, result); }
[Fact] internal void TestArrayWithZeroReturnsSortedArray() { int[] array = new int[] { 0, -1, 1, -2, 2 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { -2, -1, 0, 1, 2 }, result); }
[Fact] internal void TestLargeArrayReturnsSortedArray() { int[] array = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 }; int[] result = Method_id_392.insertionSort(array); Assert.Equal(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, result); }
[Fact] internal void TestArrayModifiesOriginalArray() { int[] array = new int[] { 3, 1, 2 }; int[] result = Method_id_392.insertionSort(array); Assert.Same(array, result); Assert.Equal(new int[] { 1, 2, 3 }, array); }

    }
}
