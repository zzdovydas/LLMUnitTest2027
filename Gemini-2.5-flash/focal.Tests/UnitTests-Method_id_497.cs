using Xunit;

namespace focal.Tests
{
    public class Method_id_497Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {}; int[] expectedArray = new int[] {}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSingleElementArrayReturnsSame() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {5}; int[] expectedArray = new int[] {5}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestSortedArrayReturnsSame() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {1, 2, 3, 4, 5}; int[] expectedArray = new int[] {1, 2, 3, 4, 5}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {5, 4, 3, 2, 1}; int[] expectedArray = new int[] {1, 2, 3, 4, 5}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {3, 1, 4, 1, 5, 9, 2, 6, 5, 3}; int[] expectedArray = new int[] {1, 1, 2, 3, 3, 4, 5, 5, 6, 9}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {-5, 0, -2, 3, -1}; int[] expectedArray = new int[] {-5, -2, -1, 0, 3}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestArrayWithAllSameElementsReturnsSame() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {7, 7, 7, 7}; int[] expectedArray = new int[] {7, 7, 7, 7}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }
[Fact] public void TestMixedNumbersReturnsSorted() { Method_id_497 instance = new Method_id_497(); int[] inputArray = new int[] {10, -3, 0, 8, -1, 5, 2}; int[] expectedArray = new int[] {-3, -1, 0, 2, 5, 8, 10}; int[] actualArray = instance.QuickSort(inputArray); Assert.Equal(expectedArray, actualArray); }

    }
}
