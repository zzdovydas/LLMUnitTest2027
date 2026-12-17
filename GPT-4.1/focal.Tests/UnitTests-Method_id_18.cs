using Xunit;

namespace focal.Tests
{
    public class Method_id_18Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BubbleSortMinEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] expected = new int[0]; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMinSingleElementArrayReturnsSameArray() { int[] input = new int[] { 42 }; int[] expected = new int[] { 42 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMinAlreadySortedDescendingArrayReturnsSameArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMinSortedAscendingArrayReturnsSortedDescendingArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMinArrayWithDuplicatesSortsCorrectly() { int[] input = new int[] { 2, 3, 2, 1 }; int[] expected = new int[] { 3, 2, 2, 1 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMinNegativeNumbersSortCorrectly() { int[] input = new int[] { -5, -1, -3, -2 }; int[] expected = new int[] { -1, -2, -3, -5 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMinMixedNumbersSortCorrectly() { int[] input = new int[] { 1, 0, -1, 2, -2 }; int[] expected = new int[] { 2, 1, 0, -1, -2 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(expected, result); }

    }
}
