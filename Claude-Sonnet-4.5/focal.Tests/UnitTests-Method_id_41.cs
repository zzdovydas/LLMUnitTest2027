using Xunit;

namespace focal.Tests
{
    public class Method_id_41Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBubbleSortWithEmptyArray() { int[] arr = new int[0]; Method_id_41.BubbleSort(arr); Assert.Empty(arr); }
[Fact] internal void TestBubbleSortWithSingleElement() { int[] arr = new int[] { 5 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] internal void TestBubbleSortWithTwoElementsInOrder() { int[] arr = new int[] { 1, 2 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestBubbleSortWithTwoElementsOutOfOrder() { int[] arr = new int[] { 2, 1 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestBubbleSortWithMultipleElementsUnsorted() { int[] arr = new int[] { 5, 3, 8, 1, 2 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, arr); }
[Fact] internal void TestBubbleSortWithMultipleElementsAlreadySorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestBubbleSortWithMultipleElementsReverseSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestBubbleSortWithDuplicateElements() { int[] arr = new int[] { 3, 1, 3, 2, 1 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, arr); }
[Fact] internal void TestBubbleSortWithNegativeNumbers() { int[] arr = new int[] { -5, 3, -1, 0, 2 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, arr); }
[Fact] internal void TestBubbleSortWithAllSameElements() { int[] arr = new int[] { 7, 7, 7, 7 }; Method_id_41.BubbleSort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }

    }
}
