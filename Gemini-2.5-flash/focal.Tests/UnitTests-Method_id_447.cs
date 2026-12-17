using Xunit;

namespace focal.Tests
{
    public class Method_id_447Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PerformInsertionSortHandlesEmptyArray() { int[] A = new int[0]; int n = 0; int[] expected = new int[0]; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesSingleElementArray() { int[] A = new int[] { 5 }; int n = 1; int[] expected = new int[] { 5 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesAlreadySortedArrayEvenLength() { int[] A = new int[] { 1, 2, 3, 4 }; int n = 4; int[] expected = new int[] { 1, 2, 3, 4 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesAlreadySortedArrayOddLength() { int[] A = new int[] { 1, 2, 3 }; int n = 3; int[] expected = new int[] { 1, 2, 3 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesReverseSortedArrayEvenLength() { int[] A = new int[] { 4, 3, 2, 1 }; int n = 4; int[] expected = new int[] { 1, 2, 3, 4 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesReverseSortedArrayOddLength() { int[] A = new int[] { 3, 2, 1 }; int n = 3; int[] expected = new int[] { 1, 2, 3 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesArrayWithDuplicates() { int[] A = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int n = 8; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesArrayWithNegativeNumbers() { int[] A = new int[] { -5, 0, -2, 3 }; int n = 4; int[] expected = new int[] { -5, -2, 0, 3 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesArrayWithMixedNumbers() { int[] A = new int[] { 0, -1, 5, -2, 3 }; int n = 5; int[] expected = new int[] { -2, -1, 0, 3, 5 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesTwoElementsUnsorted() { int[] A = new int[] { 2, 1 }; int n = 2; int[] expected = new int[] { 1, 2 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesTwoElementsSorted() { int[] A = new int[] { 1, 2 }; int n = 2; int[] expected = new int[] { 1, 2 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortHandlesAllIdenticalElements() { int[] A = new int[] { 7, 7, 7, 7 }; int n = 4; int[] expected = new int[] { 7, 7, 7, 7 }; int[] actual = Method_id_447.performInsertionSort(A, n); Assert.Equal(expected, actual); }
[Fact] public void PerformInsertionSortThrowsNullReferenceExceptionForNullArray() { int[] A = null; int n = 5; Assert.Throws<NullReferenceException>(() => Method_id_447.performInsertionSort(A, n)); }

    }
}
