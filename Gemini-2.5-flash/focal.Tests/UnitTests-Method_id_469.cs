using Xunit;

namespace focal.Tests
{
    public class Method_id_469Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeSortsInterleavingElements() { int[] array = {1, 3, 5, 2, 4, 6}; int low = 0; int mid = 2; int high = 5; int[] expected = {1, 2, 3, 4, 5, 6}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }
[Fact] public void MergeSortsLeftHalfSmaller() { int[] array = {1, 2, 3, 4, 5, 6}; int low = 0; int mid = 2; int high = 5; int[] expected = {1, 2, 3, 4, 5, 6}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }
[Fact] public void MergeSortsRightHalfSmaller() { int[] array = {4, 5, 6, 1, 2, 3}; int low = 0; int mid = 2; int high = 5; int[] expected = {1, 2, 3, 4, 5, 6}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }
[Fact] public void MergeHandlesDuplicates() { int[] array = {1, 3, 3, 2, 2, 4}; int low = 0; int mid = 2; int high = 5; int[] expected = {1, 2, 2, 3, 3, 4}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }
[Fact] public void MergeTwoElementArrays() { int[] array = {5, 2}; int low = 0; int mid = 0; int high = 1; int[] expected = {2, 5}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }
[Fact] public void MergeHandlesNegativeAndZeroNumbers() { int[] array = {-5, 0, 5, -10, -2, 2}; int low = 0; int mid = 2; int high = 5; int[] expected = {-10, -5, -2, 0, 2, 5}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }
[Fact] public void MergeSingleElementArray() { int[] array = {10}; int low = 0; int mid = 0; int high = 0; int[] expected = {10}; Method_id_469.merge(array, low, high, mid); Assert.Equal(expected, array); }

    }
}
