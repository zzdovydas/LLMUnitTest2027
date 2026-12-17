using Xunit;

namespace focal.Tests
{
    public class Method_id_394Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_394.selectionSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSame() { int[] input = new int[] { 5 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestUnsortedArrayReturnsSorted() { int[] input = new int[] { 64, 25, 12, 22, 11 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 11, 12, 22, 25, 64 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { int[] input = new int[] { -1, 3, -5, 0, 2 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestAllEqualElementsRemainsSame() { int[] input = new int[] { 7, 7, 7 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 7, 7, 7 }, result); }
[Fact] public void TestSortsInPlaceAndReturnsSameReference() { int[] input = new int[] { 2, 1 }; int[] result = Method_id_394.selectionSort(input); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_394.selectionSort(null)); }

    }
}
