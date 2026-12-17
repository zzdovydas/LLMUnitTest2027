using Xunit;

namespace focal.Tests
{
    public class Method_id_447Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementArray() { int[] arr = new int[] { 5 }; int n = 1; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 5 }, result); }
[Fact] internal void TestAlreadySortedArray() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int n = 5; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestReverseSortedArray() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int n = 5; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestUnsortedArray() { int[] arr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int n = 8; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, result); }
[Fact] internal void TestArrayWithDuplicates() { int[] arr = new int[] { 4, 2, 2, 8, 3, 3, 1 }; int n = 7; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 2, 2, 3, 3, 4, 8 }, result); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] arr = new int[] { 1, 2 }; int n = 2; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsReversed() { int[] arr = new int[] { 2, 1 }; int n = 2; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -3, 5, -1, 0, 2, -4 }; int n = 6; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { -4, -3, -1, 0, 2, 5 }, result); }
[Fact] internal void TestArrayWithAllSameElements() { int[] arr = new int[] { 7, 7, 7, 7 }; int n = 4; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] internal void TestPartialSortWithSmallerN() { int[] arr = new int[] { 5, 3, 8, 1, 9 }; int n = 3; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 3, 5, 8, 1, 9 }, result); }
[Fact] internal void TestElementGreaterThanSortedButNotSmallest() { int[] arr = new int[] { 1, 3, 2 }; int n = 3; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { 1, 2, 3 }, result); }
[Fact] internal void TestEmptyArrayWithZeroN() { int[] arr = new int[] { }; int n = 0; int[] result = Method_id_447.performInsertionSort(arr, n); Assert.Equal(new int[] { }, result); }

    }
}
