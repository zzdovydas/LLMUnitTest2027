using Xunit;

namespace focal.Tests
{
    public class Method_id_22Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBubbleSortNullInputThrowsNullReferenceException() { Method_id_22 instance = new Method_id_22(); int[] param = null; Assert.Throws<NullReferenceException>(() => instance.BubbleSort(param)); }
[Fact] public void TestBubbleSortEmptyArrayReturnsEmptyArray() { Method_id_22 instance = new Method_id_22(); int[] param = new int[0]; int[] expected = new int[0]; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortSingleElementArrayReturnsSameArray() { Method_id_22 instance = new Method_id_22(); int[] param = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortAlreadySortedArrayReturnsSameArray() { Method_id_22 instance = new Method_id_22(); int[] param = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortReverseSortedArraySortsCorrectly() { Method_id_22 instance = new Method_id_22(); int[] param = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortArrayWithDuplicatesSortsCorrectly() { Method_id_22 instance = new Method_id_22(); int[] param = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortArrayWithNegativeNumbersSortsCorrectly() { Method_id_22 instance = new Method_id_22(); int[] param = new int[] { -3, -1, -5, -2, -4 }; int[] expected = new int[] { -5, -4, -3, -2, -1 }; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortArrayWithMixedNumbersSortsCorrectly() { Method_id_22 instance = new Method_id_22(); int[] param = new int[] { 0, -5, 10, -1, 7, 2 }; int[] expected = new int[] { -5, -1, 0, 2, 7, 10 }; int[] actual = instance.BubbleSort(param); Assert.Equal(expected, actual); }

    }
}
