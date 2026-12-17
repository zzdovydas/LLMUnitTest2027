using Xunit;

namespace focal.Tests
{
    public class Method_id_394Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] expected = new int[0]; int[] actual = Method_id_394.selectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] actual = Method_id_394.selectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestSortedArrayReturnsSameArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = Method_id_394.selectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = Method_id_394.selectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; int[] actual = Method_id_394.selectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { int[] input = new int[] { -1, -5, 0, 3, -2 }; int[] expected = new int[] { -5, -2, -1, 0, 3 }; int[] actual = Method_id_394.selectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_394.selectionSort(null)); }

    }
}
