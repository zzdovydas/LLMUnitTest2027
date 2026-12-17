using Xunit;

namespace focal.Tests
{
    public class Method_id_394Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { int[] input = new int[0]; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[0], result); }
[Fact] public void TestSingleElementArrayReturnsSame() { int[] input = new int[] { 42 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestSortedArrayReturnsSame() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestUnsortedArrayReturnsSorted() { int[] input = new int[] { 3, 1, 4, 5, 2 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { int[] input = new int[] { 2, 3, 2, 1, 1 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 1, 2, 2, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { int[] input = new int[] { -1, 3, -5, 2, 0 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestArrayAlreadySortedWithDuplicatesRemainsTheSame() { int[] input = new int[] { 1, 1, 2, 3, 3 }; int[] result = Method_id_394.selectionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }

    }
}
