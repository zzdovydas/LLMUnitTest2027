using Xunit;

namespace focal.Tests
{
    public class Method_id_16Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNothing() { int[] input = new int[0]; Method_id_16.Bubble_Sort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] input = new int[] { 5 }; Method_id_16.Bubble_Sort(input); Assert.Single(input); Assert.Equal(5, input[0]); }
[Fact] public void TestSortedArrayRemainsSorted() { int[] input = new int[] { 1, 2, 3, 4, 5 }; Method_id_16.Bubble_Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; Method_id_16.Bubble_Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 3, 1, 2, 1, 3 }; Method_id_16.Bubble_Sort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, input); }
[Fact] public void TestArrayWithNegativesIsSorted() { int[] input = new int[] { -1, -5, 0, 2, -3 }; Method_id_16.Bubble_Sort(input); Assert.Equal(new int[] { -5, -3, -1, 0, 2 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_16.Bubble_Sort(input)); }

    }
}
