using Xunit;

namespace focal.Tests
{
    public class Method_id_90Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void HeapifyWithMirrorDoesNotSwapWhenAlreadyHeapified() { int[] arr = { 3, 2, 1 }; int[] mirror = { 30, 20, 10 }; int[] expectedArr = { 3, 2, 1 }; int[] expectedMirror = { 30, 20, 10 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorSwapsLeftChildWhenLeftIsGreaterThanRoot() { int[] arr = { 1, 3, 2 }; int[] mirror = { 10, 30, 20 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(3, arr[0]); Assert.Equal(1, arr[1]); Assert.Equal(2, arr[2]); Assert.Equal(30, mirror[0]); Assert.Equal(10, mirror[1]); Assert.Equal(20, mirror[2]); }
[Fact] public void HeapifyWithMirrorSwapsRightChildWhenRightIsGreaterThanRoot() { int[] arr = { 1, 2, 3 }; int[] mirror = { 10, 20, 30 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(3, arr[0]); Assert.Equal(2, arr[1]); Assert.Equal(1, arr[2]); Assert.Equal(30, mirror[0]); Assert.Equal(20, mirror[1]); Assert.Equal(10, mirror[2]); }
[Fact] public void HeapifyWithMirrorRecursesDownHeap() { int[] arr = { 1, 2, 4, 3, 5 }; int[] mirror = { 10, 20, 40, 30, 50 }; Method_id_90.heapifyWithMirror(arr, mirror, 5, 0); Assert.Equal(4, arr[0]); Assert.Equal(5, arr[1]); Assert.Equal(1, arr[2]); Assert.Equal(3, arr[3]); Assert.Equal(2, arr[4]); Assert.Equal(40, mirror[0]); Assert.Equal(50, mirror[1]); Assert.Equal(10, mirror[2]); Assert.Equal(30, mirror[3]); Assert.Equal(20, mirror[4]); }
[Fact] public void HeapifyWithMirrorDoesNothingWhenNoChildren() { int[] arr = { 1 }; int[] mirror = { 10 }; int[] expectedArr = { 1 }; int[] expectedMirror = { 10 }; Method_id_90.heapifyWithMirror(arr, mirror, 1, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorHandlesPartialHeapDueToN() { int[] arr = { 4, 2, 3, 1 }; int[] mirror = { 40, 20, 30, 10 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new[] { 4, 2, 3 }, arr.Take(3)); Assert.Equal(new[] { 40, 20, 30 }, mirror.Take(3)); }
[Fact] public void HeapifyWithMirrorNoSwapIfChildrenEqual() { int[] arr = { 3, 3, 3 }; int[] mirror = { 1, 2, 3 }; int[] expectedArr = { 3, 3, 3 }; int[] expectedMirror = { 1, 2, 3 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }

    }
}
