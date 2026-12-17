using Xunit;

namespace focal.Tests
{
    public class Method_id_17Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BubbleSortMaxWithEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[0], result); }
[Fact] public void BubbleSortMaxWithSingleElementReturnsSameArray() { int[] input = new int[] { 42 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void BubbleSortMaxWithSortedArrayReturnsSameArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMaxWithReverseArrayReturnsSortedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMaxWithRandomArrayReturnsSortedArray() { int[] input = new int[] { 3, 1, 4, 5, 2 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMaxWithDuplicatesSortsArray() { int[] input = new int[] { 3, 1, 3, 2, 2 }; int[] expected = new int[] { 1, 2, 2, 3, 3 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(expected, result); }
[Fact] public void BubbleSortMaxWithAllEqualElementsReturnsSameArray() { int[] input = new int[] { 5, 5, 5, 5 }; int[] expected = new int[] { 5, 5, 5, 5 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(expected, result); }

    }
}
