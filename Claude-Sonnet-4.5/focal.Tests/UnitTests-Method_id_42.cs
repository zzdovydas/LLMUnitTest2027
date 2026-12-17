using Xunit;

namespace focal.Tests
{
    public class Method_id_42Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSelectionSortWithNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_42.SelectionSort(null)); }
[Fact] public void TestSelectionSortWithEmptyArray() { int[] arr = new int[0]; Method_id_42.SelectionSort(arr); Assert.Empty(arr); }
[Fact] public void TestSelectionSortWithSingleElement() { int[] arr = new int[] { 5 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 5 }, arr); }
[Fact] public void TestSelectionSortWithTwoElements() { int[] arr = new int[] { 5, 3 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 5, 3 }, arr); }
[Fact] public void TestSelectionSortWithThreeElementsAlreadySorted() { int[] arr = new int[] { 1, 2, 3 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] public void TestSelectionSortWithThreeElementsReverseSorted() { int[] arr = new int[] { 3, 2, 1 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 2, 1, 3 }, arr); }
[Fact] public void TestSelectionSortWithMultipleElements() { int[] arr = new int[] { 64, 25, 12, 22, 11 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 11, 12, 22, 25, 64 }, arr); }
[Fact] public void TestSelectionSortWithDuplicateElements() { int[] arr = new int[] { 5, 2, 8, 2, 9 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 2, 2, 5, 8, 9 }, arr); }
[Fact] public void TestSelectionSortWithNegativeNumbers() { int[] arr = new int[] { -5, -1, -10, -3 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { -10, -5, -3, -1 }, arr); }
[Fact] public void TestSelectionSortWithMixedPositiveAndNegative() { int[] arr = new int[] { 3, -1, 4, -2, 0 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { -2, -1, 0, 3, 4 }, arr); }
[Fact] public void TestSelectionSortBranchCoverageWhenSecondNumberIsSmaller() { int[] arr = new int[] { 5, 1, 3, 2 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 1, 2, 3, 5 }, arr); }
[Fact] public void TestSelectionSortBranchCoverageWhenSecondNumberIsNotSmaller() { int[] arr = new int[] { 1, 5, 3, 7 }; Method_id_42.SelectionSort(arr); Assert.Equal(new int[] { 1, 3, 5, 7 }, arr); }

    }
}
