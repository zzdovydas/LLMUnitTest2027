using Xunit;

namespace focal.Tests
{
    public class Method_id_383Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeArraysInterleavedReturnsMergedArray() { int[] arr1 = new int[] { 1, 3, 5 }; int[] arr2 = new int[] { 2, 4, 6 }; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr3); }
[Fact] public void MergeArraysArr1ExhaustedFirstReturnsMergedArray() { int[] arr1 = new int[] { 1, 2 }; int[] arr2 = new int[] { 3, 4, 5 }; int[] arr3 = new int[5]; Method_id_383.mergeArrays(arr1, arr2, 2, 3, arr3); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr3); }
[Fact] public void MergeArraysArr2ExhaustedFirstReturnsMergedArray() { int[] arr1 = new int[] { 3, 4, 5 }; int[] arr2 = new int[] { 1, 2 }; int[] arr3 = new int[5]; Method_id_383.mergeArrays(arr1, arr2, 3, 2, arr3); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr3); }
[Fact] public void MergeArraysArr1EmptyReturnsArr2() { int[] arr1 = new int[0]; int[] arr2 = new int[] { 1, 2 }; int[] arr3 = new int[2]; Method_id_383.mergeArrays(arr1, arr2, 0, 2, arr3); Assert.Equal(new int[] { 1, 2 }, arr3); }
[Fact] public void MergeArraysArr2EmptyReturnsArr1() { int[] arr1 = new int[] { 1, 2 }; int[] arr2 = new int[0]; int[] arr3 = new int[2]; Method_id_383.mergeArrays(arr1, arr2, 2, 0, arr3); Assert.Equal(new int[] { 1, 2 }, arr3); }
[Fact] public void MergeArraysBothEmptyReturnsEmptyArray() { int[] arr1 = new int[0]; int[] arr2 = new int[0]; int[] arr3 = new int[0]; Method_id_383.mergeArrays(arr1, arr2, 0, 0, arr3); Assert.Empty(arr3); }
[Fact] public void MergeArraysPartialSizesMergesCorrectly() { int[] arr1 = new int[] { 1, 3, 5, 7 }; int[] arr2 = new int[] { 2, 4, 6, 8 }; int[] arr3 = new int[4]; Method_id_383.mergeArrays(arr1, arr2, 2, 2, arr3); Assert.Equal(new int[] { 1, 2, 3, 4 }, arr3); }
[Fact] public void MergeArraysWithDuplicatesReturnsMergedArray() { int[] arr1 = new int[] { 1, 2, 2 }; int[] arr2 = new int[] { 2, 3, 3 }; int[] arr3 = new int[6]; Method_id_383.mergeArrays(arr1, arr2, 3, 3, arr3); Assert.Equal(new int[] { 1, 2, 2, 2, 3, 3 }, arr3); }

    }
}
