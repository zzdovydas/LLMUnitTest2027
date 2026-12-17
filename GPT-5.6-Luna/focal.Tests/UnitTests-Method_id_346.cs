using Xunit;

namespace focal.Tests
{
    public class Method_id_346Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyCoinChangesReturnsMaximumValue()
{
    var exchanges = new System.Collections.Generic.Dictionary<int, int[]>
    {
        { 6, new int[0] }
    };

    var result = Method_id_346.GetMinimalNextCoin(6, exchanges);

    Xunit.Assert.Equal(int.MaxValue, result);
}
[Fact]
void TestZeroChangeReturnsZeroImmediately()
{
    var exchanges = new System.Collections.Generic.Dictionary<int, int[]>
    {
        { 6, new[] { 0, 3 } }
    };

    var result = Method_id_346.GetMinimalNextCoin(6, exchanges);

    Xunit.Assert.Equal(0, result);
}
[Fact]
void TestLaterZeroChangeReturnsZeroAfterProcessingPreviousChange()
{
    var exchanges = new System.Collections.Generic.Dictionary<int, int[]>
    {
        { 6, new[] { 2, 0, 3 } },
        { 2, new[] { 4 } }
    };

    var result = Method_id_346.GetMinimalNextCoin(6, exchanges);

    Xunit.Assert.Equal(0, result);
}
[Fact]
void TestSelectsChangeWithSmallestMinimumAndIgnoresLargerOrEqualMinimums()
{
    var exchanges = new System.Collections.Generic.Dictionary<int, int[]>
    {
        { 6, new[] { 2, 3, 4, 5 } },
        { 2, new[] { 5 } },
        { 3, new[] { 5 } },
        { 4, new[] { 7 } },
        { 5, new[] { 1 } }
    };

    var result = Method_id_346.GetMinimalNextCoin(6, exchanges);

    Xunit.Assert.Equal(5, result);
}
[Fact]
void TestReturnsMaximumValueWhenAllMinimumChangesAreMaximumValue()
{
    var exchanges = new System.Collections.Generic.Dictionary<int, int[]>
    {
        { 6, new[] { 2, 3 } },
        { 2, new[] { int.MaxValue } },
        { 3, new[] { int.MaxValue } }
    };

    var result = Method_id_346.GetMinimalNextCoin(6, exchanges);

    Xunit.Assert.Equal(int.MaxValue, result);
}
[Fact]
void TestEmptyCandidateChangesThrowsInvalidOperationException()
{
    var exchanges = new System.Collections.Generic.Dictionary<int, int[]>
    {
        { 6, new[] { 2 } },
        { 2, new int[0] }
    };

    Xunit.Assert.Throws<System.InvalidOperationException>(() => Method_id_346.GetMinimalNextCoin(6, exchanges));
}

    }
}
