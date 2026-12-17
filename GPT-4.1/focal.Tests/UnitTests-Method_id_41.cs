using Xunit;

namespace focal.Tests
{
    public class Method_id_41Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BubbleSortEmptyArrayRemainsUnchanged() { var input = new int[0]; var expected = new int[0]; Method_id_41.BubbleSort(input); Assert.Equal(expected, input); }
[Fact] public void BubbleSortSingleElementArrayRemainsUnchanged() { var input = new int[] { 42 }; var expected = new int[] { 42 }; Method_id_41.BubbleSort(input); Assert.Equal(expected, input); }
[Fact] public void BubbleSortAlreadySortedArrayRemainsUnchanged() { var input = new int[] { 1, 2, 3, 4, 5 }; var expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_41.BubbleSort(input); Assert.Equal(expected, input); }
[Fact] public void BubbleSortArraySortedDescendingBecomesSortedAscending() { var input = new int[] { 5, 4, 3, 2, 1 }; var expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_41.BubbleSort(input); Assert.Equal(expected, input); }
[Fact] public void BubbleSortArrayWithDuplicatesIsSorted() { var input = new int[] { 4, 1, 3, 4, 2 }; var expected = new int[] { 1, 2, 3, 4, 4 }; Method_id_41.BubbleSort(input); Assert.Equal(expected, input); }
[Fact] public void BubbleSortArrayWithNegativeNumbersIsSorted() { var input = new int[] { -1, 3, 0, -5, 2 }; var expected = new int[] { -5, -1, 0, 2, 3 }; Method_id_41.BubbleSort(input); Assert.Equal(expected, input); }

    }
}
