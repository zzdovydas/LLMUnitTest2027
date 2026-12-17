using Xunit;

namespace focal.Tests
{
    public class Method_id_352Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArray() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArray() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 5 }; sorter.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestAlreadySortedArray() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArray() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestUnsortedArray() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, array); }
[Fact] public void TestArrayWithDuplicates() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 5, 2, 8, 2, 5, 0, 8 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 2, 2, 5, 5, 8, 8 }, array); }
[Fact] public void TestArrayWithNegativeNumbers() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { -3, -1, -4, -1, -5 }; sorter.Sort(array); Assert.Equal(new int[] { -5, -4, -3, -1, -1 }, array); }
[Fact] public void TestArrayWithPositiveNegativeAndZero() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 3, 0, -2, 5, -1, 0, 4 }; sorter.Sort(array); Assert.Equal(new int[] { -2, -1, 0, 0, 3, 4, 5 }, array); }
[Fact] public void TestAllElementsSame() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 7, 7, 7, 7, 7 }; sorter.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, array); }
[Fact] public void TestLargeRangeArray() { Method_id_352 sorter = new Method_id_352(); int[] array = new int[] { 100, 1, 50, 200, 10 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 10, 50, 100, 200 }, array); }

    }
}
