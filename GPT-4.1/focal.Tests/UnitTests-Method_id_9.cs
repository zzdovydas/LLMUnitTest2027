using Xunit;

namespace focal.Tests
{
    public class Method_id_9Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 42 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 42 }, arr); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new int[] { 5, 4, 3, 2, 1 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestArrayWithDuplicatesGetsSorted() { int[] arr = new int[] { 3, 1, 2, 1, 3 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, arr); }
[Fact] public void TestEmptyArrayRemainsUnchanged() { int[] arr = new int[0]; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[0], arr); }
[Fact] public void TestArrayWithNegativeAndPositiveNumbers() { int[] arr = new int[] { -2, 3, 0, -1, 2 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { -2, -1, 0, 2, 3 }, arr); }
[Fact] public void TestArrayWithAllEqualValuesRemainsUnchanged() { int[] arr = new int[] { 5, 5, 5, 5 }; Method_id_9.Bubble_Sort(arr); Assert.Equal(new int[] { 5, 5, 5, 5 }, arr); }

    }
}
