using Xunit;

namespace focal.Tests
{
    public class Method_id_448Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] arr = new int[0]; int[] result = Method_id_448.performSelectionSort(arr); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] arr = new int[] { 5 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestUnsortedArrayReturnsSortedArray() { int[] arr = new int[] { 64, 25, 12, 22, 11 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 11, 12, 22, 25, 64 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { int[] arr = new int[] { 3, 1, 2, 3, 1 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { int[] arr = new int[] { -1, 3, -5, 0, 2 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestSortModifiesOriginalArrayAndReturnsSameReference() { int[] arr = new int[] { 2, 1 }; int[] result = Method_id_448.performSelectionSort(arr); Assert.Same(arr, result); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_448.performSelectionSort(null)); }

    }
}
