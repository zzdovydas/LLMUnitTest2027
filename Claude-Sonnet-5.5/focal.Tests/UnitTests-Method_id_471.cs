using Xunit;

namespace focal.Tests
{
    public class Method_id_471Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] array = new int[] { 5, 3, 8, 1, 2 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, array); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_471.sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] array = new int[] { 42 }; Method_id_471.sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestAlreadySortedArrayUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] array = new int[] { 9, 7, 5, 3, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] array = new int[] { 4, 2, 4, 1, 2, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 1, 2, 2, 4, 4 }, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] array = new int[] { 0, -5, 3, -1, -10, 7 }; Method_id_471.sort(array); Assert.Equal(new int[] { -10, -5, -1, 0, 3, 7 }, array); }
[Fact] public void TestTwoElementArrayIsSwapped() { int[] array = new int[] { 2, 1 }; Method_id_471.sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestAllEqualElementsUnchanged() { int[] array = new int[] { 7, 7, 7, 7 }; Method_id_471.sort(array); Assert.Equal(new int[] { 7, 7, 7, 7 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_471.sort(null)); }
[Fact] public void TestExtremeValuesAreSorted() { int[] array = new int[] { int.MaxValue, 0, int.MinValue }; Method_id_471.sort(array); Assert.Equal(new int[] { int.MinValue, 0, int.MaxValue }, array); }

    }
}
