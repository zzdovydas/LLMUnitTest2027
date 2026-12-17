using Xunit;

namespace focal.Tests
{
    public class Method_id_41Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyArrayRemainsEmpty()
{
    int[] input = new int[0];
    Method_id_41.BubbleSort(input);
    Assert.Empty(input);
}
[Fact]
void TestSingleElementArrayRemainsUnchanged()
{
    int[] input = new int[] { 42 };
    Method_id_41.BubbleSort(input);
    Assert.Equal(new int[] { 42 }, input);
}
[Fact]
void TestAlreadySortedArrayRemainsSorted()
{
    int[] input = new int[] { -3, 0, 1, 1, 8 };
    Method_id_41.BubbleSort(input);
    Assert.Equal(new int[] { -3, 0, 1, 1, 8 }, input);
}
[Fact]
void TestReverseSortedArrayIsSorted()
{
    int[] input = new int[] { 5, 4, 3, 2, 1 };
    Method_id_41.BubbleSort(input);
    Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input);
}
[Fact]
void TestArrayWithDuplicatesAndNegativeValuesIsSorted()
{
    int[] input = new int[] { 3, -1, 3, 0, -1, 2 };
    Method_id_41.BubbleSort(input);
    Assert.Equal(new int[] { -1, -1, 0, 2, 3, 3 }, input);
}
[Fact]
void TestNullArrayThrowsNullReferenceException()
{
    int[] input = null;
    Assert.Throws<System.NullReferenceException>(() => Method_id_41.BubbleSort(input));
}

    }
}
