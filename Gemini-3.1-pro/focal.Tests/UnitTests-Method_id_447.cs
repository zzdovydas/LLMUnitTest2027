using Xunit;

namespace focal.Tests
{
    public class Method_id_447Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] expected = new int[0]; int[] result = Method_id_447.performInsertionSort(input, 0); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] result = Method_id_447.performInsertionSort(input, 1); Assert.Equal(expected, result); }
[Fact] public void TestAlreadySortedArrayReturnsSorted() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_447.performInsertionSort(input, 5); Assert.Equal(expected, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_447.performInsertionSort(input, 5); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; int[] result = Method_id_447.performInsertionSort(input, 5); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { int[] input = new int[] { -1, -5, 3, 0, 2 }; int[] expected = new int[] { -5, -1, 0, 2, 3 }; int[] result = Method_id_447.performInsertionSort(input, 5); Assert.Equal(expected, result); }
[Fact] public void TestPartialSortReturnsPartiallySorted() { int[] input = new int[] { 4, 3, 2, 1, 0 }; int[] expected = new int[] { 2, 3, 4, 1, 0 }; int[] result = Method_id_447.performInsertionSort(input, 3); Assert.Equal(expected, result); }

    }
}
