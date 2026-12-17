using Xunit;

namespace focal.Tests
{
    public class Method_id_38Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_38(); int[] input = new int[0]; int[] result = instance.Sorter(input); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_38(); int[] input = new int[] { 5 }; int[] result = instance.Sorter(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestTwoElementsAlreadySortedReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 1, 2 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestTwoElementsUnsortedReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 2, 1 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] internal void TestThreeElementsUnsortedReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 3, 1, 2 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2, 3 }, result); }
[Fact] internal void TestAlreadySortedArrayReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestReverseSortedArrayReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicatesReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 3, 1, 2, 1, 3 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { -1, -5, 3, 0, -2 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { -5, -2, -1, 0, 3 }, result); }
[Fact] internal void TestLargeArrayReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 9, 7, 5, 11, 12, 2, 14, 3, 10, 6 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 2, 3, 5, 6, 7, 9, 10, 11, 12, 14 }, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsSameArray() { var instance = new Method_id_38(); int[] input = new int[] { 5, 5, 5, 5, 5 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 5, 5, 5, 5, 5 }, result); }
[Fact] internal void TestArrayTriggersPercentageOutput() { var instance = new Method_id_38(); int[] input = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, result); }
[Fact] internal void TestArrayWithTwentyElementsReturnsSorted() { var instance = new Method_id_38(); int[] input = new int[] { 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; int[] result = instance.Sorter(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 }, result); }

    }
}
