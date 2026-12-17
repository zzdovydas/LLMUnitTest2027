using Xunit;

namespace focal.Tests
{
    public class Method_id_447Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAlreadySortedArrayReturnsSameArray() { int[] input = new int[] {1, 2, 3, 4, 5}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {1, 2, 3, 4, 5}, result); }
[Fact] public void TestArrayWithAllElementsEqualReturnsSameArray() { int[] input = new int[] {7, 7, 7, 7}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {7, 7, 7, 7}, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { int[] input = new int[] {5, 4, 3, 2, 1}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {1, 2, 3, 4, 5}, result); }
[Fact] public void TestArrayWithNegativeNumbersIsSortedCorrectly() { int[] input = new int[] {-3, -1, -2, 0, 2}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {-3, -2, -1, 0, 2}, result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] {99}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {99}, result); }
[Fact] public void TestArrayWithDuplicatesIsSortedCorrectly() { int[] input = new int[] {3, 1, 2, 1, 3}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {1, 1, 2, 3, 3}, result); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Empty(result); }
[Fact] public void TestArrayOfSizeTwoOutOfOrderReturnsSorted() { int[] input = new int[] {2, 1}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {1, 2}, result); }
[Fact] public void TestArrayOfSizeTwoAlreadySortedReturnsSameArray() { int[] input = new int[] {1, 2}; int[] result = Method_id_447.performInsertionSort((int[])input.Clone(), input.Length); Assert.Equal(new int[] {1, 2}, result); }

    }
}
