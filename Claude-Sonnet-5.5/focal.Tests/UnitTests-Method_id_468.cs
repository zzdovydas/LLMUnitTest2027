using Xunit;

namespace focal.Tests
{
    public class Method_id_468Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_468.sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] array = new int[] { 5 }; Method_id_468.sort(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestUnsortedArrayIsSorted() { int[] array = new int[] { 5, 2, 9, 1, 5, 6 }; Method_id_468.sort(array); Assert.Equal(new int[] { 1, 2, 5, 5, 6, 9 }, array); }
[Fact] public void TestAlreadySortedArrayUnchanged() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_468.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_468.sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] array = new int[] { 3, 3, 3, 1, 1 }; Method_id_468.sort(array); Assert.Equal(new int[] { 1, 1, 3, 3, 3 }, array); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] array = new int[] { 0, -3, 7, -10, 2 }; Method_id_468.sort(array); Assert.Equal(new int[] { -10, -3, 0, 2, 7 }, array); }
[Fact] public void TestTwoElementsSwapped() { int[] array = new int[] { 2, 1 }; Method_id_468.sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_468.sort(null)); }

    }
}
