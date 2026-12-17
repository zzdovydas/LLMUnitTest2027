using Xunit;

namespace focal.Tests
{
    public class Method_id_383Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeArraysBothInterleaveCorrectly() { int[] arr1 = {1, 3, 5}; int[] arr2 = {2, 4, 6}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {1, 2, 3, 4, 5, 6}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysArray1FinishesFirst() { int[] arr1 = {1, 2}; int[] arr2 = {3, 4, 5}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {1, 2, 3, 4, 5}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysArray2FinishesFirst() { int[] arr1 = {4, 5, 6}; int[] arr2 = {1, 2}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {1, 2, 4, 5, 6}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysArray1IsEmpty() { int[] arr1 = {}; int[] arr2 = {1, 2, 3}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {1, 2, 3}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysArray2IsEmpty() { int[] arr1 = {1, 2, 3}; int[] arr2 = {}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {1, 2, 3}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysBothArraysAreEmpty() { int[] arr1 = {}; int[] arr2 = {}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysWithDuplicateElements() { int[] arr1 = {1, 2, 2, 3}; int[] arr2 = {2, 3, 3, 4}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {1, 2, 2, 2, 3, 3, 3, 4}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysWithNegativeNumbers() { int[] arr1 = {-5, -3, 0}; int[] arr2 = {-4, -2, 1}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {-5, -4, -3, -2, 0, 1}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }
[Fact] public void MergeArraysSingleElementArrays() { int[] arr1 = {10}; int[] arr2 = {5}; int n1 = arr1.Length; int n2 = arr2.Length; int[] arr3 = new int[n1 + n2]; int[] expectedArr3 = {5, 10}; Method_id_383.mergeArrays(arr1, arr2, n1, n2, arr3); Assert.Equal(expectedArr3, arr3); }

    }
}
