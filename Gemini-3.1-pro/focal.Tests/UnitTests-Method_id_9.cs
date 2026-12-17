using Xunit;

namespace focal.Tests
{
    public class Method_id_9Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_9.Bubble_Sort(null)); }
[Fact] public void TestEmptyArrayDoesNothing() { int[] arr = new int[0]; Method_id_9.Bubble_Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayDoesNothing() { int[] arr = new int[] { 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] public void TestSortedArrayRemainsSorted() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestUnsortedArraySortsCorrectly() { int[] arr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3, 4, 5, 5, 6, 9 }, arr); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestNegativeElementsArraySortsCorrectly() { int[] arr = new int[] { -3, -1, -4, -1, -5, -9, -2, -6, -5, -3 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { -9, -6, -5, -5, -4, -3, -3, -2, -1, -1 }, arr); }
[Fact] public void TestAllSameElementsArrayRemainsSame() { int[] arr = new int[] { 2, 2, 2, 2 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 2, 2, 2, 2 }, arr); }

    }
}
