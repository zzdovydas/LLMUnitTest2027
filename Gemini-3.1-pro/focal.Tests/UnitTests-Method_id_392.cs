using Xunit;

namespace focal.Tests
{
    public class Method_id_392Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] expected = new int[0]; int[] result = Method_id_392.insertionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithDuplicatesAndNegativesReturnsSortedArray() { int[] input = new int[] { 3, -1, 2, 3, 0 }; int[] expected = new int[] { -1, 0, 2, 3, 3 }; int[] result = Method_id_392.insertionSort(input); Assert.Equal(expected, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_392.insertionSort(null)); }

    }
}
