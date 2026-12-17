using Xunit;

namespace focal.Tests
{
    public class Method_id_16Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArray() { int[] bsArr = new int[0]; int[] expected = new int[0]; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestSingleElementArray() { int[] bsArr = new int[] { 5 }; int[] expected = new int[] { 5 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestAlreadySortedArray() { int[] bsArr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestReverseSortedArray() { int[] bsArr = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestUnsortedArrayWithDuplicates() { int[] bsArr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestUnsortedArrayNoDuplicates() { int[] bsArr = new int[] { 6, 2, 8, 1, 5 }; int[] expected = new int[] { 1, 2, 5, 6, 8 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestArrayWithNegativeNumbers() { int[] bsArr = new int[] { -3, -1, -5, -2 }; int[] expected = new int[] { -5, -3, -2, -1 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestArrayWithMixedPositiveAndNegativeNumbers() { int[] bsArr = new int[] { 3, -1, 0, 5, -2 }; int[] expected = new int[] { -2, -1, 0, 3, 5 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestArrayWithZeroAndPositiveNumbers() { int[] bsArr = new int[] { 0, 5, 1, 3, 2 }; int[] expected = new int[] { 0, 1, 2, 3, 5 }; Method_id_16.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }

    }
}
