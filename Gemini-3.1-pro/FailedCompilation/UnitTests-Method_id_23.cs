using Xunit;

namespace focal.Tests
{
    public class Method_id_23Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { Method_id_23 obj = new Method_id_23(); int[] input = new int[0]; int[] result = obj.SelectionSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementReturnsSameArray() { Method_id_23 obj = new Method_id_23(); int[] input = new int[] { 5 }; int[] result = obj.SelectionSort(input); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestUnsortedArrayReturnsSorted() { Method_id_23 obj = new Method_id_23(); int[] input = new int[] { 64, 25, 12, 22, 11 }; int[] result = obj.SelectionSort(input); Assert.Equal(new int[] { 11, 12, 22, 25, 64 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSorted() { Method_id_23 obj = new Method_id_23(); int[] input = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 }; int[] result = obj.SelectionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3, 4, 5, 5, 6, 9 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSorted() { Method_id_23 obj = new Method_id_23(); int[] input = new int[] { -3, 5, -1, 0, 2 }; int[] result = obj.SelectionSort(input); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameOrder() { Method_id_23 obj = new Method_id_23(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = obj.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSorted() { Method_id_23 obj = new Method_id_23(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = obj.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Method_id_23 obj = new Method_id_23(); Assert.Throws<NullReferenceException>(() => obj.SelectionSort(null)); }

    }
}
