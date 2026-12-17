using Xunit;

namespace focal.Tests
{
    public class Method_id_22Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_22(); int[] input = new int[0]; int[] result = instance.BubbleSort(input); Assert.Equal(new int[0], result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_22(); int[] input = new int[] { 42 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { var instance = new Method_id_22(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { var instance = new Method_id_22(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { var instance = new Method_id_22(); int[] input = new int[] { 3, 1, 2, 3, 2 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { var instance = new Method_id_22(); int[] input = new int[] { -1, -3, 2, 1, 0 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { -3, -1, 0, 1, 2 }, result); }
[Fact] public void TestArrayWithAllEqualElementsReturnsSameArray() { var instance = new Method_id_22(); int[] input = new int[] { 7, 7, 7, 7 }; int[] result = instance.BubbleSort(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }

    }
}
