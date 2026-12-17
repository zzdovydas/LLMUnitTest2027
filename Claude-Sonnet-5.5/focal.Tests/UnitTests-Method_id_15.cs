using Xunit;

namespace focal.Tests
{
    public class Method_id_15Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] array = new int[] { 5, 3, 8, 1, 2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_15.bubbleSort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] array = new int[] { 3, 1, 2, 3, 1, 2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3 }, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] array = new int[] { 0, -5, 3, -1, 2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, array); }
[Fact] public void TestTwoElementArrayIsSwapped() { int[] array = new int[] { 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestAllEqualElementsRemainUnchanged() { int[] array = new int[] { 7, 7, 7, 7 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_15.bubbleSort(null)); }

    }
}
