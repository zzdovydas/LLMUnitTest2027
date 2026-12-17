using Xunit;

namespace focal.Tests
{
    public class Method_id_23Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_23(); int[] input = new int[0]; int[] result = instance.SelectionSort(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_23(); int[] input = new int[] { 5 }; int[] result = instance.SelectionSort(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] public void TestTwoElementsAlreadySortedReturnsSameOrder() { var instance = new Method_id_23(); int[] input = new int[] { 1, 2 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] public void TestTwoElementsUnsortedReturnsSortedArray() { var instance = new Method_id_23(); int[] input = new int[] { 2, 1 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] public void TestMultipleElementsUnsortedReturnsSortedArray() { var instance = new Method_id_23(); int[] input = new int[] { 5, 2, 8, 1, 9 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 5, 8, 9 }, result); }
[Fact] public void TestMultipleElementsAlreadySortedReturnsSameArray() { var instance = new Method_id_23(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicateValuesReturnsSortedArray() { var instance = new Method_id_23(); int[] input = new int[] { 3, 1, 3, 2, 1 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeValuesReturnsSortedArray() { var instance = new Method_id_23(); int[] input = new int[] { -5, 3, -1, 0, 2 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestArrayInReverseOrderReturnsSortedArray() { var instance = new Method_id_23(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithAllSameElementsReturnsSameArray() { var instance = new Method_id_23(); int[] input = new int[] { 7, 7, 7, 7 }; int[] result = instance.SelectionSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }

    }
}
