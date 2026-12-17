using Xunit;

namespace focal.Tests
{
    public class Method_id_16Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { int[] input = new int[0]; Method_id_16.Bubble_Sort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] input = new int[] { 5 }; Method_id_16.Bubble_Sort(input); Assert.Single(input); Assert.Equal(5, input[0]); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_16.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestReverseSortedArrayBecomesSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_16.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; Method_id_16.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] input = new int[] { -2, -5, 0, 3, 1 }; int[] expected = new int[] { -5, -2, 0, 1, 3 }; Method_id_16.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestAllElementsSameArrayRemainsUnchanged() { int[] input = new int[] { 7, 7, 7, 7 }; int[] expected = new int[] { 7, 7, 7, 7 }; Method_id_16.Bubble_Sort(input); Assert.Equal(expected, input); }

    }
}
