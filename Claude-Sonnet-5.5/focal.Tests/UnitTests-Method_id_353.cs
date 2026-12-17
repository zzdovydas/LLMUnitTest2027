using Xunit;

namespace focal.Tests
{
    public class Method_id_353Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortUnsortedPositiveArraySortsAscending() { var sorter = new Method_id_353(); var array = new int[] { 5, 3, 9, 1, 7, 2, 8 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 5, 7, 8, 9 }, array); }
[Fact] public void TestSortEmptyArrayRemainsEmpty() { var sorter = new Method_id_353(); var array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void TestSortSingleElementRemainsUnchanged() { var sorter = new Method_id_353(); var array = new int[] { 42 }; sorter.Sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestSortAlreadySortedArrayRemainsSorted() { var sorter = new Method_id_353(); var array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestSortReverseSortedArraySortsAscending() { var sorter = new Method_id_353(); var array = new int[] { 100, 80, 60, 40, 20, 0 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 20, 40, 60, 80, 100 }, array); }
[Fact] public void TestSortArrayWithDuplicatesSortsAscending() { var sorter = new Method_id_353(); var array = new int[] { 4, 2, 4, 2, 1, 1, 3, 3 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3, 4, 4 }, array); }
[Fact] public void TestSortLargeValuesSortsAscending() { var sorter = new Method_id_353(); var array = new int[] { int.MaxValue, 0, 268435456, 65535, 123456789, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 1, 65535, 123456789, 268435456, int.MaxValue }, array); }
[Fact] public void TestSortAllZerosRemainsUnchanged() { var sorter = new Method_id_353(); var array = new int[] { 0, 0, 0, 0 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 0, 0, 0 }, array); }
[Fact] public void TestSortNegativeNumberThrowsIndexOutOfRangeException() { var sorter = new Method_id_353(); var array = new int[] { 3, -1, 2 }; Assert.Throws<IndexOutOfRangeException>(() => sorter.Sort(array)); }
[Fact] public void TestSortNullArrayThrowsNullReferenceException() { var sorter = new Method_id_353(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
