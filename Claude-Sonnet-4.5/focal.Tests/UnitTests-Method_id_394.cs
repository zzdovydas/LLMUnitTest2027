using Xunit;

namespace focal.Tests
{
    public class Method_id_394Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { int[] array = new int[0]; int[] result = Method_id_394.selectionSort(array); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { int[] array = new int[] { 5 }; int[] result = Method_id_394.selectionSort(array); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestReverseSortedArrayGetsSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestUnsortedArrayGetsSorted() { int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, result); }
[Fact] internal void TestArrayWithDuplicatesGetsSorted() { int[] array = new int[] { 5, 2, 8, 2, 9, 1, 5 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 1, 2, 2, 5, 5, 8, 9 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersGetsSorted() { int[] array = new int[] { -3, -1, -4, -2 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { -4, -3, -2, -1 }, result); }
[Fact] internal void TestArrayWithMixedPositiveAndNegativeGetsSorted() { int[] array = new int[] { 3, -1, 4, -5, 2 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { -5, -1, 2, 3, 4 }, result); }
[Fact] internal void TestTwoElementArrayUnsortedGetsSorted() { int[] array = new int[] { 2, 1 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementArraySortedRemainsSorted() { int[] array = new int[] { 1, 2 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestArrayWithAllSameElementsRemainsUnchanged() { int[] array = new int[] { 7, 7, 7, 7 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] internal void TestArrayWithZeroValues() { int[] array = new int[] { 0, -1, 1, 0, 2 }; int[] result = Method_id_394.selectionSort(array); Assert.Equal(new int[] { -1, 0, 0, 1, 2 }, result); }

    }
}
