using Xunit;

namespace focal.Tests
{
    public class Method_id_447Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] input = new int[] { 3, 1, 2 }; int[] expected = new int[] { 1, 2, 3 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(expected, result); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(expected, result); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(expected, result); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_447.performInsertionSort(input, 0); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] input = new int[] { 42 }; int[] result = Method_id_447.performInsertionSort(input, 1); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 4, 2, 4, 1, 2 }; int[] expected = new int[] { 1, 2, 2, 4, 4 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] input = new int[] { 0, -5, 3, -1, -10 }; int[] expected = new int[] { -10, -5, -1, 0, 3 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(expected, result); }
[Fact] public void TestPartialSortOnlySortsFirstNElements() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 3, 4, 5, 2, 1 }; int[] result = Method_id_447.performInsertionSort(input, 3); Assert.Equal(expected, result); }
[Fact] public void TestTwoElementsSwapped() { int[] input = new int[] { 2, 1 }; int[] result = Method_id_447.performInsertionSort(input, 2); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] public void TestAllEqualElementsRemainUnchanged() { int[] input = new int[] { 7, 7, 7, 7 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] public void TestReturnedArrayIsSameReference() { int[] input = new int[] { 2, 3, 1 }; int[] result = Method_id_447.performInsertionSort(input, input.Length); Assert.Same(input, result); }

    }
}
