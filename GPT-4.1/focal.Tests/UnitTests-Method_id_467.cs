using Xunit;

namespace focal.Tests
{
    public class Method_id_467Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNotThrow() { int[] array = new int[0]; Method_id_467.Sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayIsSortedAscending() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] array = new int[] { 3, 1, 2, 3, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 2, 3, 3 }, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] array = new int[] { 0, -1, 5, -3, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { -3, -1, 0, 2, 5 }, array); }
[Fact] public void TestAllElementsEqualUnchanged() { int[] array = new int[] { 2, 2, 2, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 2, 2, 2, 2 }, array); }
[Fact] public void TestTwoElementsUnsortedAreSwapped() { int[] array = new int[] { 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestTwoElementsSortedRemainUnchanged() { int[] array = new int[] { 1, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }

    }
}
