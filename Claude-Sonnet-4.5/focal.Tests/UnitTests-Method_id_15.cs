using Xunit;

namespace focal.Tests
{
    public class Method_id_15Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNotThrow() { int[] array = new int[0]; Method_id_15.bubbleSort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsSame() { int[] array = new int[] { 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestTwoElementsNeedSwap() { int[] array = new int[] { 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestMultipleElementsUnsorted() { int[] array = new int[] { 5, 2, 8, 1, 9 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, array); }
[Fact] public void TestMultipleElementsAlreadySorted() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestMultipleElementsReverseSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicates() { int[] array = new int[] { 3, 1, 2, 3, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }
[Fact] public void TestArrayWithAllSameElements() { int[] array = new int[] { 7, 7, 7, 7 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] public void TestArrayWithNegativeNumbers() { int[] array = new int[] { -3, 5, -1, 0, 2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, array); }
[Fact] public void TestLargeArray() { int[] array = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, array); }

    }
}
