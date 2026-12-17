using Xunit;

namespace focal.Tests
{
    public class Method_id_498Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsArgumentNullException() { var calculator = new Method_id_498(); Assert.Throws<System.ArgumentNullException>(() => calculator.CountPairsMath(null)); }
[Fact] void TestEmptyArrayReturnsZero() { var calculator = new Method_id_498(); var array = System.Array.Empty<int>(); var result = calculator.CountPairsMath(array); Assert.Equal(0L, result); }
[Fact] void TestAllUniqueValuesReturnZero() { var calculator = new Method_id_498(); var array = new[] { 1, 2, 3, 4 }; var result = calculator.CountPairsMath(array); Assert.Equal(0L, result); }
[Fact] void TestDuplicatePairReturnsTwo() { var calculator = new Method_id_498(); var array = new[] { 7, 7 }; var result = calculator.CountPairsMath(array); Assert.Equal(2L, result); }
[Fact] void TestMultipleGroupsAccumulateOrderedPairCounts() { var calculator = new Method_id_498(); var array = new[] { 1, 1, 1, 2, 2, 3, 4, 4, 4, 4 }; var result = calculator.CountPairsMath(array); Assert.Equal(20L, result); }
[Fact] void TestBoundaryIntegerValuesAreGroupedCorrectly() { var calculator = new Method_id_498(); var array = new[] { int.MinValue, int.MinValue, int.MaxValue, int.MaxValue, 0, 0, 0 }; var result = calculator.CountPairsMath(array); Assert.Equal(10L, result); }

    }
}
