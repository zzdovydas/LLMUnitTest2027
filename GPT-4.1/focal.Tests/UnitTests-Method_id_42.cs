using Xunit;

namespace focal.Tests
{
    public class Method_id_42Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSelectionSortWithEmptyArray() { int[] input = new int[0]; Method_id_42.SelectionSort(input); Assert.Empty(input); }
[Fact] public void TestSelectionSortWithSingleElement() { int[] input = new int[] { 5 }; int[] expected = new int[] { 5 }; Method_id_42.SelectionSort(input); Assert.Equal(expected, input); }
[Fact] public void TestSelectionSortWithSortedArray() { int[] input = new int[] {1, 2, 3, 4}; int[] expected = new int[] {1, 2, 3, 4}; Method_id_42.SelectionSort(input); Assert.Equal(expected, input); }
[Fact] public void TestSelectionSortWithReverseSortedArray() { int[] input = new int[] {4, 3, 2, 1}; int[] expected = new int[] {1, 2, 3, 4}; Method_id_42.SelectionSort(input); Assert.Equal(expected, input); }
[Fact] public void TestSelectionSortWithDuplicates() { int[] input = new int[] {2, 3, 2, 1}; int[] expected = new int[] {1, 2, 2, 3}; Method_id_42.SelectionSort(input); Assert.Equal(expected, input); }
[Fact] public void TestSelectionSortWithNegativeNumbers() { int[] input = new int[] { 0, -2, 5, 1, -3 }; int[] expected = new int[] { -3, -2, 0, 1, 5 }; Method_id_42.SelectionSort(input); Assert.Equal(expected, input); }
[Fact] public void TestSelectionSortWithAllEqualElements() { int[] input = new int[] { 7, 7, 7, 7 }; int[] expected = new int[] { 7, 7, 7, 7 }; Method_id_42.SelectionSort(input); Assert.Equal(expected, input); }

    }
}
