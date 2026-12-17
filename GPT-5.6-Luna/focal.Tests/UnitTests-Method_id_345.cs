using Xunit;

namespace focal.Tests
{
    public class Method_id_345Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEqualEmptyListsReturnDecimalMaxValue() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal>(); var second = new System.Collections.Generic.List<decimal>(); var result = method.GetMinimalPairwiseDifference(first, second); Assert.Equal(decimal.MaxValue, result); }
[Fact] void TestUnequalListsWithFirstListShorterReturnDecimalMaxValue() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal> { 1m }; var second = new System.Collections.Generic.List<decimal> { 1m, 2m }; var result = method.GetMinimalPairwiseDifference(first, second); Assert.Equal(decimal.MaxValue, result); }
[Fact] void TestUnequalListsWithFirstListLongerReturnDecimalMaxValue() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal> { 1m, 2m }; var second = new System.Collections.Generic.List<decimal> { 1m }; var result = method.GetMinimalPairwiseDifference(first, second); Assert.Equal(decimal.MaxValue, result); }
[Fact] void TestEqualListsReturnSmallestPairwiseDifference() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal> { 10m, 20m, 5m }; var second = new System.Collections.Generic.List<decimal> { 3m, 5m, 10m }; var result = method.GetMinimalPairwiseDifference(first, second); Assert.Equal(-5m, result); }
[Fact] void TestEqualListsWithMaximumDifferenceReturnDecimalMaxValue() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal> { decimal.MaxValue }; var second = new System.Collections.Generic.List<decimal> { 0m }; var result = method.GetMinimalPairwiseDifference(first, second); Assert.Equal(decimal.MaxValue, result); }
[Fact] void TestEqualListsWithMinimumDifferenceReturnDecimalMinValue() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal> { decimal.MinValue }; var second = new System.Collections.Generic.List<decimal> { 0m }; var result = method.GetMinimalPairwiseDifference(first, second); Assert.Equal(decimal.MinValue, result); }
[Fact] void TestNullFirstListThrowsNullReferenceException() { var method = new Method_id_345(); var second = new System.Collections.Generic.List<decimal>(); Assert.Throws<System.NullReferenceException>(() => method.GetMinimalPairwiseDifference(null, second)); }
[Fact] void TestNullSecondListThrowsNullReferenceException() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal>(); Assert.Throws<System.NullReferenceException>(() => method.GetMinimalPairwiseDifference(first, null)); }
[Fact] void TestDecimalSubtractionOverflowThrowsOverflowException() { var method = new Method_id_345(); var first = new System.Collections.Generic.List<decimal> { decimal.MaxValue }; var second = new System.Collections.Generic.List<decimal> { decimal.MinValue }; Assert.Throws<System.OverflowException>(() => method.GetMinimalPairwiseDifference(first, second)); }

    }
}
