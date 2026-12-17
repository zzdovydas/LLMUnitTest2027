using Xunit;

namespace focal.Tests
{
    public class Method_id_23Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Method_id_23 instance = new Method_id_23(); int[] input = null; Assert.Throws<NullReferenceException>(() => instance.SelectionSort(input)); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {}; int[] expected = new int[] {}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {5}; int[] expected = new int[] {5}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestAlreadySortedArray() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {1, 2, 3, 4, 5}; int[] expected = new int[] {1, 2, 3, 4, 5}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseSortedArray() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {5, 4, 3, 2, 1}; int[] expected = new int[] {1, 2, 3, 4, 5}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestUnsortedArray() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {3, 1, 4, 1, 5, 9, 2, 6}; int[] expected = new int[] {1, 1, 2, 3, 4, 5, 6, 9}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithDuplicates() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {4, 2, 4, 1, 3, 2}; int[] expected = new int[] {1, 2, 2, 3, 4, 4}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithNegativeNumbers() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {-3, -1, -5, -2, -4}; int[] expected = new int[] {-5, -4, -3, -2, -1}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithMixedPositiveAndNegativeNumbers() { Method_id_23 instance = new Method_id_23(); int[] input = new int[] {5, -2, 0, 3, -1, 4}; int[] expected = new int[] {-2, -1, 0, 3, 4, 5}; int[] actual = instance.SelectionSort(input); Assert.Equal(expected, actual); }

    }
}
