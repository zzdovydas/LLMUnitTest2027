using Xunit;

namespace focal.Tests
{
    public class Method_id_26Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void SortEmptyArrayLeavesItUnchanged()
{
    var inputArray = new int[0];
    Method_id_26.Sort(inputArray);
    Xunit.Assert.Empty(inputArray);
}
[Fact]
void SortSingleElementArrayLeavesItUnchanged()
{
    var inputArray = new[] { 42 };
    Method_id_26.Sort(inputArray);
    Xunit.Assert.Equal(new[] { 42 }, inputArray);
}
[Fact]
void SortAlreadySortedArrayLeavesItUnchanged()
{
    var inputArray = new[] { -3, 0, 0, 7, 12 };
    Method_id_26.Sort(inputArray);
    Xunit.Assert.Equal(new[] { -3, 0, 0, 7, 12 }, inputArray);
}
[Fact]
void SortUnsortedArrayOrdersElements()
{
    var inputArray = new[] { 2, 1 };
    Method_id_26.Sort(inputArray);
    Xunit.Assert.Equal(new[] { 1, 2 }, inputArray);
}
[Fact]
void SortReverseOrderedArrayOrdersElements()
{
    var inputArray = new[] { 5, 4, 3, 2, 1 };
    Method_id_26.Sort(inputArray);
    Xunit.Assert.Equal(new[] { 1, 2, 3, 4, 5 }, inputArray);
}
[Fact]
void SortArrayWithDuplicatesNegativeValuesAndBoundsOrdersElements()
{
    var inputArray = new[] { int.MaxValue, -1, int.MinValue, 0, int.MaxValue, -1 };
    Method_id_26.Sort(inputArray);
    Xunit.Assert.Equal(new[] { int.MinValue, -1, -1, 0, int.MaxValue, int.MaxValue }, inputArray);
}
[Fact]
void SortNullArrayThrowsNullReferenceException()
{
    int[] inputArray = null;
    System.Action action = () => Method_id_26.Sort(inputArray);
    var exception = Xunit.Assert.Throws<System.NullReferenceException>(action);
    Xunit.Assert.NotNull(exception);
}

    }
}
