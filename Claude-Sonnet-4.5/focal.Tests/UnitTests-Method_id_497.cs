using Xunit;

namespace focal.Tests
{
    public class Method_id_497Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsEmpty() { var method = new Method_id_497(); int[] input = new int[0]; int[] result = method.QuickSort(input); Assert.Empty(result); }
[Fact] internal void TestSingleElementArrayReturnsSameArray() { var method = new Method_id_497(); int[] input = new int[] { 5 }; int[] result = method.QuickSort(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] internal void TestTwoElementsSortedArray() { var method = new Method_id_497(); int[] input = new int[] { 3, 7 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 3, 7 }, result); }
[Fact] internal void TestTwoElementsUnsortedArray() { var method = new Method_id_497(); int[] input = new int[] { 7, 3 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 3, 7 }, result); }
[Fact] internal void TestMultipleElementsUnsortedArray() { var method = new Method_id_497(); int[] input = new int[] { 5, 2, 8, 1, 9 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, result); }
[Fact] internal void TestAlreadySortedArray() { var method = new Method_id_497(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestReverseSortedArray() { var method = new Method_id_497(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] internal void TestArrayWithDuplicateElements() { var method = new Method_id_497(); int[] input = new int[] { 5, 2, 5, 1, 2 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 1, 2, 2, 5, 5 }, result); }
[Fact] internal void TestArrayWithAllSameElements() { var method = new Method_id_497(); int[] input = new int[] { 3, 3, 3, 3 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 3, 3, 3, 3 }, result); }
[Fact] internal void TestArrayWithNegativeNumbers() { var method = new Method_id_497(); int[] input = new int[] { -5, 3, -1, 0, 2 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] internal void TestArrayWithAllNegativeNumbers() { var method = new Method_id_497(); int[] input = new int[] { -1, -5, -3, -2 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { -5, -3, -2, -1 }, result); }
[Fact] internal void TestLargeArray() { var method = new Method_id_497(); int[] input = new int[] { 10, 7, 8, 9, 1, 5, 6, 4, 3, 2 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, result); }
[Fact] internal void TestArrayWithPivotInMiddle() { var method = new Method_id_497(); int[] input = new int[] { 4, 2, 6, 1, 3, 5 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, result); }
[Fact] internal void TestArrayWithZeros() { var method = new Method_id_497(); int[] input = new int[] { 0, 5, 0, 3, 0 }; int[] result = method.QuickSort(input); Assert.Equal(new int[] { 0, 0, 0, 3, 5 }, result); }

    }
}
