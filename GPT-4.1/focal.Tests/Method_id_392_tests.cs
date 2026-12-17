using Xunit;

namespace focal.Tests
{
    public class Method_id_392Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { var input = new int[0]; var result = Method_id_392.insertionSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var input = new int[] { 5 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { var input = new int[] { 1, 2, 3, 4, 5 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArraySortsToAscending() { var input = new int[] { 5, 4, 3, 2, 1 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSortedCorrectly() { var input = new int[] { 3, 1, 2, 3, 1 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { var input = new int[] { -2, 3, 1, -5, 0 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { -5, -2, 0, 1, 3 }, result); }
[Fact] public void TestAllSameElementArrayReturnsSameArray() { var input = new int[] { 7, 7, 7, 7 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] public void TestArrayWithMinAndMaxIntValues() { var input = new int[] { int.MaxValue, int.MinValue, 0 }; var result = Method_id_392.insertionSort(input); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, result); }

    }
}
