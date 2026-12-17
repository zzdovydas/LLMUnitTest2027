using Xunit;

namespace focal.Tests
{
    public class Method_id_41Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] input = new int[] { 5, 3, 8, 1, 2 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, input); }
[Fact] public void TestAlreadySortedArrayRemainsSame() { int[] input = new int[] { 1, 2, 3, 4 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4 }, input); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 9, 7, 5, 3, 1 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, input); }
[Fact] public void TestEmptyArrayDoesNotThrow() { int[] input = new int[0]; Method_id_41.BubbleSort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsSame() { int[] input = new int[] { 42 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 42 }, input); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 4, 2, 4, 1, 2 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 2, 4, 4 }, input); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] input = new int[] { 0, -5, 3, -1 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { -5, -1, 0, 3 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_41.BubbleSort(null)); }
[Fact] public void TestTwoElementArrayIsSwapped() { int[] input = new int[] { 2, 1 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 1, 2 }, input); }

    }
}
