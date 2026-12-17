using Xunit;

namespace focal.Tests
{
    public class Method_id_9Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsUnchanged() { var input = new int[0]; var expected = new int[0]; Method_id_9.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var input = new[] { 42 }; var expected = new[] { 42 }; Method_id_9.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { var input = new[] { -3, 0, 4, 9, 12 }; var expected = new[] { -3, 0, 4, 9, 12 }; Method_id_9.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestReverseSortedArrayIsSortedAscending() { var input = new[] { 5, 4, 3, 2, 1 }; var expected = new[] { 1, 2, 3, 4, 5 }; Method_id_9.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestArrayWithDuplicatesNegativeValuesAndExtremesIsSortedAscending() { var input = new[] { 0, -1, int.MaxValue, -1, int.MinValue, 0, 3 }; var expected = new[] { int.MinValue, -1, -1, 0, 0, 3, int.MaxValue }; Method_id_9.Bubble_Sort(input); Assert.Equal(expected, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_9.Bubble_Sort(null)); }

    }
}
