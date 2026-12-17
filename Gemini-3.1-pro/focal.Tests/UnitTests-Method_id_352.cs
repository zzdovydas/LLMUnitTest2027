using Xunit;

namespace focal.Tests
{
    public class Method_id_352Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortNullArrayThrowsNullReferenceException() { var sorter = new Method_id_352(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }
[Fact] public void SortEmptyArrayReturnsSameEmptyArray() { var sorter = new Method_id_352(); int[] array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void SortSingleElementArrayReturnsSameArray() { var sorter = new Method_id_352(); int[] array = new int[] { 5 }; sorter.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void SortAlreadySortedArrayRemainsSorted() { var sorter = new Method_id_352(); int[] array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void SortReverseSortedArraySortsAscending() { var sorter = new Method_id_352(); int[] array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void SortArrayWithDuplicatesSortsCorrectly() { var sorter = new Method_id_352(); int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3, 4, 5, 5, 6, 9 }, array); }
[Fact] public void SortArrayWithNegativeElementsSortsCorrectly() { var sorter = new Method_id_352(); int[] array = new int[] { -3, 1, -4, 5, -9, 2, -6, 5, 3 }; sorter.Sort(array); Assert.Equal(new int[] { -9, -6, -4, -3, 1, 2, 3, 5, 5 }, array); }
[Fact] public void SortArrayWithIdenticalElementsReturnsSame() { var sorter = new Method_id_352(); int[] array = new int[] { 7, 7, 7, 7 }; sorter.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }

    }
}
