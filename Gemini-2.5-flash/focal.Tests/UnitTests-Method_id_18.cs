using Xunit;

namespace focal.Tests
{
    public class Method_id_18Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBubbleSortMinNullArrayThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_18.BubbleSortMin(input)); }
[Fact] public void TestBubbleSortMinEmptyArrayReturnsEmptyArray() { int[] input = new int[0]; int[] result = Method_id_18.BubbleSortMin(input); Assert.Empty(result); }
[Fact] public void TestBubbleSortMinSingleElementArrayReturnsSameArray() { int[] input = new int[] { 42 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestBubbleSortMinAlreadySortedDescendingReturnsSameArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 5, 4, 3, 2, 1 }, result); }
[Fact] public void TestBubbleSortMinReverseSortedAscendingSortsDescending() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 5, 4, 3, 2, 1 }, result); }
[Fact] public void TestBubbleSortMinUnsortedArrayWithDuplicatesSortsCorrectly() { int[] input = new int[] { 5, 2, 8, 2, 5, 1 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 8, 5, 5, 2, 2, 1 }, result); }
[Fact] public void TestBubbleSortMinArrayWithNegativeNumbersSortsCorrectly() { int[] input = new int[] { -5, -2, -8, -1 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { -1, -2, -5, -8 }, result); }
[Fact] public void TestBubbleSortMinArrayWithMixedNumbersSortsCorrectly() { int[] input = new int[] { 0, -3, 7, -1, 5, 2 }; int[] result = Method_id_18.BubbleSortMin(input); Assert.Equal(new int[] { 7, 5, 2, 0, -1, -3 }, result); }

    }
}
