using Xunit;

namespace focal.Tests
{
    public class Method_id_41Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestBubbleSortEmptyArray() { int[] input = new int[0]; Method_id_41.BubbleSort(input); Assert.Empty(input); }
[Fact] void TestBubbleSortSingleElementArray() { int[] input = new int[] {5}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {5}, input); }
[Fact] void TestBubbleSortAlreadySortedArray() { int[] input = new int[] {1, 2, 3, 4, 5}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {1, 2, 3, 4, 5}, input); }
[Fact] void TestBubbleSortReverseSortedArray() { int[] input = new int[] {5, 4, 3, 2, 1}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {1, 2, 3, 4, 5}, input); }
[Fact] void TestBubbleSortUnsortedArray() { int[] input = new int[] {3, 1, 4, 1, 5, 9, 2, 6}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {1, 1, 2, 3, 4, 5, 6, 9}, input); }
[Fact] void TestBubbleSortWithDuplicateElements() { int[] input = new int[] {5, 2, 5, 1, 2}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {1, 2, 2, 5, 5}, input); }
[Fact] void TestBubbleSortWithNegativeNumbers() { int[] input = new int[] {-3, -1, -5, -2}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {-5, -3, -2, -1}, input); }
[Fact] void TestBubbleSortWithMixedNumbers() { int[] input = new int[] {0, -5, 10, -2, 7}; Method_id_41.BubbleSort(input); Assert.Equal(new int[] {-5, -2, 0, 7, 10}, input); }

    }
}
