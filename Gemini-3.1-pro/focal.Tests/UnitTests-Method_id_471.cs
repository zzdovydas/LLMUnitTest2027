using Xunit;

namespace focal.Tests
{
    public class Method_id_471Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_471.sort(array)); }
[Fact] public void TestSortEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_471.sort(array); Assert.Empty(array); }
[Fact] public void TestSortSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; Method_id_471.sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestSortAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestSortReverseSortedArrayBecomesSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestSortArrayWithDuplicatesBecomesSorted() { int[] array = new int[] { 4, 2, 4, 3, 1, 2 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 2, 3, 4, 4 }, array); }
[Fact] public void TestSortArrayWithNegativeNumbersBecomesSorted() { int[] array = new int[] { 0, -5, 2, -1, 3 }; Method_id_471.sort(array); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, array); }

    }
}
