using Xunit;

namespace focal.Tests
{
    public class Method_id_393Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeBothEmptyReturnsEmpty() { int[] left = new int[0]; int[] right = new int[0]; int[] result = Method_id_393.merge(left, right); Assert.Empty(result); }
[Fact] public void TestMergeLeftEmptyReturnsRight() { int[] left = new int[0]; int[] right = new int[] { 1, 2, 3 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 3 }, result); }
[Fact] public void TestMergeRightEmptyReturnsLeft() { int[] left = new int[] { 4, 5, 6 }; int[] right = new int[0]; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 4, 5, 6 }, result); }
[Fact] public void TestMergeInterleavedArrays() { int[] left = new int[] { 1, 3, 5 }; int[] right = new int[] { 2, 4, 6 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, result); }
[Fact] public void TestMergeLeftAllSmallerThanRight() { int[] left = new int[] { 1, 2, 3 }; int[] right = new int[] { 4, 5, 6 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, result); }
[Fact] public void TestMergeRightAllSmallerThanLeft() { int[] left = new int[] { 7, 8, 9 }; int[] right = new int[] { 1, 2, 3 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 3, 7, 8, 9 }, result); }
[Fact] public void TestMergeEqualElementsAreKept() { int[] left = new int[] { 1, 2, 2 }; int[] right = new int[] { 2, 2, 3 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 2, 2, 2, 3 }, result); }
[Fact] public void TestMergeDifferentLengthsWithRemainingRight() { int[] left = new int[] { 1 }; int[] right = new int[] { 2, 3, 4, 5 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestMergeDifferentLengthsWithRemainingLeft() { int[] left = new int[] { 2, 3, 4, 5 }; int[] right = new int[] { 1 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestMergeNegativeNumbers() { int[] left = new int[] { -5, -3, 0 }; int[] right = new int[] { -4, -2, 1 }; int[] result = Method_id_393.merge(left, right); Assert.Equal(new int[] { -5, -4, -3, -2, 0, 1 }, result); }
[Fact] public void TestMergeNullLeftThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_393.merge(null, new int[] { 1 })); }
[Fact] public void TestMergeNullRightThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_393.merge(new int[] { 1 }, null)); }

    }
}
