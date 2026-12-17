using Xunit;

namespace focal.Tests
{
    public class Method_id_471Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullArrayThrowsNullReferenceException() { int[] array = null; var exception = Assert.Throws<NullReferenceException>(() => Method_id_471.sort(array)); Assert.NotNull(exception); }
[Fact] void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_471.sort(array); Assert.Empty(array); }
[Fact] void TestSingleElementArrayRemainsUnchanged() { int[] array = new[] { 42 }; Method_id_471.sort(array); Assert.Equal(new[] { 42 }, array); }
[Fact] void TestSortedArrayRemainsSorted() { int[] array = new[] { -5, 0, 2, 7, 9 }; Method_id_471.sort(array); Assert.Equal(new[] { -5, 0, 2, 7, 9 }, array); }
[Fact] void TestReverseSortedArrayIsSorted() { int[] array = new[] { 5, 4, 3, 2, 1 }; Method_id_471.sort(array); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, array); }
[Fact] void TestArrayWithDuplicatesAndNegativeValuesIsSorted() { int[] array = new[] { 3, 1, 2, 1, 3, 0, 2, -4, -4 }; Method_id_471.sort(array); Assert.Equal(new[] { -4, -4, 0, 1, 1, 2, 2, 3, 3 }, array); }
[Fact] void TestArrayWithExtremeIntegerValuesIsSorted() { int[] array = new[] { int.MaxValue, int.MinValue, 0, -1, int.MaxValue, int.MinValue }; Method_id_471.sort(array); Assert.Equal(new[] { int.MinValue, int.MinValue, -1, 0, int.MaxValue, int.MaxValue }, array); }

    }
}
