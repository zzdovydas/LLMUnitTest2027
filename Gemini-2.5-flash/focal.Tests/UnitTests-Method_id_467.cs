using Xunit;

namespace focal.Tests
{
    public class Method_id_467Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_467.Sort(array)); }
[Fact] public void TestSortEmptyArray() { int[] array = new int[0]; Method_id_467.Sort(array); Assert.Empty(array); }
[Fact] public void TestSortSingleElementArray() { int[] array = new int[] { 5 }; Method_id_467.Sort(array); Assert.Single(array); Assert.Equal(5, array[0]); }
[Fact] public void TestSortAlreadySortedArray() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_467.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortReverseSortedArray() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_467.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortUnsortedArrayWithDuplicates() { int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; Method_id_467.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortUnsortedArrayWithMixedNumbers() { int[] array = new int[] { -5, 0, 3, -2, 1 }; int[] expected = new int[] { -5, -2, 0, 1, 3 }; Method_id_467.Sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortLargerUnsortedArray() { int[] array = new int[] { 10, 7, 1, 9, 3, 8, 2, 6, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; Method_id_467.Sort(array); Assert.Equal(expected, array); }

    }
}
