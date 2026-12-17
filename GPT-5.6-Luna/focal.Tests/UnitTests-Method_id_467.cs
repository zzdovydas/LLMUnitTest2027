using Xunit;

namespace focal.Tests
{
    public class Method_id_467Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_467.Sort(array)); }
[Fact] void TestEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_467.Sort(array); Assert.Empty(array); }
[Fact] void TestSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 42 }, array); }
[Fact] void TestAlreadySortedArrayStopsAfterFirstPass() { int[] array = new int[] { 1, 2, 3, 4 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4 }, array); }
[Fact] void TestUnsortedArrayUsesSwapsAndStopsWhenSorted() { int[] array = new int[] { 3, 1, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3 }, array); }
[Fact] void TestDescendingArrayPerformsAllPasses() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] void TestArrayWithDuplicatesRemainsCorrectlySorted() { int[] array = new int[] { 4, 2, 4, 2, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 2, 2, 2, 4, 4 }, array); }
[Fact] void TestNegativeAndExtremeValuesAreSorted() { int[] array = new int[] { 0, int.MaxValue, int.MinValue, -1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { int.MinValue, -1, 0, int.MaxValue }, array); }

    }
}
