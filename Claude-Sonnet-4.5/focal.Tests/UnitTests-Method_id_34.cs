using Xunit;

namespace focal.Tests
{
    public class Method_id_34Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementArray() { int[] array = new int[] { 5 }; Method_id_34.BubbleSortSecond(array, 1); Assert.Equal(5, array[0]); }
[Fact] internal void TestTwoElementsSortedArray() { int[] array = new int[] { 1, 2 }; Method_id_34.BubbleSortSecond(array, 2); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestTwoElementsUnsortedArray() { int[] array = new int[] { 2, 1 }; Method_id_34.BubbleSortSecond(array, 2); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] internal void TestAlreadySortedArrayEarlyBreak() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_34.BubbleSortSecond(array, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestReverseSortedArray() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_34.BubbleSortSecond(array, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestArrayWithDuplicates() { int[] array = new int[] { 3, 1, 2, 3, 1 }; Method_id_34.BubbleSortSecond(array, 5); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }
[Fact] internal void TestArrayWithAllSameElements() { int[] array = new int[] { 5, 5, 5, 5 }; Method_id_34.BubbleSortSecond(array, 4); Assert.Equal(new int[] { 5, 5, 5, 5 }, array); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] array = new int[] { -1, -5, 3, 0, -2 }; Method_id_34.BubbleSortSecond(array, 5); Assert.Equal(new int[] { -5, -2, -1, 0, 3 }, array); }
[Fact] internal void TestArrayWithMixedPositiveAndNegative() { int[] array = new int[] { 10, -3, 7, -1, 0 }; Method_id_34.BubbleSortSecond(array, 5); Assert.Equal(new int[] { -3, -1, 0, 7, 10 }, array); }
[Fact] internal void TestLargeUnsortedArray() { int[] array = new int[] { 9, 7, 5, 11, 12, 2, 14, 3, 10, 6 }; Method_id_34.BubbleSortSecond(array, 10); Assert.Equal(new int[] { 2, 3, 5, 6, 7, 9, 10, 11, 12, 14 }, array); }
[Fact] internal void TestArrayPartiallySorted() { int[] array = new int[] { 1, 3, 2, 5, 4 }; Method_id_34.BubbleSortSecond(array, 5); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] internal void TestArrayWithZeros() { int[] array = new int[] { 0, 0, 0 }; Method_id_34.BubbleSortSecond(array, 3); Assert.Equal(new int[] { 0, 0, 0 }, array); }

    }
}
