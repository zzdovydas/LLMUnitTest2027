using Xunit;

namespace focal.Tests
{
    public class Method_id_392Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_392.insertionSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestUnsortedArrayIsSorted() { int[] input = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 2, 2, 2, 1, 1 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 1, 2, 2, 2 }, result); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] input = new int[] { 0, -3, 5, -1, 2 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, result); }
[Fact] public void TestSortsInPlaceAndReturnsSameReference() { int[] input = new int[] { 2, 1 }; int[] result = Method_id_392.insertionSort(input); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_392.insertionSort(null)); }

    }
}
