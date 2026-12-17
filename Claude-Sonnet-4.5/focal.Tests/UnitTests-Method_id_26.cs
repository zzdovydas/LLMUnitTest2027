using Xunit;

namespace focal.Tests
{
    public class Method_id_26Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyArray() { int[] inputArray = new int[0]; Method_id_26.Sort(inputArray); Assert.Equal(new int[0], inputArray); }
[Fact] public void TestSortSingleElementArray() { int[] inputArray = new int[] { 5 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 5 }, inputArray); }
[Fact] public void TestSortAlreadySortedArray() { int[] inputArray = new int[] { 1, 2, 3, 4, 5 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, inputArray); }
[Fact] public void TestSortReverseSortedArray() { int[] inputArray = new int[] { 5, 4, 3, 2, 1 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, inputArray); }
[Fact] public void TestSortUnsortedArray() { int[] inputArray = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }, inputArray); }
[Fact] public void TestSortArrayWithDuplicates() { int[] inputArray = new int[] { 4, 2, 4, 2, 1 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2, 2, 4, 4 }, inputArray); }
[Fact] public void TestSortArrayWithNegativeNumbers() { int[] inputArray = new int[] { -3, -1, -4, -1, -5 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { -5, -4, -3, -1, -1 }, inputArray); }
[Fact] public void TestSortArrayWithMixedPositiveAndNegative() { int[] inputArray = new int[] { 3, -1, 4, -5, 2 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { -5, -1, 2, 3, 4 }, inputArray); }
[Fact] public void TestSortTwoElementsOutOfOrder() { int[] inputArray = new int[] { 2, 1 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2 }, inputArray); }
[Fact] public void TestSortTwoElementsInOrder() { int[] inputArray = new int[] { 1, 2 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 1, 2 }, inputArray); }
[Fact] public void TestSortArrayWithAllSameElements() { int[] inputArray = new int[] { 7, 7, 7, 7, 7 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { 7, 7, 7, 7, 7 }, inputArray); }
[Fact] public void TestSortArrayWithZeros() { int[] inputArray = new int[] { 0, -1, 0, 1, 0 }; Method_id_26.Sort(inputArray); Assert.Equal(new int[] { -1, 0, 0, 0, 1 }, inputArray); }

    }
}
