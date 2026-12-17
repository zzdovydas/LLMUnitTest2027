using Xunit;

namespace focal.Tests
{
    public class Method_id_42Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_42.SelectionSort(input)); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] input = new int[0]; Method_id_42.SelectionSort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] input = new int[] { 7 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 7 }, input); }
[Fact] public void TestTwoElementArrayUnchangedBecauseLastElementIsNotCompared() { int[] input = new int[] { 2, 1 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 2, 1 }, input); }
[Fact] public void TestThreeElementArrayOnlySwapsFirstTwo() { int[] input = new int[] { 3, 2, 1 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 2, 3, 1 }, input); }
[Fact] public void TestAlreadySortedArrayUnchanged() { int[] input = new int[] { 1, 2, 3, 4 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4 }, input); }
[Fact] public void TestReverseSortedFourElementArray() { int[] input = new int[] { 4, 3, 2, 1 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 2, 3, 4, 1 }, input); }
[Fact] public void TestUnsortedFiveElementArray() { int[] input = new int[] { 5, 1, 4, 2, 3 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 1, 2, 4, 5, 3 }, input); }
[Fact] public void TestDuplicateValuesNoSwapWhenEqual() { int[] input = new int[] { 2, 2, 1 }; Method_id_42.SelectionSort(input); Assert.Equal(new int[] { 2, 2, 1 }, input); }

    }
}
