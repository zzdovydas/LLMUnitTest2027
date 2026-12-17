using Xunit;

namespace focal.Tests
{
    public class Method_id_307Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeInterleavedElementsSortsCorrectly() { var instance = new Method_id_307(); int[] arr = new int[] { 1, 3, 5, 2, 4, 6 }; instance.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void MergeLeftSmallerElementsSortsCorrectly() { var instance = new Method_id_307(); int[] arr = new int[] { 1, 2, 3, 4, 5, 6 }; instance.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void MergeRightSmallerElementsSortsCorrectly() { var instance = new Method_id_307(); int[] arr = new int[] { 4, 5, 6, 1, 2, 3 }; instance.Merge(arr, 0, 2, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, arr); }
[Fact] public void MergeSubArraySortsCorrectlyLeavesRestIntact() { var instance = new Method_id_307(); int[] arr = new int[] { 99, -5, -1, -8, -2, 100 }; instance.Merge(arr, 1, 2, 4); Assert.Equal(new int[] { 99, -8, -5, -2, -1, 100 }, arr); }

    }
}
