using Xunit;

namespace focal.Tests
{
    public class Method_id_37Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortArrayNullInputThrowsNullReferenceException() { int[] nullArray = null; Assert.Throws<NullReferenceException>(() => Method_id_37.SortArray(nullArray)); }
[Fact] public void TestSortArrayEmptyInputReturnsEmptyArray() { int[] inputArray = new int[0]; int[] expectedArray = new int[0]; int[] actualArray = Method_id_37.SortArray(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSortArraySingleElementReturnsSameArray() { int[] inputArray = {7}; int[] expectedArray = {7}; int[] actualArray = Method_id_37.SortArray(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSortArrayAlreadySortedInputReturnsSameArray() { int[] inputArray = {1, 2, 3, 4, 5}; int[] expectedArray = {1, 2, 3, 4, 5}; int[] actualArray = Method_id_37.SortArray(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSortArrayReverseSortedInputSortsCorrectly() { int[] inputArray = {5, 4, 3, 2, 1}; int[] expectedArray = {1, 2, 3, 4, 5}; int[] actualArray = Method_id_37.SortArray(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSortArrayWithDuplicatesSortsCorrectly() { int[] inputArray = {4, 2, 9, 20, 15, 8, 2, 4, 5, 16, 23}; int[] expectedArray = {2, 2, 4, 4, 5, 8, 9, 15, 16, 20, 23}; int[] actualArray = Method_id_37.SortArray(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSortArrayWithNegativeNumbersSortsCorrectly() { int[] inputArray = {-5, 0, -2, 3, -1}; int[] expectedArray = {-5, -2, -1, 0, 3}; int[] actualArray = Method_id_37.SortArray(inputArray); Assert.Equal(expectedArray, actualArray); }

    }
}
