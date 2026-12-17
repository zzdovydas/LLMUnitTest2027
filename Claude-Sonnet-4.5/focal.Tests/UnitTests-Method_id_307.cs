using Xunit;

namespace focal.Tests
{
    public class Method_id_307Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeBasicTwoElements() { var method = new Method_id_307(); int[] arr = new int[] { 2, 1 }; method.Merge(arr, 0, 0, 1); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] public void TestMergeAlreadySortedArray() { var method = new Method_id_307(); int[] arr = new int[] { 1, 2, 3, 4 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { 1, 2, 3, 4 }, arr); }
[Fact] public void TestMergeReverseSortedArray() { var method = new Method_id_307(); int[] arr = new int[] { 4, 3, 2, 1 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { 2, 3, 4, 1 }, arr); }
[Fact] public void TestMergeWithDuplicates() { var method = new Method_id_307(); int[] arr = new int[] { 2, 2, 1, 1 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { 1, 1, 2, 2 }, arr); }
[Fact] public void TestMergeLeftArraySmallerThanRight() { var method = new Method_id_307(); int[] arr = new int[] { 5, 6, 1, 2, 3, 4 }; method.Merge(arr, 0, 1, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void TestMergeRightArraySmallerThanLeft() { var method = new Method_id_307(); int[] arr = new int[] { 1, 2, 3, 4, 5, 6 }; method.Merge(arr, 0, 3, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void TestMergeSubarrayInMiddle() { var method = new Method_id_307(); int[] arr = new int[] { 0, 5, 3, 2, 4, 9 }; method.Merge(arr, 1, 2, 4); Assert.Equal(new int[] { 0, 2, 3, 4, 5, 9 }, arr); }
[Fact] public void TestMergeSingleElementSubarray() { var method = new Method_id_307(); int[] arr = new int[] { 2, 1, 3 }; method.Merge(arr, 0, 0, 0); Assert.Equal(new int[] { 2, 1, 3 }, arr); }
[Fact] public void TestMergeInterleavedElements() { var method = new Method_id_307(); int[] arr = new int[] { 1, 5, 9, 2, 6, 10 }; method.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 5, 6, 9, 10 }, arr); }
[Fact] public void TestMergeNegativeNumbers() { var method = new Method_id_307(); int[] arr = new int[] { -1, -5, -2, -3 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { -5, -3, -2, -1 }, arr); }
[Fact] public void TestMergeMixedPositiveNegative() { var method = new Method_id_307(); int[] arr = new int[] { -1, 3, -2, 1 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { -2, -1, 1, 3 }, arr); }
[Fact] public void TestMergeAllElementsEqual() { var method = new Method_id_307(); int[] arr = new int[] { 5, 5, 5, 5 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { 5, 5, 5, 5 }, arr); }
[Fact] public void TestMergeLargerArray() { var method = new Method_id_307(); int[] arr = new int[] { 3, 5, 7, 9, 2, 4, 6, 8 }; method.Merge(arr, 0, 3, 7); Assert.Equal(new int[] { 2, 3, 4, 5, 6, 7, 8, 9 }, arr); }
[Fact] public void TestMergeWithZeros() { var method = new Method_id_307(); int[] arr = new int[] { 0, 2, 0, 1 }; method.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { 0, 0, 1, 2 }, arr); }

    }
}
