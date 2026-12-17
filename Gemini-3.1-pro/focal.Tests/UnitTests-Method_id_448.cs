using Xunit;

namespace focal.Tests
{
    public class Method_id_448Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { int[] input = new int[0]; int[] expected = new int[0]; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementReturnsSame() { int[] input = new int[] { 1 }; int[] expected = new int[] { 1 }; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestSortedArrayReturnsSame() { int[] input = new int[] { 1, 2, 3, 4 }; int[] expected = new int[] { 1, 2, 3, 4 }; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { int[] input = new int[] { 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4 }; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestUnsortedArrayReturnsSorted() { int[] input = new int[] { 3, 1, 4, 2 }; int[] expected = new int[] { 1, 2, 3, 4 }; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { int[] input = new int[] { 3, 1, 3, 2, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { int[] input = new int[] { 3, -1, 4, -2, 0 }; int[] expected = new int[] { -2, -1, 0, 3, 4 }; int[] result = Method_id_448.performSelectionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_448.performSelectionSort(null)); }

    }
}
