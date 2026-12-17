using Xunit;

namespace focal.Tests
{
    public class Method_id_352Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsWithoutChange() { var sorter = new Method_id_352(); var array = new int[0]; sorter.Sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var sorter = new Method_id_352(); var array = new int[] { 5 }; sorter.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestUnsortedArrayIsSorted() { var sorter = new Method_id_352(); var array = new int[] { 5, 3, 8, 1, 9, 2 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 5, 8, 9 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { var sorter = new Method_id_352(); var array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayIsSorted() { var sorter = new Method_id_352(); var array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { var sorter = new Method_id_352(); var array = new int[] { 4, 2, 4, 1, 2, 3, 3, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3, 4, 4 }, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { var sorter = new Method_id_352(); var array = new int[] { -3, 5, -1, 0, 2, -10 }; sorter.Sort(array); Assert.Equal(new int[] { -10, -3, -1, 0, 2, 5 }, array); }
[Fact] public void TestArrayWithAllSameElementsRemainsUnchanged() { var sorter = new Method_id_352(); var array = new int[] { 7, 7, 7, 7 }; sorter.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var sorter = new Method_id_352(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
