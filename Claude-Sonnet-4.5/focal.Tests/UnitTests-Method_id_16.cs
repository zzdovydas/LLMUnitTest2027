using Xunit;

namespace focal.Tests
{
    public class Method_id_16Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNotThrow() { int[] arr = new int[0]; Method_id_16.Bubble_Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsSame() { int[] arr = new int[] { 5 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] public void TestTwoElementsAlreadySortedRemainsSame() { int[] arr = new int[] { 1, 2 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] public void TestTwoElementsUnsortedGetsSorted() { int[] arr = new int[] { 2, 1 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] public void TestMultipleElementsUnsortedGetsSorted() { int[] arr = new int[] { 5, 2, 8, 1, 9 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, arr); }
[Fact] public void TestMultipleElementsAlreadySortedRemainsSame() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestReverseSortedArrayGetsSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestArrayWithDuplicatesGetsSorted() { int[] arr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 5, 6, 9 }, arr); }
[Fact] public void TestArrayWithAllSameElementsRemainsSame() { int[] arr = new int[] { 7, 7, 7, 7, 7 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, arr); }
[Fact] public void TestArrayWithNegativeNumbersGetsSorted() { int[] arr = new int[] { -5, 3, -1, 0, 8, -3 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { -5, -3, -1, 0, 3, 8 }, arr); }
[Fact] public void TestLargeArrayGetsSorted() { int[] arr = new int[] { 64, 34, 25, 12, 22, 11, 90, 88, 45, 50, 23, 36, 18, 77 }; Method_id_16.Bubble_Sort(arr); Assert.Equal(new int[] { 11, 12, 18, 22, 23, 25, 34, 36, 45, 50, 64, 77, 88, 90 }, arr); }

    }
}
