using Xunit;

namespace focal.Tests
{
    public class Method_id_428Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullArrayThrowsNullReferenceException()
{
    int[] input = null;
    Assert.Throws<System.NullReferenceException>(() => Method_id_428.Sort(input));
}
[Fact]
void TestEmptyArrayRemainsUnchanged()
{
    var input = new int[0];
    Method_id_428.Sort(input);
    Assert.Empty(input);
}
[Fact]
void TestSingleElementArrayRemainsUnchanged()
{
    var input = new[] { 42 };
    var expected = new[] { 42 };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}
[Fact]
void TestAlreadySortedArrayRemainsSorted()
{
    var input = new[] { -5, 0, 3, 9 };
    var expected = new[] { -5, 0, 3, 9 };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}
[Fact]
void TestReverseSortedArrayIsSortedAscending()
{
    var input = new[] { 5, 4, 3, 2, 1 };
    var expected = new[] { 1, 2, 3, 4, 5 };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}
[Fact]
void TestTwoElementArrayIsSortedAscending()
{
    var input = new[] { 2, 1 };
    var expected = new[] { 1, 2 };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}
[Fact]
void TestDuplicateAndNegativeValuesAreSorted()
{
    var input = new[] { 3, -1, 3, 0, -1 };
    var expected = new[] { -1, -1, 0, 3, 3 };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}
[Fact]
void TestAllEqualValuesRemainUnchanged()
{
    var input = new[] { 7, 7, 7, 7 };
    var expected = new[] { 7, 7, 7, 7 };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}
[Fact]
void TestIntegerBoundaryValuesAreSorted()
{
    var input = new[] { int.MaxValue, 0, int.MinValue };
    var expected = new[] { int.MinValue, 0, int.MaxValue };
    Method_id_428.Sort(input);
    Assert.Equal(expected, input);
}

    }
}
