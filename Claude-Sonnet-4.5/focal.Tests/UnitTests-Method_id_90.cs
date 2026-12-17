using Xunit;

namespace focal.Tests
{
    public class Method_id_90Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestHeapifyWithMirrorRootIsLargest() { int[] arr = new int[] { 10, 5, 3 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { 10, 5, 3 }; int[] expectedMirror = new int[] { 0, 1, 2 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorLeftChildIsLargest() { int[] arr = new int[] { 5, 10, 3 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { 10, 5, 3 }; int[] expectedMirror = new int[] { 1, 0, 2 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorRightChildIsLargest() { int[] arr = new int[] { 5, 3, 10 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { 10, 3, 5 }; int[] expectedMirror = new int[] { 2, 1, 0 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorSingleElement() { int[] arr = new int[] { 5 }; int[] mirror = new int[] { 0 }; int[] expectedArr = new int[] { 5 }; int[] expectedMirror = new int[] { 0 }; Method_id_90.heapifyWithMirror(arr, mirror, 1, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorNoChildren() { int[] arr = new int[] { 5, 3, 2 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { 5, 3, 2 }; int[] expectedMirror = new int[] { 0, 1, 2 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 2); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorOnlyLeftChild() { int[] arr = new int[] { 5, 10 }; int[] mirror = new int[] { 0, 1 }; int[] expectedArr = new int[] { 10, 5 }; int[] expectedMirror = new int[] { 1, 0 }; Method_id_90.heapifyWithMirror(arr, mirror, 2, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorRecursiveHeapify() { int[] arr = new int[] { 1, 3, 5, 4, 6, 13, 10, 9, 8, 15, 17 }; int[] mirror = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; Method_id_90.heapifyWithMirror(arr, mirror, 11, 0); Assert.True(arr[0] >= arr[1] || 1 >= 11); Assert.True(arr[0] >= arr[2] || 2 >= 11); }
[Fact] public void TestHeapifyWithMirrorLeftChildEqualToN() { int[] arr = new int[] { 5, 3, 10 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { 10, 3, 5 }; int[] expectedMirror = new int[] { 2, 1, 0 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorLeftChildOutOfBounds() { int[] arr = new int[] { 5, 3 }; int[] mirror = new int[] { 0, 1 }; int[] expectedArr = new int[] { 5, 3 }; int[] expectedMirror = new int[] { 0, 1 }; Method_id_90.heapifyWithMirror(arr, mirror, 2, 1); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorNegativeNumbers() { int[] arr = new int[] { -5, -10, -3 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { -3, -10, -5 }; int[] expectedMirror = new int[] { 2, 1, 0 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorDuplicateValues() { int[] arr = new int[] { 5, 5, 5 }; int[] mirror = new int[] { 0, 1, 2 }; int[] expectedArr = new int[] { 5, 5, 5 }; int[] expectedMirror = new int[] { 0, 1, 2 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(expectedArr, arr); Assert.Equal(expectedMirror, mirror); }
[Fact] public void TestHeapifyWithMirrorLargeArray() { int[] arr = new int[] { 4, 10, 3, 5, 1 }; int[] mirror = new int[] { 0, 1, 2, 3, 4 }; Method_id_90.heapifyWithMirror(arr, mirror, 5, 0); Assert.Equal(10, arr[0]); Assert.Equal(1, mirror[0]); }

    }
}
