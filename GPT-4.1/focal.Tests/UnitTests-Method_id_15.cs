using Xunit;

namespace focal.Tests
{
    public class Method_id_15Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { int[] array = new int[0]; Method_id_15.bubbleSort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayBecomesSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicatesSortsCorrectly() { int[] array = new int[] { 3, 1, 2, 3, 2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 2, 3, 3 }, array); }
[Fact] public void TestArrayWithNegativeAndPositiveValuesSortsCorrectly() { int[] array = new int[] { 3, -1, 0, 2, -2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { -2, -1, 0, 2, 3 }, array); }
[Fact] public void TestArrayWithAllSameElementsRemainsUnchanged() { int[] array = new int[] { 7, 7, 7, 7 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }

    }
}
