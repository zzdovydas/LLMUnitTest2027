using Xunit;

namespace focal.Tests
{
    public class Method_id_471Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayDoesNotThrow() { int[] array = new int[0]; Method_id_471.sort(array); Assert.Empty(array); }
[Fact] internal void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 5 }; Method_id_471.sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestTwoElementsNeedSwap() { int[] array = new int[] { 2, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestMultipleElementsUnsorted() { int[] array = new int[] { 5, 2, 8, 1, 9 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, array); }
[Fact] internal void TestMultipleElementsAlreadySorted() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestMultipleElementsReverseSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestArrayWithDuplicates() { int[] array = new int[] { 3, 1, 2, 3, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }
[Fact] internal void TestArrayWithAllSameElements() { int[] array = new int[] { 7, 7, 7, 7 }; Method_id_471.sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] array = new int[] { -5, 3, -1, 0, 2 }; Method_id_471.sort(array); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, array); }
[Fact] internal void TestArrayWithMinAndMaxValues() { int[] array = new int[] { int.MaxValue, int.MinValue, 0 }; Method_id_471.sort(array); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, array); }
[Fact] internal void TestLargeArray() { int[] array = new int[] { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 }; Method_id_471.sort(array); Assert.Equal(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, array); }

    }
}
