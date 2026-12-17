using Xunit;

namespace focal.Tests
{
    public class Method_id_467Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_467.Sort(null)); }
[Fact] public void TestEmptyArrayDoesNothing() { int[] array = new int[0]; Method_id_467.Sort(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayDoesNothing() { int[] array = new int[] { 5 }; Method_id_467.Sort(array); Assert.Single(array); Assert.Equal(5, array[0]); }
[Fact] public void TestTwoElementsAlreadySorted() { int[] array = new int[] { 1, 2 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestTwoElementsUnsorted() { int[] array = new int[] { 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2 }, array); }
[Fact] public void TestMultipleElementsReverseSorted() { int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestArrayWithDuplicates() { int[] array = new int[] { 3, 1, 2, 3, 1 }; Method_id_467.Sort(array); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }

    }
}
