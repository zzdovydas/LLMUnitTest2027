using Xunit;

namespace focal.Tests
{
    public class Method_id_42Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyArrayRemainsEmpty()
{
    var values = new int[0];

    Method_id_42.SelectionSort(values);

    Assert.Empty(values);
}
[Fact]
void TestSingleElementArrayRemainsUnchanged()
{
    var values = new[] { 7 };

    Method_id_42.SelectionSort(values);

    Assert.Equal(new[] { 7 }, values);
}
[Fact]
void TestTwoElementSortedArrayRemainsUnchanged()
{
    var values = new[] { 1, 2 };

    Method_id_42.SelectionSort(values);

    Assert.Equal(new[] { 1, 2 }, values);
}
[Fact]
void TestSortedArrayDoesNotSwapValues()
{
    var values = new[] { 1, 2, 3 };

    Method_id_42.SelectionSort(values);

    Assert.Equal(new[] { 1, 2, 3 }, values);
}
[Fact]
void TestUnsortedArrayPerformsSwapsAndSorts()
{
    var values = new[] { 3, 1, 2, 4 };

    Method_id_42.SelectionSort(values);

    Assert.Equal(new[] { 1, 2, 3, 4 }, values);
}
[Fact]
void TestDuplicateAndNegativeValuesAreHandled()
{
    var values = new[] { 4, -1, -1, 5 };

    Method_id_42.SelectionSort(values);

    Assert.Equal(new[] { -1, -1, 4, 5 }, values);
}
[Fact]
void TestNullArrayThrowsNullReferenceException()
{
    Assert.Throws<System.NullReferenceException>(() => Method_id_42.SelectionSort(null));
}

    }
}
