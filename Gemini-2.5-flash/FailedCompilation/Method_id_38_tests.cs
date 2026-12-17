using Xunit;

namespace focal.Tests
{
    public class Method_id_38Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSorterEmptyArrayReturnsEmpty() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[0]; int[] sorted = instance.Sorter(unsorted); Assert.Empty(sorted); }
[Fact] public void TestSorterSingleElementArrayReturnsSameArray() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 42 }; int[] sorted = instance.Sorter(unsorted); Assert.Single(sorted); Assert.Equal(42, sorted[0]); }
[Fact] public void TestSorterAlreadySortedArrayReturnsSameArray() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] sorted = instance.Sorter(unsorted); Assert.Equal(expected, sorted); }
[Fact] public void TestSorterReverseSortedArrayReturnsSorted() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] sorted = instance.Sorter(unsorted); Assert.Equal(expected, sorted); }
[Fact] public void TestSorterUnsortedArrayReturnsSorted() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] sorted = instance.Sorter(unsorted); Assert.Equal(expected, sorted); }
[Fact] public void TestSorterArrayWithDuplicatesReturnsSorted() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 7, 3, 7, 1, 3, 2 }; int[] expected = new int[] { 1, 2, 3, 3, 7, 7 }; int[] sorted = instance.Sorter(unsorted); Assert.Equal(expected, sorted); }
[Fact] public void TestSorterTwoElementArrayNeedsSwapReturnsSorted() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 2, 1 }; int[] expected = new int[] { 1, 2 }; int[] sorted = instance.Sorter(unsorted); Assert.Equal(expected, sorted); }
[Fact] public void TestSorterTwoElementArrayAlreadySortedReturnsSame() { Method_id_38 instance = new Method_id_38(); int[] unsorted = new int[] { 1, 2 }; int[] expected = new int[] { 1, 2 }; int[] sorted = instance.Sorter(unsorted); Assert.Equal(expected, sorted); }

    }
}
