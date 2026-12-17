using Xunit;

namespace focal.Tests
{
    public class Method_id_383Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeArraysBothEmptyArraysResultEmpty() { int[] arr1 = new int[0]; int[] arr2 = new int[0]; int[] arr3 = new int[0]; Method_id_383.mergeArrays(arr1, arr2, 0, 0, arr3); Assert.Empty(arr3); }
[Fact] public void MergeArraysFirstArrayEmptySecondNonEmpty() { int[] arr1 = new int[0]; int[] arr2 = new int[] {1, 3, 5}; int[] arr3 = new int[3]; Method_id_383.mergeArrays(arr1, arr2, 0, 3, arr3); Assert.Equal(new int[] {1, 3, 5}, arr3); }
[Fact] public void MergeArraysFirstArrayNonEmptySecondEmpty() { int[] arr1 = new int[] {2, 4, 6}; int[] arr2 = new int[0]; int[] arr3 = new int[3]; Method_id_383.mergeArrays(arr1, arr2, 3, 0, arr3); Assert.Equal(new int[] {2, 4, 6}, arr3); }
[Fact] public void MergeArraysBothNonEmptyNoOverlap() { int[] arr1 = new int[] {1, 2, 3}; int[] arr2 = new int[] {4, 5, 6}; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] {1, 2, 3, 4, 5, 6}, arr3); }
[Fact] public void MergeArraysBothNonEmptyWithOverlap() { int[] arr1 = new int[] {1, 3, 5}; int[] arr2 = new int[] {2, 4, 6}; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] {1, 2, 3, 4, 5, 6}, arr3); }
[Fact] public void MergeArraysAllElementsEqual() { int[] arr1 = new int[] {2, 2, 2}; int[] arr2 = new int[] {2, 2, 2}; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] {2, 2, 2, 2, 2, 2}, arr3); }
[Fact] public void MergeArraysUnbalancedLengths() { int[] arr1 = new int[] {1, 4}; int[] arr2 = new int[] {2, 5, 6, 7}; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 2, 4, arr3); Assert.Equal(new int[] {1, 2, 4, 5, 6, 7}, arr3); }
[Fact] public void MergeArraysNegativeNumbers() { int[] arr1 = new int[] {-3, -1, 2}; int[] arr2 = new int[] {-2, 0, 1}; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] {-3, -2, -1, 0, 1, 2}, arr3); }
[Fact] public void MergeArraysDuplicatesAcrossArrays() { int[] arr1 = new int[] {1, 2, 4}; int[] arr2 = new int[] {2, 4, 6}; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] {1, 2, 2, 4, 4, 6}, arr3); }

    }
}
