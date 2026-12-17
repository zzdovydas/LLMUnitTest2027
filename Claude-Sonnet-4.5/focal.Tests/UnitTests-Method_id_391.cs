using Xunit;

namespace focal.Tests
{
    public class Method_id_391Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_391.bubbleSort(input); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestTwoElementsInCorrectOrderReturnsSameOrder() { int[] input = new int[] { 1, 2 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsInReverseOrderReturnsSortedArray() { int[] input = new int[] { 2, 1 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestMultipleElementsUnsortedReturnsSortedArray() { int[] input = new int[] { 5, 3, 8, 1, 2 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, result); }
[Fact] internal void TestAlreadySortedArrayReturnsSameArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestReverseSortedArrayReturnsSortedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsSortedArray() { int[] input = new int[] { 3, 1, 3, 2, 1 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsSameArray() { int[] input = new int[] { 5, 5, 5, 5 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { 5, 5, 5, 5 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsSortedArray() { int[] input = new int[] { -3, 5, -1, 0, 2 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, result); }
[Fact] internal void TestArrayWithMinAndMaxIntReturnsSortedArray() { int[] input = new int[] { int.MaxValue, int.MinValue, 0 }; int[] result = Method_id_391.bubbleSort(input); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, result); }

    }
}
