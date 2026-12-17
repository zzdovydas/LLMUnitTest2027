using Xunit;

namespace focal.Tests
{
    public class Method_id_9Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] arr = new int[] { 5, 3, 8, 1, 2 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, arr); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_9.Bubble_Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 42 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 42 }, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] arr = new int[] { 3, 1, 2, 3, 1, 2 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 2, 3, 3 }, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] arr = new int[] { 0, -5, 3, -1, 2 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, arr); }
[Fact] public void TestTwoElementsAreSwapped() { int[] arr = new int[] { 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2 }, arr); }
[Fact] public void TestAllEqualElementsRemainUnchanged() { int[] arr = new int[] { 7, 7, 7, 7 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 7, 7, 7, 7 }, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_9.Bubble_Sort(null)); }

    }
}
