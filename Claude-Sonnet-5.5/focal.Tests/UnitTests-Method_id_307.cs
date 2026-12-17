using Xunit;

namespace focal.Tests
{
    public class Method_id_307Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeTwoSortedHalvesInterleaved() { var obj = new Method_id_307(); int[] arr = new int[] { 1, 3, 5, 2, 4, 6 }; obj.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void TestMergeLeftAllSmallerRemainingRightCopied() { var obj = new Method_id_307(); int[] arr = new int[] { 1, 2, 3, 4, 5, 6 }; obj.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void TestMergeRightAllSmallerRemainingLeftCopied() { var obj = new Method_id_307(); int[] arr = new int[] { 4, 5, 6, 1, 2, 3 }; obj.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void TestMergeWithEqualElements() { var obj = new Method_id_307(); int[] arr = new int[] { 2, 2, 2, 2 }; obj.Merge(arr, 0, 1, 3); Assert.Equal(new int[] { 2, 2, 2, 2 }, arr); }
[Fact] public void TestMergeSubRangeLeavesOutsideUnchanged() { var obj = new Method_id_307(); int[] arr = new int[] { 9, 3, 7, 1, 8, 0 }; obj.Merge(arr, 1, 2, 4); Assert.Equal(new int[] { 9, 1, 3, 7, 8, 0 }, arr); }
[Fact] public void TestMergeSingleElementRange() { var obj = new Method_id_307(); int[] arr = new int[] { 5, 4, 3 }; obj.Merge(arr, 1, 1, 1); Assert.Equal(new int[] { 5, 4, 3 }, arr); }
[Fact] public void TestMergeTwoElementsSwap() { var obj = new Method_id_307(); int[] arr = new int[] { 2, 1 }; obj.Merge(arr, 0, 0, 1); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] public void TestMergeEmptyRightHalf() { var obj = new Method_id_307(); int[] arr = new int[] { 3, 1, 2 }; obj.Merge(arr, 0, 2, 2); Assert.Equal(new int[] { 3, 1, 2 }, arr); }
[Fact] public void TestMergeUnevenHalves() { var obj = new Method_id_307(); int[] arr = new int[] { 1, 4, 2, 3, 5 }; obj.Merge(arr, 0, 1, 4); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestMergeNullArrayThrowsException() { var obj = new Method_id_307(); Assert.ThrowsAny<Exception>(() => obj.Merge(null, 0, 0, 1)); }

    }
}
