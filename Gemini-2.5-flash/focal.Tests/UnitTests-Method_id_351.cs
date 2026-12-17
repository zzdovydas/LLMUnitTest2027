using Xunit;

namespace focal.Tests
{
    public class Method_id_351Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortEmptyArray() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[0]; sorter.Sort(array); int[] expected = new int[0]; Assert.Equal(expected, array); }
[Fact] public void SortSingleElementArray() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 5 }; sorter.Sort(array); int[] expected = new int[] { 5 }; Assert.Equal(expected, array); }
[Fact] public void SortAlreadySortedArray() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); int[] expected = new int[] { 1, 2, 3, 4, 5 }; Assert.Equal(expected, array); }
[Fact] public void SortReverseSortedArray() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); int[] expected = new int[] { 1, 2, 3, 4, 5 }; Assert.Equal(expected, array); }
[Fact] public void SortArrayWithDuplicates() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5 }; sorter.Sort(array); int[] expected = new int[] { 1, 1, 2, 3, 3, 4, 5, 5, 5, 6, 9 }; Assert.Equal(expected, array); }
[Fact] public void SortArrayWithMixedPositiveNumbers() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 99, 12, 0, 78, 5, 23, 100 }; sorter.Sort(array); int[] expected = new int[] { 0, 5, 12, 23, 78, 99, 100 }; Assert.Equal(expected, array); }
[Fact] public void SortArrayWithLargeNumbers() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 1000000, 100, 500000, 1 }; sorter.Sort(array); int[] expected = new int[] { 1, 100, 500000, 1000000 }; Assert.Equal(expected, array); }
[Fact] public void SortArrayWithZero() { Method_id_351 sorter = new Method_id_351(); int[] array = new int[] { 5, 0, 3, 0, 1 }; sorter.Sort(array); int[] expected = new int[] { 0, 0, 1, 3, 5 }; Assert.Equal(expected, array); }

    }
}
