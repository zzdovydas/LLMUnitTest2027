using Xunit;

namespace focal.Tests
{
    public class Method_id_353Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortEmptyArrayReturnsEmpty() { var sorter = new Method_id_353(); var array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void SortSingleElementArrayReturnsSame() { var sorter = new Method_id_353(); var array = new int[] { 42 }; sorter.Sort(array); Assert.Single(array); Assert.Equal(42, array[0]); }
[Fact] public void SortAlreadySortedArrayRemainsSorted() { var sorter = new Method_id_353(); var array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void SortReverseSortedArraySortsCorrectly() { var sorter = new Method_id_353(); var array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void SortArrayWithDuplicatesSortsCorrectly() { var sorter = new Method_id_353(); var array = new int[] { 3, 1, 2, 3, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }
[Fact] public void SortArrayWithLargeNumbersSortsCorrectly() { var sorter = new Method_id_353(); var array = new int[] { int.MaxValue, 0, 100000, 500 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 500, 100000, int.MaxValue }, array); }

    }
}
