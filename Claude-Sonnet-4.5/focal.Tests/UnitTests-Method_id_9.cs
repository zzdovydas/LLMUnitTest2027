using Xunit;

namespace focal.Tests
{
    public class Method_id_9Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_9.Bubble_Sort(arr); Assert.Empty(arr); }
[Fact] internal void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] internal void TestTwoElementsAlreadySortedRemainsUnchanged() { int[] arr = new int[] { 1, 2 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestTwoElementsUnsortedGetsSorted() { int[] arr = new int[] { 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] internal void TestMultipleElementsAlreadySortedRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestMultipleElementsReverseSortedGetsSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] internal void TestMultipleElementsRandomOrderGetsSorted() { int[] arr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, arr); }
[Fact] internal void TestArrayWithDuplicatesGetsSorted() { int[] arr = new int[] { 5, 2, 8, 2, 9, 1, 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 2, 5, 5, 8, 9 }, arr); }
[Fact] internal void TestArrayWithNegativeNumbersGetsSorted() { int[] arr = new int[] { -3, 5, -1, 0, 2, -8 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { -8, -3, -1, 0, 2, 5 }, arr); }
[Fact] internal void TestArrayWithAllSameElementsRemainsUnchanged() { int[] arr = new int[] { 7, 7, 7, 7, 7 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, arr); }
[Fact] internal void TestThreeElementsRequiringMultipleSwaps() { int[] arr = new int[] { 3, 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] internal void TestArrayWithMinAndMaxIntValues() { int[] arr = new int[] { int.MaxValue, 0, int.MinValue, 100 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { int.MinValue, 0, 100, int.MaxValue }, arr); }

    }
}
