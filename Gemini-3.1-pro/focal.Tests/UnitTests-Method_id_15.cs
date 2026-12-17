using Xunit;

namespace focal.Tests
{
    public class Method_id_15Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_15.bubbleSort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayIsSortedCorrectly() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSortedCorrectly() { int[] array = new int[] { 3, 1, 4, 1, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 1, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSortedCorrectly() { int[] array = new int[] { -3, -1, -4, -2 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { -4, -3, -2, -1 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_15.bubbleSort(null)); }

    }
}
