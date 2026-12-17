using Xunit;

namespace focal.Tests
{
    public class Method_id_8Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSelectionSortNullInputThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_8.Selection_Sort(arr)); }
[Fact] public void TestSelectionSortEmptyArrayNoChange() { int[] arr = new int[0]; Method_id_8.Selection_Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSelectionSortSingleElementArrayNoChange() { int[] arr = {5}; int[] expected = {5}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortAlreadySortedArrayNoChange() { int[] arr = {1, 2, 3, 4}; int[] expected = {1, 2, 3, 4}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortReverseSortedArraySortsCorrectly() { int[] arr = {4, 3, 2, 1}; int[] expected = {1, 2, 3, 4}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortUnsortedArraySortsCorrectly() { int[] arr = {5, 2, 8, 1, 0}; int[] expected = {0, 1, 2, 5, 8}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortArrayWithDuplicatesSortsCorrectly() { int[] arr = {5, 2, 8, 2, 0}; int[] expected = {0, 2, 2, 5, 8}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortArrayWithNegativeNumbersSortsCorrectly() { int[] arr = {-5, -2, -8, -1}; int[] expected = {-8, -5, -2, -1}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortArrayWithMixedNumbersSortsCorrectly() { int[] arr = {3, 0, -2, 1, -5}; int[] expected = {-5, -2, 0, 1, 3}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSelectionSortLargeArraySortsCorrectly() { int[] arr = {9, 2, 7, 1, 6, 3, 8, 0, 5, 4, 10, -1, 100, -50}; int[] expected = {-50, -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 100}; Method_id_8.Selection_Sort(arr); Assert.Equal(expected, arr); }

    }
}
