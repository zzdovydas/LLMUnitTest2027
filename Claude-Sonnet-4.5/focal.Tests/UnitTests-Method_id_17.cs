using Xunit;

namespace focal.Tests
{
    public class Method_id_17Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_17(); int[] input = new int[0]; int[] result = Method_id_17.BubbleSortMax(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_17(); int[] input = new int[] { 5 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] public void TestTwoElementsAlreadySortedReturnsSameOrder() { var instance = new Method_id_17(); int[] input = new int[] { 1, 2 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] public void TestTwoElementsUnsortedReturnsSortedArray() { var instance = new Method_id_17(); int[] input = new int[] { 2, 1 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] public void TestMultipleElementsUnsortedReturnsSortedArray() { var instance = new Method_id_17(); int[] input = new int[] { 5, 3, 8, 1, 2 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, result); }
[Fact] public void TestMultipleElementsAlreadySortedReturnsSameArray() { var instance = new Method_id_17(); int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestMultipleElementsReverseSortedReturnsSortedArray() { var instance = new Method_id_17(); int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { var instance = new Method_id_17(); int[] input = new int[] { 3, 1, 2, 3, 1 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { var instance = new Method_id_17(); int[] input = new int[] { -5, 3, -1, 0, 2 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestArrayWithAllSameElementsReturnsSameArray() { var instance = new Method_id_17(); int[] input = new int[] { 7, 7, 7, 7 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Equal(new int[] { 7, 7, 7, 7 }, result); }
[Fact] public void TestArrayModifiesOriginalArray() { var instance = new Method_id_17(); int[] input = new int[] { 3, 1, 2 }; int[] result = Method_id_17.BubbleSortMax(input); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2, 3 }, input); }

    }
}
