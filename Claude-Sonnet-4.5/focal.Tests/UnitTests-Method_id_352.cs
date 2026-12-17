using Xunit;

namespace focal.Tests
{
    public class Method_id_352Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsWithoutModification() { var sorter = new Method_id_352(); var array = new int[0]; sorter.Sort(array); Assert.Equal(0, array.Length); }
[Fact] public void TestSingleElementArrayRemainsSame() { var sorter = new Method_id_352(); var array = new int[] { 5 }; sorter.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestTwoElementsAlreadySorted() { var sorter = new Method_id_352(); var array = new int[] { 1, 2 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestTwoElementsNeedsSorting() { var sorter = new Method_id_352(); var array = new int[] { 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestMultipleElementsUnsorted() { var sorter = new Method_id_352(); var array = new int[] { 4, 2, 2, 8, 3, 3, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 2, 3, 3, 4, 8 }, array); }
[Fact] public void TestMultipleElementsAlreadySorted() { var sorter = new Method_id_352(); var array = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestMultipleElementsReverseSorted() { var sorter = new Method_id_352(); var array = new int[] { 5, 4, 3, 2, 1 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestAllElementsIdentical() { var sorter = new Method_id_352(); var array = new int[] { 3, 3, 3, 3, 3 }; sorter.Sort(array); Assert.Equal(new int[] { 3, 3, 3, 3, 3 }, array); }
[Fact] public void TestArrayWithNegativeNumbers() { var sorter = new Method_id_352(); var array = new int[] { -5, -1, -3, 0, 2 }; sorter.Sort(array); Assert.Equal(new int[] { -5, -3, -1, 0, 2 }, array); }
[Fact] public void TestArrayWithAllNegativeNumbers() { var sorter = new Method_id_352(); var array = new int[] { -1, -5, -3, -2, -4 }; sorter.Sort(array); Assert.Equal(new int[] { -5, -4, -3, -2, -1 }, array); }
[Fact] public void TestArrayWithLargeRange() { var sorter = new Method_id_352(); var array = new int[] { 100, 1, 50, 25, 75 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 25, 50, 75, 100 }, array); }
[Fact] public void TestArrayWithDuplicates() { var sorter = new Method_id_352(); var array = new int[] { 5, 2, 5, 1, 2, 5 }; sorter.Sort(array); Assert.Equal(new int[] { 1, 2, 2, 5, 5, 5 }, array); }
[Fact] public void TestArrayWithZeroAndPositives() { var sorter = new Method_id_352(); var array = new int[] { 0, 5, 3, 0, 2 }; sorter.Sort(array); Assert.Equal(new int[] { 0, 0, 2, 3, 5 }, array); }
[Fact] public void TestArrayWithMaxAndMinInt() { var sorter = new Method_id_352(); var array = new int[] { 0, -1, 1 }; sorter.Sort(array); Assert.Equal(new int[] { -1, 0, 1 }, array); }

    }
}
