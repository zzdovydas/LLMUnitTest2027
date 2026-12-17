using Xunit;

namespace focal.Tests
{
    public class Method_id_353Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSortEmptyArray() { var sorter = new Method_id_353(); int[] array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] internal void TestSortSingleElementArray() { var sorter = new Method_id_353(); int[] array = new int[] { 5 }; sorter.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] internal void TestSortTwoElementsAscending() { var sorter = new Method_id_353(); int[] array = new int[] { 1, 2 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestSortTwoElementsDescending() { var sorter = new Method_id_353(); int[] array = new int[] { 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestSortMultipleElementsUnsorted() { var sorter = new Method_id_353(); int[] array = new int[] { 5, 2, 8, 1, 9 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, array); }
[Fact] internal void TestSortMultipleElementsAlreadySorted() { var sorter = new Method_id_353(); int[] array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestSortMultipleElementsReverseSorted() { var sorter = new Method_id_353(); int[] array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestSortWithDuplicateElements() { var sorter = new Method_id_353(); int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3, 4, 5, 5, 6, 9 }, array); }
[Fact] internal void TestSortWithAllSameElements() { var sorter = new Method_id_353(); int[] array = new int[] { 7, 7, 7, 7, 7 }; sorter.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, array); }
[Fact] internal void TestSortWithZeroValues() { var sorter = new Method_id_353(); int[] array = new int[] { 0, 5, 0, 3, 0 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 0, 0, 3, 5 }, array); }
[Fact] internal void TestSortWithLargeNumbers() { var sorter = new Method_id_353(); int[] array = new int[] { 1000000, 500000, 2000000, 100000 }; sorter.Sort(array); Assert.Equal(new int[] { 100000, 500000, 1000000, 2000000 }, array); }
[Fact] internal void TestSortWithMixedRangeNumbers() { var sorter = new Method_id_353(); int[] array = new int[] { 255, 16, 1, 256, 4096 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 16, 255, 256, 4096 }, array); }
[Fact] internal void TestSortLargeArray() { var sorter = new Method_id_353(); int[] array = new int[100]; var random = new Random(42); for (int i = 0; i < array.Length; i++) { array[i] = random.Next(0, 10000); } int[] expected = (int[])array.Clone(); Array.Sort(expected); sorter.Sort(array); Assert.Equal(expected, array); }

    }
}
