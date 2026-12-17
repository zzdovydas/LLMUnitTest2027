using Xunit;

namespace focal.Tests
{
    public class Method_id_497Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void QuickSortEmptyArrayReturnsSameArray() { var instance = new Method_id_497(); int[] input = new int[0]; int[] result = instance.QuickSort(input); Assert.Equal(input, result); }
[Fact] public void QuickSortSingleElementArrayReturnsSameArray() { var instance = new Method_id_497(); int[] input = new int[] { 42 }; int[] result = instance.QuickSort(input); Assert.Equal(input, result); }
[Fact] public void QuickSortAlreadySortedReturnsSorted() { var instance = new Method_id_497(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void QuickSortReverseSortedReturnsSorted() { var instance = new Method_id_497(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void QuickSortAllEqualElementsReturnsSameArray() { var instance = new Method_id_497(); int[] input = new int[] { 7, 7, 7, 7, 7 }; int[] result = instance.QuickSort(input); Assert.Equal(input, result); }
[Fact] public void QuickSortWithNegativeNumbersSortsCorrectly() { var instance = new Method_id_497(); int[] input = new int[] { -1, -3, -2, 0, 2, 1 }; int[] expected = new int[] { -3, -2, -1, 0, 1, 2 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void QuickSortWithDuplicatesSortsCorrectly() { var instance = new Method_id_497(); int[] input = new int[] { 5, 3, 8, 3, 9, 1, 5 }; int[] expected = new int[] { 1, 3, 3, 5, 5, 8, 9 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }

    }
}
