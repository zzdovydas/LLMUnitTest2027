using Xunit;

namespace focal.Tests
{
    public class Method_id_469Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeTwoSortedHalvesInterleaved() { int[] array = new int[] { 1, 3, 5, 2, 4, 6 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeLeftHalfAllSmaller() { int[] array = new int[] { 1, 2, 3, 4, 5, 6 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeRightHalfAllSmaller() { int[] array = new int[] { 4, 5, 6, 1, 2, 3 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeWithDuplicates() { int[] array = new int[] { 2, 2, 3, 2, 3, 3 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 2, 2, 2, 3, 3, 3 }, array); }
[Fact] public void TestMergeSingleElement() { int[] array = new int[] { 7 }; Method_id_469.merge(array, 0, 0, 0); Assert.Equal(new int[] { 7 }, array); }
[Fact] public void TestMergeSubRangeLeavesOutsideUnchanged() { int[] array = new int[] { 9, 1, 4, 2, 3, 0 }; Method_id_469.merge(array, 1, 4, 2); Assert.Equal(new int[] { 9, 1, 2, 3, 4, 0 }, array); }
[Fact] public void TestMergeUnevenHalves() { int[] array = new int[] { 5, 1, 2, 3, 4 }; Method_id_469.merge(array, 0, 4, 0); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestMergeNegativeNumbers() { int[] array = new int[] { -5, -1, 0, -3, -2, 4 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { -5, -3, -2, -1, 0, 4 }, array); }
[Fact] public void TestMergeNullArrayThrowsException() { Assert.ThrowsAny<Exception>(() => Method_id_469.merge(null, 0, 1, 0)); }

    }
}
