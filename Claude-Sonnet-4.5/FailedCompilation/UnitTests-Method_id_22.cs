using Xunit;

namespace focal.Tests
{
    public class Method_id_22Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_22(); int[] input = new int[0]; int[] result = instance.BubbleSort(input); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_22(); int[] input = new int[] { 5 }; int[] result = instance.BubbleSort(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestTwoElementsAlreadySortedReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { 1, 2 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsUnsortedReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { 2, 1 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestMultipleElementsUnsortedReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { 5, 2, 8, 1, 9 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, result); }
[Fact] internal void TestMultipleElementsAlreadySortedReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestMultipleElementsReverseSortedReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsSorted() { var instance = new Method_id_22(); int[] input = new int[] { -5, 3, -1, 0, 2 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsSameArray() { var instance = new Method_id_22(); int[] input = new int[] { 7, 7, 7, 7 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }

    }
}
