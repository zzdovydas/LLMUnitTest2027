using Xunit;

namespace focal.Tests
{
    public class Method_id_394Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortingEmptyArrayReturnsEmptyArray() { int[] array = new int[0]; int[] result = Method_id_394.selectionSort(array); Assert.Empty(result); }
[Fact] public void TestSortingSingleElementArrayReturnsSameArray() { int[] array = {42}; int[] result = Method_id_394.selectionSort(array); Assert.Single(result); Assert.Equal(42, result[0]); }
[Fact] public void TestSortingAlreadySortedArrayReturnsSameSortedArray() { int[] array = {1, 2, 3, 4, 5}; int[] expected = {1, 2, 3, 4, 5}; int[] result = Method_id_394.selectionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestSortingReverseSortedArrayReturnsCorrectlySortedArray() { int[] array = {5, 4, 3, 2, 1}; int[] expected = {1, 2, 3, 4, 5}; int[] result = Method_id_394.selectionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestSortingArrayWithDuplicateElements() { int[] array = {3, 1, 4, 1, 5, 9, 2, 6}; int[] expected = {1, 1, 2, 3, 4, 5, 6, 9}; int[] result = Method_id_394.selectionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestSortingArrayWithNegativeNumbers() { int[] array = {-5, 0, -2, 3}; int[] expected = {-5, -2, 0, 3}; int[] result = Method_id_394.selectionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestSortingArrayWithMixedPositiveNegativeAndZeroNumbers() { int[] array = {3, -1, 0, 2, -5}; int[] expected = {-5, -1, 0, 2, 3}; int[] result = Method_id_394.selectionSort(array); Assert.Equal(expected, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_394.selectionSort(array)); }

    }
}
