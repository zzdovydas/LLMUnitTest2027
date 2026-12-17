using Xunit;

namespace focal.Tests
{
    public class Method_id_497Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var sorter = new Method_id_497(); int[] input = new int[0]; int[] result = sorter.QuickSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementReturnsSameArray() { var sorter = new Method_id_497(); int[] input = new int[] { 5 }; int[] result = sorter.QuickSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestUnsortedArrayReturnsSortedArray() { var sorter = new Method_id_497(); int[] input = new int[] { 3, 6, 1, 8, 2, 9, 2 }; int[] result = sorter.QuickSort(input); Assert.Equal(new int[] { 1, 2, 2, 3, 6, 8, 9 }, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameOrder() { var sorter = new Method_id_497(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = sorter.QuickSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsAscendingOrder() { var sorter = new Method_id_497(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = sorter.QuickSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestAllEqualElementsReturnsSameArray() { var sorter = new Method_id_497(); int[] input = new int[] { 7, 7, 7, 7 }; int[] result = sorter.QuickSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] public void TestNegativeNumbersAreSortedCorrectly() { var sorter = new Method_id_497(); int[] input = new int[] { 0, -3, 5, -10, 2 }; int[] result = sorter.QuickSort(input); Assert.Equal(new int[] { -10, -3, 0, 2, 5 }, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sorter = new Method_id_497(); Assert.Throws<NullReferenceException>(() => sorter.QuickSort(null)); }

    }
}
