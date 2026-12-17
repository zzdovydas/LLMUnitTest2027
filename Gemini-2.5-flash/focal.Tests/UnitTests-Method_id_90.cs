using Xunit;

namespace focal.Tests
{
    public class Method_id_90Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void HeapifyWithMirrorRootAlreadyLargestNoSwap() { int[] arr = {10, 5, 3}; int[] mirror = {0, 1, 2}; int n = 3; int i = 0; int[] expectedArr = {10, 5, 3}; int[] expectedMirror = {0, 1, 2}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorLeftChildLargestSimpleSwap() { int[] arr = {1, 10, 3}; int[] mirror = {0, 1, 2}; int n = 3; int i = 0; int[] expectedArr = {10, 1, 3}; int[] expectedMirror = {1, 0, 2}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorRightChildLargestSimpleSwap() { int[] arr = {1, 3, 10}; int[] mirror = {0, 1, 2}; int n = 3; int i = 0; int[] expectedArr = {10, 3, 1}; int[] expectedMirror = {2, 1, 0}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorLeftChildOnlyAndLargest() { int[] arr = {5, 10}; int[] mirror = {0, 1}; int n = 2; int i = 0; int[] expectedArr = {10, 5}; int[] expectedMirror = {1, 0}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorLeftChildOnlyRootIsLargest() { int[] arr = {10, 5}; int[] mirror = {0, 1}; int n = 2; int i = 0; int[] expectedArr = {10, 5}; int[] expectedMirror = {0, 1}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorLeafNodeNoChange() { int[] arr = {1, 2, 3}; int[] mirror = {0, 1, 2}; int n = 3; int i = 2; int[] expectedArr = {1, 2, 3}; int[] expectedMirror = {0, 1, 2}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void HeapifyWithMirrorComplexCaseMultipleSwapsRecursiveCalls() { int[] arr = {1, 10, 3, 5, 2}; int[] mirror = {0, 1, 2, 3, 4}; int n = 5; int i = 0; int[] expectedArr = {10, 5, 3, 1, 2}; int[] expectedMirror = {1, 3, 2, 0, 4}; Method_id_90.heapifyWithMirror(arr, mirror, n, i); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }

    }
}
