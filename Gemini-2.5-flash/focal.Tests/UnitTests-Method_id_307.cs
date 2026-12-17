using Xunit;

namespace focal.Tests
{
    public class Method_id_307Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTwoElementsMergeUnsorted() { int[] arr = {2, 1}; int l = 0; int mid = 0; int r = 1; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestTwoElementsMergeSorted() { int[] arr = {1, 2}; int l = 0; int mid = 0; int r = 1; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeEvenLengthArraysBothSubarraysPopulated() { int[] arr = {1, 3, 2, 4}; int l = 0; int mid = 1; int r = 3; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2, 3, 4}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeOddLengthArraysBothSubarraysPopulated() { int[] arr = {1, 5, 2, 3, 6}; int l = 0; int mid = 1; int r = 4; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2, 3, 5, 6}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeFirstSubarraySmallerThanSecond() { int[] arr = {1, 2, 3, 4, 5, 6}; int l = 0; int mid = 2; int r = 5; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2, 3, 4, 5, 6}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeSecondSubarraySmallerThanFirst() { int[] arr = {4, 5, 6, 1, 2, 3}; int l = 0; int mid = 2; int r = 5; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2, 3, 4, 5, 6}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeWithDuplicates() { int[] arr = {1, 3, 2, 2, 4}; int l = 0; int mid = 1; int r = 4; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2, 2, 3, 4}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeWithNegativeNumbers() { int[] arr = {-5, 0, -2, 1}; int l = 0; int mid = 1; int r = 3; Method_id_307 instance = new Method_id_307(); int[] expected = {-5, -2, 0, 1}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeSingleElementInRightHalf() { int[] arr = {1, 2, 3, 0}; int l = 0; int mid = 2; int r = 3; Method_id_307 instance = new Method_id_307(); int[] expected = {0, 1, 2, 3}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeSingleElementInLeftHalf() { int[] arr = {0, 1, 2, 3}; int l = 0; int mid = 0; int r = 3; Method_id_307 instance = new Method_id_307(); int[] expected = {0, 1, 2, 3}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }
[Fact] public void TestMergeArrayAlreadySorted() { int[] arr = {1, 2, 3, 4, 5}; int l = 0; int mid = 2; int r = 4; Method_id_307 instance = new Method_id_307(); int[] expected = {1, 2, 3, 4, 5}; instance.Merge(arr, l, mid, r); Assert.Equal(expected, arr); }

    }
}
