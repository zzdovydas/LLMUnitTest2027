using Xunit;

namespace focal.Tests
{
    public class Method_id_391Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_391.bubbleSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSortedCorrectly() { int[] input = new int[] { 4, 2, 2, 1, 3 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 2, 3, 4 }, result); }
[Fact] public void TestArrayWithNegativeNumbersIsSortedCorrectly() { int[] input = new int[] { -1, 5, 3, -2, 0 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { -2, -1, 0, 3, 5 }, result); }
[Fact] public void TestArrayWithAllEqualElementsReturnsSameArray() { int[] input = new int[] { 7, 7, 7, 7 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] public void TestPartiallySortedArraySortsProperly() { int[] input = new int[] { 1, 3, 2, 4, 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }

    }
}
