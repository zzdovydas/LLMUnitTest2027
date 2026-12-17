using Xunit;

namespace focal.Tests
{
    public class Method_id_467Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayRemainsUnchanged() { int[] array = new int[0]; Method_id_467.Sort(array); Assert.Empty(array); }
[Fact] internal void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 5 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestTwoElementsNeedSwap() { int[] array = new int[] { 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestArrayAlreadySortedNoSwaps() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestArrayReverseSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestArrayWithDuplicates() { int[] array = new int[] { 3, 1, 2, 3, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] array = new int[] { -1, -5, 3, 0, -2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { -5, -2, -1, 0, 3 }, array); }
[Fact] internal void TestArrayWithAllSameElements() { int[] array = new int[] { 7, 7, 7, 7 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] internal void TestArrayPartiallySorted() { int[] array = new int[] { 1, 3, 2, 4, 5 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestLargeUnsortedArray() { int[] array = new int[] { 9, 7, 5, 11, 12, 2, 14, 3, 10, 6 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 2, 3, 5, 6, 7, 9, 10, 11, 12, 14 }, array); }
[Fact] internal void TestArrayWithMinAndMaxIntValues() { int[] array = new int[] { int.MaxValue, 0, int.MinValue, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { int.MinValue, 0, 1, int.MaxValue }, array); }

    }
}
