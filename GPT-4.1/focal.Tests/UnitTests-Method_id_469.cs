using Xunit;

namespace focal.Tests
{
    public class Method_id_469Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeLeftSmallerSortedArrays() { int[] array = {1, 3, 2, 4}; int[] expected = {1, 2, 3, 4}; Method_id_469.merge(array, 0, 3, 1); Assert.Equal(expected, array); }
[Fact] public void MergeRightSmallerSortedArrays() { int[] array = {3, 4, 1, 2}; int[] expected = {1, 2, 3, 4}; Method_id_469.merge(array, 0, 3, 1); Assert.Equal(expected, array); }
[Fact] public void MergeSingleElementArrays() { int[] array = {2, 1}; int[] expected = {1, 2}; Method_id_469.merge(array, 0, 1, 0); Assert.Equal(expected, array); }
[Fact] public void MergeAllLeftArraySmaller() { int[] array = {1, 2, 3, 4, 5, 6}; int[] expected = {1,2,3,4,5,6}; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(expected, array); }
[Fact] public void MergeAllRightArraySmaller() { int[] array = {4,5,6,1,2,3}; int[] expected = {1,2,3,4,5,6}; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(expected, array); }
[Fact] public void MergeWithDuplicates() { int[] array = {1,2,2,1,3,3}; int[] expected = {1,1,2,2,3,3}; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(expected, array); }
[Fact] public void MergeAlreadySortedArray() { int[] array = {1,2,3,4}; int[] expected = {1,2,3,4}; Method_id_469.merge(array, 0, 3, 1); Assert.Equal(expected, array); }
[Fact] public void MergeReversedArray() { int[] array = {4,3,2,1}; int[] expected = {1,2,3,4}; Method_id_469.merge(array, 0, 3, 1); Assert.Equal(expected, array); }
[Fact] public void MergeLargeSubarraysWithOverlap() { int[] array = {7,8,9,1,2,3}; int[] expected = {1,2,3,7,8,9}; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(expected, array); }
[Fact] public void MergeSingleElementArrayStaysUnchanged() { int[] array = {42}; int[] expected = {42}; Method_id_469.merge(array, 0, 0, 0); Assert.Equal(expected, array); }

    }
}
