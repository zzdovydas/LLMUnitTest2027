using Xunit;

namespace focal.Tests
{
    public class Method_id_448Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { int[] arr = new int[0]; int[] result = Method_id_448.performSelectionSort(arr); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { int[] arr = new int[] { 5 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestTwoElementsAlreadySortedReturnsSameOrder() { int[] arr = new int[] { 1, 2 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsUnsortedReturnsSortedArray() { int[] arr = new int[] { 2, 1 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestMultipleElementsUnsortedReturnsSortedArray() { int[] arr = new int[] { 5, 3, 8, 1, 2 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, result); }
[Fact] internal void TestMultipleElementsAlreadySortedReturnsSameArray() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestMultipleElementsReverseSortedReturnsSortedArray() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsSortedArray() { int[] arr = new int[] { 3, 1, 3, 2, 1 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsSortedArray() { int[] arr = new int[] { -5, 3, -1, 0, 2 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsSameArray() { int[] arr = new int[] { 7, 7, 7, 7 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] internal void TestArrayWithMinAndMaxIntReturnsSortedArray() { int[] arr = new int[] { int.MaxValue, 0, int.MinValue }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, result); }
[Fact] internal void TestLargeArrayReturnsSortedArray() { int[] arr = new int[] { 9, 7, 5, 11, 12, 2, 14, 3, 10, 6 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 2, 3, 5, 6, 7, 9, 10, 11, 12, 14 }, result); }

    }
}
