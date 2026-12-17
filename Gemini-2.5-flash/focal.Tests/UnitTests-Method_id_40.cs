using Xunit;

namespace focal.Tests
{
    public class Method_id_40Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void InsertionSortThrowsNullReferenceExceptionForNullInput() { int[] nullArray = null; Assert.Throws<NullReferenceException>(() => Method_id_40.InsertionSort(nullArray)); }
[Fact] public void InsertionSortHandlesEmptyArrayCorrectly() { int[] emptyArray = new int[] {}; Method_id_40.InsertionSort(emptyArray); Assert.Empty(emptyArray); }
[Fact] public void InsertionSortHandlesSingleElementArrayCorrectly() { int[] singleElementArray = new int[] {7}; Method_id_40.InsertionSort(singleElementArray); Assert.Equal(new int[] {7}, singleElementArray); }
[Fact] public void InsertionSortHandlesAlreadySortedArrayCorrectly() { int[] sortedArray = new int[] {1, 2, 3, 4, 5}; int[] expectedArray = new int[] {1, 2, 3, 4, 5}; Method_id_40.InsertionSort(sortedArray); Assert.Equal(expectedArray, sortedArray); }
[Fact] public void InsertionSortHandlesReverseSortedArrayCorrectly() { int[] reverseSortedArray = new int[] {5, 4, 3, 2, 1}; int[] expectedArray = new int[] {1, 2, 3, 4, 5}; Method_id_40.InsertionSort(reverseSortedArray); Assert.Equal(expectedArray, reverseSortedArray); }
[Fact] public void InsertionSortHandlesArrayWithDuplicatesCorrectly() { int[] arrayWithDuplicates = new int[] {3, 1, 4, 1, 5, 9, 2, 6}; int[] expectedArray = new int[] {1, 1, 2, 3, 4, 5, 6, 9}; Method_id_40.InsertionSort(arrayWithDuplicates); Assert.Equal(expectedArray, arrayWithDuplicates); }
[Fact] public void InsertionSortHandlesArrayWithNegativeNumbersCorrectly() { int[] arrayWithNegatives = new int[] {-5, -1, -10, 0}; int[] expectedArray = new int[] {-10, -5, -1, 0}; Method_id_40.InsertionSort(arrayWithNegatives); Assert.Equal(expectedArray, arrayWithNegatives); }
[Fact] public void InsertionSortHandlesMixedPositiveNegativeZeroCorrectly() { int[] mixedArray = new int[] {3, -1, 0, 5, -2}; int[] expectedArray = new int[] {-2, -1, 0, 3, 5}; Method_id_40.InsertionSort(mixedArray); Assert.Equal(expectedArray, mixedArray); }

    }
}
