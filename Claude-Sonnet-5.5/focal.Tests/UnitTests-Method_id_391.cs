using Xunit;

namespace focal.Tests
{
    public class Method_id_391Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayReturnsSortedArray() { int[] input = new int[] { 5, 3, 8, 1, 2 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_391.bubbleSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 42 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { int[] input = new int[] { 3, 1, 2, 3, 1, 2 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { int[] input = new int[] { 0, -5, 3, -1, 2 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestSortModifiesOriginalArrayAndReturnsSameReference() { int[] input = new int[] { 2, 1 }; int[] result = Method_id_391.bubbleSort(input); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_391.bubbleSort(null)); }

    }
}
