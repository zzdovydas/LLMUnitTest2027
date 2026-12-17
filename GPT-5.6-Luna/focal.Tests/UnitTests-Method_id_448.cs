using Xunit;

namespace focal.Tests
{
    public class Method_id_448Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullArrayThrowsNullReferenceException()
{
    Assert.Throws<System.NullReferenceException>(() => Method_id_448.performSelectionSort(null));
}
[Fact]
void TestEmptyArrayReturnsSameEmptyArray()
{
    var input = Array.Empty<int>();

    var result = Method_id_448.performSelectionSort(input);

    Assert.Same(input, result);
    Assert.Empty(result);
}
[Fact]
void TestSingleElementArrayRemainsUnchanged()
{
    var input = new[] { 42 };

    var result = Method_id_448.performSelectionSort(input);

    Assert.Same(input, result);
    Assert.Equal(new[] { 42 }, result);
}
[Fact]
void TestAlreadySortedArrayRemainsSorted()
{
    var input = new[] { 1, 2, 3, 4, 5 };

    var result = Method_id_448.performSelectionSort(input);

    Assert.Same(input, result);
    Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result);
}
[Fact]
void TestUnsortedArraySortsInAscendingOrder()
{
    var input = new[] { 64, 25, 12, 22, 11 };

    var result = Method_id_448.performSelectionSort(input);

    Assert.Same(input, result);
    Assert.Equal(new[] { 11, 12, 22, 25, 64 }, result);
}
[Fact]
void TestDuplicateNegativeAndZeroValuesSortCorrectly()
{
    var input = new[] { 3, -1, 3, 0, -1 };

    var result = Method_id_448.performSelectionSort(input);

    Assert.Same(input, result);
    Assert.Equal(new[] { -1, -1, 0, 3, 3 }, result);
}

    }
}
