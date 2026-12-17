using Xunit;

namespace focal.Tests
{
    public class Method_id_448Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; Assert.Throws<NullReferenceException>(() => Method_id_448.performSelectionSort(arr)); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] arr = new int[0]; int[] expected = new int[0]; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] arr = { 42 }; int[] expected = { 42 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { int[] arr = { 1, 2, 3, 4, 5 }; int[] expected = { 1, 2, 3, 4, 5 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { int[] arr = { 5, 4, 3, 2, 1 }; int[] expected = { 1, 2, 3, 4, 5 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestUnsortedArraySortsCorrectly() { int[] arr = { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithDuplicateElementsSortsCorrectly() { int[] arr = { 7, 2, 3, 7, 1, 2, 3 }; int[] expected = { 1, 2, 2, 3, 3, 7, 7 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { int[] arr = { -5, -2, -8, 0, -1 }; int[] expected = { -8, -5, -2, -1, 0 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithMixedNumbersSortsCorrectly() { int[] arr = { -3, 0, 5, -1, 2, -4 }; int[] expected = { -4, -3, -1, 0, 2, 5 }; int[] actual = Method_id_448.performSelectionSort(arr); Assert.Equal(expected, actual); }

    }
}
