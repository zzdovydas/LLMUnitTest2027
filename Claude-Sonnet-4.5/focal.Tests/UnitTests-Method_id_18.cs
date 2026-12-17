using Xunit;

namespace focal.Tests
{
    public class Method_id_18Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_18.BubbleSortMin(input); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] input = new int[] { 5 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Single(result); Assert.Equal(5, result[0]); }
[Fact] public void TestTwoElementsAlreadySortedDescending() { int[] input = new int[] { 10, 5 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 10, 5 }, result); }
[Fact] public void TestTwoElementsNeedSwapping() { int[] input = new int[] { 5, 10 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 10, 5 }, result); }
[Fact] public void TestMultipleElementsSortedDescending() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 5, 4, 3, 2, 1 }, result); }
[Fact] public void TestMultipleElementsRandomOrder() { int[] input = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 9, 6, 5, 4, 3, 2, 1, 1 }, result); }
[Fact] public void TestArrayWithDuplicates() { int[] input = new int[] { 5, 5, 5, 5 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 5, 5, 5, 5 }, result); }
[Fact] public void TestArrayWithNegativeNumbers() { int[] input = new int[] { -3, -1, -4, -2 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { -1, -2, -3, -4 }, result); }
[Fact] public void TestArrayWithMixedPositiveAndNegative() { int[] input = new int[] { -5, 3, -2, 8, 0 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 8, 3, 0, -2, -5 }, result); }
[Fact] public void TestArrayModifiesOriginalArray() { int[] input = new int[] { 3, 1, 2 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Same(input, result); Assert.Equal(new int[] { 3, 2, 1 }, input); }

    }
}
