using Xunit;

namespace focal.Tests
{
    public class Method_id_15Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<System.NullReferenceException>(() => Method_id_15.bubbleSort(array)); }
[Fact] public void TestEmptyArraySortsCorrectly() { int[] array = new int[] {}; Method_id_15.bubbleSort(array); Assert.Equal(new int[] {}, array); }
[Fact] public void TestSingleElementArraySortsCorrectly() { int[] array = new int[] { 7 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 7 }, array); }
[Fact] public void TestAlreadySortedArraySortsCorrectly() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicatesSortsCorrectly() { int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, array); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { int[] array = new int[] { -5, -1, -10, 0 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { -10, -5, -1, 0 }, array); }
[Fact] public void TestArrayWithMixedNumbersSortsCorrectly() { int[] array = new int[] { 0, -2, 5, -1, 3 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { -2, -1, 0, 3, 5 }, array); }
[Fact] public void TestArrayWithAllSameNumbersSortsCorrectly() { int[] array = new int[] { 5, 5, 5, 5, 5 }; Method_id_15.bubbleSort(array); Assert.Equal(new int[] { 5, 5, 5, 5, 5 }, array); }

    }
}
