using Xunit;

namespace focal.Tests
{
    public class Method_id_351Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSortEmptyArray() { var sorter = new Method_id_351(); int[] array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] internal void TestSortSingleElementArray() { var sorter = new Method_id_351(); int[] array = new int[] { 5 }; sorter.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] internal void TestSortTwoElementsAscending() { var sorter = new Method_id_351(); int[] array = new int[] { 1, 2 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestSortTwoElementsDescending() { var sorter = new Method_id_351(); int[] array = new int[] { 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestSortAlreadySortedArray() { var sorter = new Method_id_351(); int[] array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestSortReverseSortedArray() { var sorter = new Method_id_351(); int[] array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestSortRandomOrderArray() { var sorter = new Method_id_351(); int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, array); }
[Fact] internal void TestSortArrayWithDuplicates() { var sorter = new Method_id_351(); int[] array = new int[] { 5, 2, 8, 2, 9, 1, 5, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 2, 5, 5, 5, 8, 9 }, array); }
[Fact] internal void TestSortArrayWithZeros() { var sorter = new Method_id_351(); int[] array = new int[] { 0, 5, 0, 3, 0 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 0, 0, 3, 5 }, array); }
[Fact] internal void TestSortArrayWithNegativeNumbers() { var sorter = new Method_id_351(); int[] array = new int[] { -5, 3, -1, 7, -3 }; sorter.Sort(array); Assert.Equal(new int[] { -5, -3, -1, 3, 7 }, array); }
[Fact] internal void TestSortArrayWithMixedPositiveNegative() { var sorter = new Method_id_351(); int[] array = new int[] { 10, -10, 5, -5, 0 }; sorter.Sort(array); Assert.Equal(new int[] { -10, -5, 0, 5, 10 }, array); }
[Fact] internal void TestSortLargeArray() { var sorter = new Method_id_351(); int[] array = new int[100]; for (int i = 0; i < 100; i++) { array[i] = 99 - i; } sorter.Sort(array); for (int i = 0; i < 100; i++) { Assert.Equal(i, array[i]); } }
[Fact] internal void TestSortArrayWithMaxIntValue() { var sorter = new Method_id_351(); int[] array = new int[] { int.MaxValue, 0, int.MaxValue - 1 }; sorter.Sort(array); Assert.Equal(new int[] { 0, int.MaxValue - 1, int.MaxValue }, array); }
[Fact] internal void TestSortArrayWithMinIntValue() { var sorter = new Method_id_351(); int[] array = new int[] { 0, int.MinValue, int.MinValue + 1 }; sorter.Sort(array); Assert.Equal(new int[] { int.MinValue, int.MinValue + 1, 0 }, array); }
[Fact] internal void TestSortArrayWithAllSameValues() { var sorter = new Method_id_351(); int[] array = new int[] { 7, 7, 7, 7, 7 }; sorter.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, array); }
[Fact] internal void TestSortArrayWithLargeRangeValues() { var sorter = new Method_id_351(); int[] array = new int[] { 1000000, 1, 500000, 250000, 750000 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 250000, 500000, 750000, 1000000 }, array); }

    }
}
