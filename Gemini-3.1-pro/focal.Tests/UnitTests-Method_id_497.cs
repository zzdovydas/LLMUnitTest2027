using Xunit;

namespace focal.Tests
{
    public class Method_id_497Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_497(); int[] input = new int[0]; int[] expected = new int[0]; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_497(); int[] input = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void TestUnsortedArrayReturnsSortedArray() { var instance = new Method_id_497(); int[] input = new int[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 }; int[] expected = new int[] { 1, 1, 2, 3, 3, 4, 5, 5, 6, 9 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { var instance = new Method_id_497(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithIdenticalElementsReturnsSameArray() { var instance = new Method_id_497(); int[] input = new int[] { 2, 2, 2, 2 }; int[] expected = new int[] { 2, 2, 2, 2 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { var instance = new Method_id_497(); int[] input = new int[] { -3, -1, -4, -1, 5, -9, 2, 6, -5, 3 }; int[] expected = new int[] { -9, -5, -4, -3, -1, -1, 2, 3, 5, 6 }; int[] result = instance.QuickSort(input); Assert.Equal(expected, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_497(); Assert.Throws<NullReferenceException>(() => instance.QuickSort(null)); }

    }
}
