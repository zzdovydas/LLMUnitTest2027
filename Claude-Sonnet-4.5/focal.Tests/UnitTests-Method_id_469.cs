using Xunit;

namespace focal.Tests
{
    public class Method_id_469Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeWithSingleElementArray() { int[] array = new int[] { 5 }; Method_id_469.merge(array, 0, 0, 0); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestMergeTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; Method_id_469.merge(array, 0, 1, 0); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestMergeTwoElementsReversed() { int[] array = new int[] { 2, 1 }; Method_id_469.merge(array, 0, 1, 0); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestMergeTwoEqualElements() { int[] array = new int[] { 3, 3 }; Method_id_469.merge(array, 0, 1, 0); Assert.Equal(new int[] { 3, 3 }, array); }
[Fact] public void TestMergeLeftSubarraySmallerThanRight() { int[] array = new int[] { 1, 3, 5, 2, 4, 6 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeRightSubarraySmallerThanLeft() { int[] array = new int[] { 2, 4, 6, 1, 3, 5 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, array); }
[Fact] public void TestMergeWithAllLeftElementsBeforeRight() { int[] array = new int[] { 1, 2, 3, 7, 8, 9 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 7, 8, 9 }, array); }
[Fact] public void TestMergeWithAllRightElementsBeforeLeft() { int[] array = new int[] { 7, 8, 9, 1, 2, 3 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 7, 8, 9 }, array); }
[Fact] public void TestMergeInterleavedElements() { int[] array = new int[] { 1, 5, 9, 2, 6, 10 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 5, 6, 9, 10 }, array); }
[Fact] public void TestMergeSubarrayInMiddleOfLargerArray() { int[] array = new int[] { 0, 5, 3, 7, 0, 0 }; Method_id_469.merge(array, 1, 3, 1); Assert.Equal(new int[] { 0, 3, 5, 7, 0, 0 }, array); }
[Fact] public void TestMergeWithNegativeNumbers() { int[] array = new int[] { -5, -1, 2, -3, 0, 4 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { -5, -3, -1, 0, 2, 4 }, array); }
[Fact] public void TestMergeWithDuplicateElements() { int[] array = new int[] { 1, 3, 3, 2, 3, 4 }; Method_id_469.merge(array, 0, 5, 2); Assert.Equal(new int[] { 1, 2, 3, 3, 3, 4 }, array); }
[Fact] public void TestMergeLeftSubarrayLongerThanRight() { int[] array = new int[] { 1, 3, 5, 7, 9, 2 }; Method_id_469.merge(array, 0, 5, 4); Assert.Equal(new int[] { 1, 2, 3, 5, 7, 9 }, array); }
[Fact] public void TestMergeRightSubarrayLongerThanLeft() { int[] array = new int[] { 9, 2, 4, 6, 8, 10 }; Method_id_469.merge(array, 0, 5, 0); Assert.Equal(new int[] { 2, 4, 6, 8, 9, 10 }, array); }
[Fact] public void TestMergeWithMaxAndMinIntValues() { int[] array = new int[] { int.MinValue, int.MaxValue }; Method_id_469.merge(array, 0, 1, 0); Assert.Equal(new int[] { int.MinValue, int.MaxValue }, array); }
[Fact] public void TestMergeWithZeroValues() { int[] array = new int[] { 0, 0, 0, 0 }; Method_id_469.merge(array, 0, 3, 1); Assert.Equal(new int[] { 0, 0, 0, 0 }, array); }
[Fact] public void TestMergeLargerArray() { int[] array = new int[] { 1, 4, 7, 10, 13, 2, 5, 8, 11, 14 }; Method_id_469.merge(array, 0, 9, 4); Assert.Equal(new int[] { 1, 2, 4, 5, 7, 8, 10, 11, 13, 14 }, array); }

    }
}
