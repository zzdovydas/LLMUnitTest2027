using Xunit;

namespace focal.Tests
{
    public class Method_id_90Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestHeapifyWithMirrorLargestIsRootNoSwaps() { int[] arr = new int[] { 10, 5, 4 }; int[] mirror = new int[] { 1, 2, 3 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 10, 5, 4 }, arr); Assert.Equal(new int[] { 1, 2, 3 }, mirror); }
[Fact] public void TestHeapifyWithMirrorLeftChildLargerThanRoot() { int[] arr = new int[] { 5, 10, 4 }; int[] mirror = new int[] { 1, 2, 3 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 10, 5, 4 }, arr); Assert.Equal(new int[] { 2, 1, 3 }, mirror); }
[Fact] public void TestHeapifyWithMirrorRightChildLargerThanRootAndLeft() { int[] arr = new int[] { 5, 4, 10 }; int[] mirror = new int[] { 1, 2, 3 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 10, 4, 5 }, arr); Assert.Equal(new int[] { 3, 2, 1 }, mirror); }
[Fact] public void TestHeapifyWithMirrorRecursiveHeapifyCalled() { int[] arr = new int[] { 1, 10, 2, 8, 9 }; int[] mirror = new int[] { 0, 1, 2, 3, 4 }; Method_id_90.heapifyWithMirror(arr, mirror, 5, 0); Assert.Equal(new int[] { 10, 9, 2, 8, 1 }, arr); Assert.Equal(new int[] { 1, 4, 2, 3, 0 }, mirror); }
[Fact] public void TestHeapifyWithMirrorLeftChildLargestWhenRightChildAlsoLargerThanRoot() { int[] arr = new int[] { 2, 10, 8 }; int[] mirror = new int[] { 1, 2, 3 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 10, 2, 8 }, arr); Assert.Equal(new int[] { 2, 1, 3 }, mirror); }
[Fact] public void TestHeapifyWithMirrorSingleChildSmallerThanRoot() { int[] arr = new int[] { 10, 5 }; int[] mirror = new int[] { 1, 2 }; Method_id_90.heapifyWithMirror(arr, mirror, 2, 0); Assert.Equal(new int[] { 10, 5 }, arr); Assert.Equal(new int[] { 1, 2 }, mirror); }
[Fact] public void TestHeapifyWithMirrorZeroElementsDoesNothing() { int[] arr = new int[] { 10 }; int[] mirror = new int[] { 1 }; Method_id_90.heapifyWithMirror(arr, mirror, 0, 0); Assert.Equal(new int[] { 10 }, arr); Assert.Equal(new int[] { 1 }, mirror); }

    }
}
