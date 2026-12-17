using Xunit;

namespace focal.Tests
{
    public class Method_id_15Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyArrayRemainsEmpty()
{
    int[] array = Array.Empty<int>();
    Method_id_15.bubbleSort(array);
    Assert.Empty(array);
}
[Fact]
void TestSingleElementArrayRemainsUnchanged()
{
    int[] array = { 42 };
    int[] expected = { 42 };
    Method_id_15.bubbleSort(array);
    Assert.Equal(expected, array);
}
[Fact]
void TestAlreadySortedArrayRemainsUnchanged()
{
    int[] array = { 1, 2, 3, 4, 5 };
    int[] expected = { 1, 2, 3, 4, 5 };
    Method_id_15.bubbleSort(array);
    Assert.Equal(expected, array);
}
[Fact]
void TestReverseSortedArrayIsSortedAscending()
{
    int[] array = { 5, 4, 3, 2, 1 };
    int[] expected = { 1, 2, 3, 4, 5 };
    Method_id_15.bubbleSort(array);
    Assert.Equal(expected, array);
}
[Fact]
void TestMixedNegativeDuplicateAndPositiveValuesAreSorted()
{
    int[] array = { 3, -1, 3, 0, -5, 2, 0 };
    int[] expected = { -5, -1, 0, 0, 2, 3, 3 };
    Method_id_15.bubbleSort(array);
    Assert.Equal(expected, array);
}
[Fact]
void TestNullArrayThrowsNullReferenceException()
{
    int[] array = null;
    Assert.Throws<NullReferenceException>(() => Method_id_15.bubbleSort(array));
}

    }
}
