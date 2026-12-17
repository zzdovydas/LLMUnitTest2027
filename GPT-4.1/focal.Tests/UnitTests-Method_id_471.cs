using Xunit;

namespace focal.Tests
{
    public class Method_id_471Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_471.sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 5 }; int[] expected = new int[] { 5 }; Method_id_471.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_471.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; Method_id_471.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestArrayWithDuplicateElementsIsSorted() { int[] array = new int[] { 3, 1, 2, 1, 3 }; int[] expected = new int[] { 1, 1, 2, 3, 3 }; Method_id_471.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] array = new int[] { -2, -1, 0, 1, 2 }; int[] expected = new int[] { -2, -1, 0, 1, 2 }; Method_id_471.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestArrayWithAllIdenticalElementsRemainsUnchanged() { int[] array = new int[] { 4, 4, 4, 4 }; int[] expected = new int[] { 4, 4, 4, 4 }; Method_id_471.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestArrayWithMaxAndMinIntValuesIsSorted() { int[] array = new int[] { int.MaxValue, int.MinValue, 0 }; int[] expected = new int[] { int.MinValue, 0, int.MaxValue }; Method_id_471.sort(array); Assert.Equal(expected, array); }

    }
}
