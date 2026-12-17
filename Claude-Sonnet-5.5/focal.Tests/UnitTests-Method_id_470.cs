using Xunit;

namespace focal.Tests
{
    public class Method_id_470Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedArrayReturnsMidPartitionIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_470.partition(array, 0, array.Length - 1); Assert.Equal(3, result); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArraySwapsElements() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int result = Method_id_470.partition(array, 0, array.Length - 1); Assert.Equal(3, result); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestTwoElementsUnsortedSwaps() { int[] array = new int[] { 2, 1 }; int result = Method_id_470.partition(array, 0, 1); Assert.Equal(1, result); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestSingleElementReturnsOne() { int[] array = new int[] { 1 }; int result = Method_id_470.partition(array, 0, 0); Assert.Equal(1, result); Assert.Equal(new int[] { 1 }, array); }
[Fact] public void TestAllEqualElementsReturnsMiddle() { int[] array = new int[] { 2, 2, 2, 2 }; int result = Method_id_470.partition(array, 0, 3); Assert.Equal(2, result); Assert.Equal(new int[] { 2, 2, 2, 2 }, array); }
[Fact] public void TestSubRangePartitionOnlyAffectsRange() { int[] array = new int[] { 9, 3, 1, 2, 8 }; int result = Method_id_470.partition(array, 1, 3); Assert.Equal(2, result); Assert.Equal(new int[] { 9, 1, 3, 2, 8 }, array); }
[Fact] public void TestTwoElementsSortedDecrementsHigh() { int[] array = new int[] { 1, 2 }; int result = Method_id_470.partition(array, 0, 1); Assert.Equal(1, result); Assert.Equal(new int[] { 1, 2 }, array); }

    }
}
