using Xunit;

namespace focal.Tests
{
    public class Method_id_353Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { var instance = new Method_id_353(); var array = new int[0]; instance.Sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var instance = new Method_id_353(); var array = new int[] { 42 }; instance.Sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { var instance = new Method_id_353(); var array = new int[] { 1, 2, 3, 4, 5 }; instance.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayBecomesSorted() { var instance = new Method_id_353(); var array = new int[] { 5, 4, 3, 2, 1 }; instance.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestUnsortedArrayBecomesSorted() { var instance = new Method_id_353(); var array = new int[] { 3, 1, 4, 5, 2 }; instance.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithNegativeNumbers() { var instance = new Method_id_353(); var array = new int[] { -2, 5, 3, -1, 0 }; instance.Sort(array); Assert.Equal(new int[] { -2, -1, 0, 3, 5 }, array); }
[Fact] public void TestArrayWithDuplicateValues() { var instance = new Method_id_353(); var array = new int[] { 4, 2, 2, 8, 5, 6, 2 }; instance.Sort(array); Assert.Equal(new int[] { 2, 2, 2, 4, 5, 6, 8 }, array); }
[Fact] public void TestArrayWithAllElementsEqual() { var instance = new Method_id_353(); var array = new int[] { 7, 7, 7, 7 }; instance.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] public void TestArrayWithIntMinAndMaxValues() { var instance = new Method_id_353(); var array = new int[] { int.MaxValue, int.MinValue, 0, -1, 1}; instance.Sort(array); Assert.Equal(new int[] { int.MinValue, -1, 0, 1, int.MaxValue }, array); }

    }
}
