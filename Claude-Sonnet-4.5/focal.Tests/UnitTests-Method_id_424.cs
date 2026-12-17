using Xunit;

namespace focal.Tests
{
    public class Method_id_424Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayDoesNotThrow() { int[] arr = new int[0]; Method_id_424.Sort(arr); Assert.Empty(arr); }
[Fact] internal void TestSingleElementArrayRemainsSame() { int[] arr = new int[] { 5 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] internal void TestTwoElementsAlreadySorted() { int[] arr = new int[] { 1, 2 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestTwoElementsNeedsSorting() { int[] arr = new int[] { 2, 1 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestThreeElementsReverseSorted() { int[] arr = new int[] { 3, 2, 1 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] internal void TestArrayWithDuplicates() { int[] arr = new int[] { 5, 2, 8, 2, 9, 1, 5 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 2, 5, 5, 8, 9 }, arr); }
[Fact] internal void TestLargeUnsortedArray() { int[] arr = new int[] { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, arr); }
[Fact] internal void TestAlreadySortedArray() { int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, arr); }
[Fact] internal void TestArrayWithNegativeNumbers() { int[] arr = new int[] { -5, 3, -1, 7, -9, 2 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { -9, -5, -1, 2, 3, 7 }, arr); }
[Fact] internal void TestArrayWithAllSameElements() { int[] arr = new int[] { 5, 5, 5, 5, 5 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 5, 5, 5, 5, 5 }, arr); }
[Fact] internal void TestArrayTriggeringMultipleGaps() { int[] arr = new int[] { 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 }, arr); }
[Fact] internal void TestArrayWithZeros() { int[] arr = new int[] { 0, -1, 5, 0, 3, 0 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { -1, 0, 0, 0, 3, 5 }, arr); }
[Fact] internal void TestFourElementsRequiringGapOne() { int[] arr = new int[] { 4, 3, 2, 1 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4 }, arr); }
[Fact] internal void TestArrayWithMaxAndMinIntegers() { int[] arr = new int[] { int.MaxValue, int.MinValue, 0 }; Method_id_424.Sort(arr); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, arr); }

    }
}
