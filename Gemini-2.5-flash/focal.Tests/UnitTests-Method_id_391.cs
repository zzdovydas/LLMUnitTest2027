using Xunit;

namespace focal.Tests
{
    public class Method_id_391Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBubbleSortEmptyArray() { int[] array = new int[0]; int[] expected = new int[0]; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortSingleElementArray() { int[] array = new int[] { 7 }; int[] expected = new int[] { 7 }; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortAlreadySortedArray() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortReverseSortedArray() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortArrayWithDuplicates() { int[] array = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortArrayWithNegativeNumbers() { int[] array = new int[] { -5, -2, -8, -1 }; int[] expected = new int[] { -8, -5, -2, -1 }; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortArrayWithMixedNumbers() { int[] array = new int[] { 0, -3, 5, -1, 2 }; int[] expected = new int[] { -3, -1, 0, 2, 5 }; int[] actual = Method_id_391.bubbleSort(array); Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_391.bubbleSort(null)); }

    }
}
