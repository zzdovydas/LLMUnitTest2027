using Xunit;

namespace focal.Tests
{
    public class Method_id_90Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArraysRemainUnchanged() { var arr = new int[0]; var mirror = new int[0]; Method_id_90.heapifyWithMirror(arr, mirror, 0, 0); Assert.Empty(arr); Assert.Empty(mirror); }
[Fact] public void TestRootRemainsWhenBothChildrenAreSmaller() { var arr = new[] { 3, 2, 1 }; var mirror = new[] { 30, 20, 10 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new[] { 3, 2, 1 }, arr); Assert.Equal(new[] { 30, 20, 10 }, mirror); }
[Fact] public void TestLargerLeftChildIsSwappedWithRootAndMirrorFollows() { var arr = new[] { 1, 3, 2 }; var mirror = new[] { 10, 30, 20 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new[] { 3, 1, 2 }, arr); Assert.Equal(new[] { 30, 10, 20 }, mirror); }
[Fact] public void TestLargerRightChildIsSwappedWithRootAndMirrorFollows() { var arr = new[] { 1, 2, 3 }; var mirror = new[] { 10, 20, 30 }; Method_id_90.heapifyWithMirror(arr, mirror, 3, 0); Assert.Equal(new[] { 3, 2, 1 }, arr); Assert.Equal(new[] { 30, 20, 10 }, mirror); }
[Fact] public void TestOnlyLeftChildIsConsideredWhenRightChildIsOutsideRange() { var arr = new[] { 1, 2, 99 }; var mirror = new[] { 10, 20, 990 }; Method_id_90.heapifyWithMirror(arr, mirror, 2, 0); Assert.Equal(new[] { 2, 1, 99 }, arr); Assert.Equal(new[] { 20, 10, 990 }, mirror); }
[Fact] public void TestAffectedSubtreeIsRecursivelyHeapifiedAndMirrorFollows() { var arr = new[] { 1, 5, 3, 6, 4 }; var mirror = new[] { 0, 1, 2, 3, 4 }; Method_id_90.heapifyWithMirror(arr, mirror, 5, 0); Assert.Equal(new[] { 5, 6, 3, 1, 4 }, arr); Assert.Equal(new[] { 1, 3, 2, 0, 4 }, mirror); }

    }
}
