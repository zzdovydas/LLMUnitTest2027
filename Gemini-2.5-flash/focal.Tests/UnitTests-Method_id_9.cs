using Xunit;

namespace focal.Tests
{
    public class Method_id_9Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] bsArr = new int[0]; Method_id_9.Bubble_Sort(bsArr); Assert.Empty(bsArr); }
[Fact] public void TestSingleElementArrayStaysSame() { int[] bsArr = new int[] { 42 }; Method_id_9.Bubble_Sort(bsArr); Assert.Single(bsArr, 42); }
[Fact] public void TestAlreadySortedArrayStaysSorted() { int[] bsArr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestReverseSortedArrayIsSortedCorrectly() { int[] bsArr = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestUnsortedArrayWithDuplicatesIsSorted() { int[] bsArr = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; Method_id_9.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestUnsortedArrayWithNegativeNumbersIsSorted() { int[] bsArr = new int[] { -3, -1, -5, -2 }; int[] expected = new int[] { -5, -3, -2, -1 }; Method_id_9.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestUnsortedArrayWithMixedNumbersIsSorted() { int[] bsArr = new int[] { 0, -2, 5, 1, -1, 3 }; int[] expected = new int[] { -2, -1, 0, 1, 3, 5 }; Method_id_9.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestTwoElementsRequiringSwapIsSorted() { int[] bsArr = new int[] { 2, 1 }; int[] expected = new int[] { 1, 2 }; Method_id_9.Bubble_Sort(bsArr); Assert.Equal(expected, bsArr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] bsArr = null; Assert.Throws<NullReferenceException>(() => Method_id_9.Bubble_Sort(bsArr)); }

    }
}
