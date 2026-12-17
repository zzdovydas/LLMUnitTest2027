using Xunit;

namespace focal.Tests
{
    public class Method_id_90Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLeftChildLargerSwapsWithLeft() { int[] arr = new int[] { 1, 5, 2 }; int[] mirror = new int[] { 10, 20, 30 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 5, 1, 2 }, arr); Assert.Equal(new int[] { 20, 10, 30 }, mirror); }
[Fact] public void TestRightChildLargerSwapsWithRight() { int[] arr = new int[] { 1, 2, 5 }; int[] mirror = new int[] { 10, 20, 30 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 5, 2, 1 }, arr); Assert.Equal(new int[] { 30, 20, 10 }, mirror); }
[Fact] public void TestRootLargestNoChange() { int[] arr = new int[] { 9, 5, 2 }; int[] mirror = new int[] { 1, 2, 3 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 9, 5, 2 }, arr); Assert.Equal(new int[] { 1, 2, 3 }, mirror); }
[Fact] public void TestRecursiveHeapifyPropagatesDown() { int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7 }; int[] mirror = new int[] { 0, 1, 2, 3, 4, 5, 6 }; Method_id_90.heapifyWithMirror(arr, mirror, 7, 0); Assert.Equal(new int[] { 3, 2, 7, 4, 5, 6, 1 }, arr); Assert.Equal(new int[] { 2, 1, 6, 3, 4, 5, 0 }, mirror); }
[Fact] public void TestChildrenOutOfRangeNoChange() { int[] arr = new int[] { 1, 5, 2 }; int[] mirror = new int[] { 10, 20, 30 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 1); Assert.Equal(new int[] { 1, 5, 2 }, arr); Assert.Equal(new int[] { 10, 20, 30 }, mirror); }
[Fact] public void TestOnlyLeftChildInRange() { int[] arr = new int[] { 1, 5 }; int[] mirror = new int[] { 10, 20 }; Method_id_90.heapifyWithMirror(arr, mirror, 2, 0); Assert.Equal(new int[] { 5, 1 }, arr); Assert.Equal(new int[] { 20, 10 }, mirror); }
[Fact] public void TestZeroElementsNoChange() { int[] arr = new int[] { 3, 1 }; int[] mirror = new int[] { 7, 8 }; Method_id_90.heapifyWithMirror(arr, mirror, 0, 0); Assert.Equal(new int[] { 3, 1 }, arr); Assert.Equal(new int[] { 7, 8 }, mirror); }
[Fact] public void TestRightChildLargerThanLeftAndRoot() { int[] arr = new int[] { 2, 3, 8 }; int[] mirror = new int[] { 100, 200, 300 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 8, 3, 2 }, arr); Assert.Equal(new int[] { 300, 200, 100 }, mirror); }
[Fact] public void TestLeftLargerThanRightAndRoot() { int[] arr = new int[] { 2, 8, 3 }; int[] mirror = new int[] { 100, 200, 300 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new int[] { 8, 2, 3 }, arr); Assert.Equal(new int[] { 200, 100, 300 }, mirror); }

    }
}
