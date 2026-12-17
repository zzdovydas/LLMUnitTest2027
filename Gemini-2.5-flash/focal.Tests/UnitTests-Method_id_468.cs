using Xunit;

namespace focal.Tests
{
    public class Method_id_468Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_468.sort(array)); }
[Fact] public void TestSortEmptyArrayDoesNothing() { int[] array = new int[0]; Method_id_468.sort(array); Assert.Empty(array); }
[Fact] public void TestSortSingleElementArrayDoesNothing() { int[] array = { 5 }; Method_id_468.sort(array); Assert.Single(array, 5); }
[Fact] public void TestSortAlreadySortedArray() { int[] array = { 1, 2, 3, 4, 5 }; int[] expected = { 1, 2, 3, 4, 5 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortReverseSortedArray() { int[] array = { 5, 4, 3, 2, 1 }; int[] expected = { 1, 2, 3, 4, 5 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortUnsortedArray() { int[] array = { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = { 1, 1, 2, 3, 4, 5, 6, 9 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithDuplicates() { int[] array = { 5, 2, 8, 2, 5, 1 }; int[] expected = { 1, 2, 2, 5, 5, 8 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithNegativeNumbers() { int[] array = { -5, -2, -8, -1 }; int[] expected = { -8, -5, -2, -1 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithMixedNumbersAndZero() { int[] array = { 0, 5, -3, 2, -1, 4 }; int[] expected = { -3, -1, 0, 2, 4, 5 }; Method_id_468.sort(array); Assert.Equal(expected, array); }
[Fact] public void TestSortTwoElementsUnsorted() { int[] array = { 7, 3 }; int[] expected = { 3, 7 }; Method_id_468.sort(array); Assert.Equal(expected, array); }

    }
}
