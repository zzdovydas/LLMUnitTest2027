using Xunit;

namespace focal.Tests
{
    public class Method_id_469Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeInterleavedArraysReturnsSortedArray() { int[] array = new int[] { 1, 3, 5, 2, 4, 6 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeLeftSmallerReturnsSortedArray() { int[] array = new int[] { 1, 2, 3, 4, 5, 6 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeRightSmallerReturnsSortedArray() { int[] array = new int[] { 4, 5, 6, 1, 2, 3 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeWithDuplicatesAndNegativesReturnsSortedArray() { int[] array = new int[] { -1, 2, 2, -3, 2, 4 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { -3, -1, 2, 2, 2, 4 }, array); }
[Fact] public void TestMergeSubarrayWithinLargerArrayReturnsSortedSubarray() { int[] array = new int[] { 9, 9, 3, 4, 1, 2, 9, 9 }; Method_id_469.merge(array, 2, 5, 3); Assert.Equal(new int[] { 9, 9, 1, 2, 3, 4, 9, 9 }, array); }

    }
}
