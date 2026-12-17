using Xunit;

namespace focal.Tests
{
    public class Method_id_351Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortUnsortedArraySortsAscending() { var sorter = new Method_id_351(); var array = new int[] { 5, 3, 9, 1, 7, 2 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 5, 7, 9 }, array); }
[Fact] public void TestSortEmptyArrayRemainsEmpty() { var sorter = new Method_id_351(); var array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void TestSortSingleElementRemainsSame() { var sorter = new Method_id_351(); var array = new int[] { 42 }; sorter.Sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestSortAlreadySortedArrayRemainsSorted() { var sorter = new Method_id_351(); var array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestSortReverseSortedArraySortsAscending() { var sorter = new Method_id_351(); var array = new int[] { 10, 8, 6, 4, 2, 0 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 2, 4, 6, 8, 10 }, array); }
[Fact] public void TestSortArrayWithDuplicatesSortsAscending() { var sorter = new Method_id_351(); var array = new int[] { 4, 2, 4, 1, 2, 1, 4 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 2, 4, 4, 4 }, array); }
[Fact] public void TestSortLargeValuesSortsAscending() { var sorter = new Method_id_351(); var array = new int[] { int.MaxValue, 0, 65536, 255, 268435456, 123456789 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 255, 65536, 123456789, 268435456, int.MaxValue }, array); }
[Fact] public void TestSortAllEqualElementsRemainsSame() { var sorter = new Method_id_351(); var array = new int[] { 7, 7, 7, 7 }; sorter.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] public void TestSortNegativeNumberThrowsIndexOutOfRangeException() { var sorter = new Method_id_351(); var array = new int[] { 3, -1, 2 }; Assert.Throws<IndexOutOfRangeException>(() => sorter.Sort(array)); }
[Fact] public void TestSortNullArrayThrowsNullReferenceException() { var sorter = new Method_id_351(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
