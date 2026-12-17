using Xunit;

namespace focal.Tests
{
    public class Method_id_351Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortEmptyArrayReturnsEmpty() { var sorter = new Method_id_351(); var array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void SortSingleElementArrayReturnsSame() { var sorter = new Method_id_351(); var array = new[] { 42 }; sorter.Sort(array); Assert.Equal(new[] { 42 }, array); }
[Fact] public void SortAlreadySortedArrayRemainsSorted() { var sorter = new Method_id_351(); var array = new[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void SortReverseSortedArrayReturnsSorted() { var sorter = new Method_id_351(); var array = new[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void SortArrayWithDuplicatesReturnsSorted() { var sorter = new Method_id_351(); var array = new[] { 10, 3, 3, 0, 100, 25, 0 }; sorter.Sort(array); Assert.Equal(new[] { 0, 0, 3, 3, 10, 25, 100 }, array); }
[Fact] public void SortArrayWithLargeNumbersReturnsSorted() { var sorter = new Method_id_351(); var array = new[] { int.MaxValue, 0, 1, 65536 }; sorter.Sort(array); Assert.Equal(new[] { 0, 1, 65536, int.MaxValue }, array); }

    }
}
