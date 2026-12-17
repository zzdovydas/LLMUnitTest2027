using Xunit;

namespace focal.Tests
{
    public class Method_id_470Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void PartitionAscendingArrayScansBothSides()
{
    int[] array = { 1, 2, 3, 4, 5, 6, 7 };

    int result = Method_id_470.partition(array, 0, 6);

    Assert.Equal(4, result);
    Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, array);
}
[Fact]
void PartitionDescendingArraySwapsOutOfOrderValues()
{
    int[] array = { 7, 6, 5, 4, 3, 2, 1 };

    int result = Method_id_470.partition(array, 0, 6);

    Assert.Equal(4, result);
    Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, array);
}
[Fact]
void PartitionSkipsSwapWhenScansCross()
{
    int[] array = { 1, 2, 3, 0, 1 };

    int result = Method_id_470.partition(array, 0, 4);

    Assert.Equal(4, result);
    Assert.Equal(new[] { 1, 2, 1, 0, 3 }, array);
}
[Fact]
void PartitionSubrangePreservesValuesOutsideRange()
{
    int[] array = { 9, 5, 4, 3, 2, 8 };

    int result = Method_id_470.partition(array, 1, 4);

    Assert.Equal(3, result);
    Assert.Equal(new[] { 9, 2, 3, 4, 5, 8 }, array);
}
[Fact]
void PartitionHandlesDuplicateValues()
{
    int[] array = { 4, 4, 4, 4, 4 };

    int result = Method_id_470.partition(array, 0, 4);

    Assert.Equal(3, result);
    Assert.Equal(new[] { 4, 4, 4, 4, 4 }, array);
}
[Fact]
void PartitionHandlesSingleElementRange()
{
    int[] array = { 42 };

    int result = Method_id_470.partition(array, 0, 0);

    Assert.Equal(1, result);
    Assert.Equal(new[] { 42 }, array);
}
[Fact]
void PartitionHandlesEmptyRange()
{
    int[] array = { 5, 6, 7 };

    int result = Method_id_470.partition(array, 2, 1);

    Assert.Equal(2, result);
    Assert.Equal(new[] { 5, 6, 7 }, array);
}

    }
}
