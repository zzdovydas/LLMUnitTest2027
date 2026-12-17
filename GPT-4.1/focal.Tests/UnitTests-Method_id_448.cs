using Xunit;

namespace focal.Tests
{
    public class Method_id_448Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { int[] input = new int[0]; var result = Method_id_448.performSelectionSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSame() { int[] input = new int[] { 5 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] input = new int[] { 1, 2, 3, 4, 5 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayBecomesSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesSortsCorrectly() { int[] input = new int[] { 4, 2, 5, 2, 3 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { 2, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { int[] input = new int[] { -1, -3, 2, -2, 0 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { -3, -2, -1, 0, 2 }, result); }
[Fact] public void TestAllElementsEqualRemainsUnchanged() { int[] input = new int[] { 7, 7, 7, 7 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] public void TestArrayWithMinMaxIntSortsCorrectly() { int[] input = new int[] { int.MaxValue, int.MinValue, 0, 1, -1 }; var result = Method_id_448.performSelectionSort(input); Assert.Equal(new int[] { int.MinValue, -1, 0, 1, int.MaxValue }, result); }

    }
}
