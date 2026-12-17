using Xunit;

namespace focal.Tests
{
    public class Method_id_327Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNegativeDiscountRateThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(-0.01, new System.Collections.Generic.List<double> { 100.0 })); Assert.Equal("Discount rate cannot be negative", exception.Message); }
[Fact] void TestEmptyCashFlowsThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(0.0, new System.Collections.Generic.List<double>())); Assert.Equal("Cash flows list cannot be empty", exception.Message); }
[Fact] void TestNullCashFlowsThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_327.Calculate(0.0, null)); }
[Fact] void TestZeroDiscountRateSumsCashFlows() { var result = Method_id_327.Calculate(0.0, new System.Collections.Generic.List<double> { 10.0, -5.0, 2.5 }); Assert.Equal(7.5, result); }
[Fact] void TestPositiveDiscountRateDiscountsEachCashFlowByItsIndex() { var result = Method_id_327.Calculate(0.1, new System.Collections.Generic.List<double> { 100.0, 110.0, 121.0 }); Assert.Equal(300.0, result); }
[Fact] void TestPresentValueIsRoundedToTwoDecimalPlaces() { var result = Method_id_327.Calculate(0.0, new System.Collections.Generic.List<double> { 1.236 }); Assert.Equal(1.24, result); }
[Fact] void TestSingleCashFlowIsUnaffectedByPositiveDiscountRate() { var result = Method_id_327.Calculate(0.5, new System.Collections.Generic.List<double> { 75.125 }); Assert.Equal(75.13, result); }
[Fact] void TestNaNDiscountRateReturnsNaN() { var result = Method_id_327.Calculate(double.NaN, new System.Collections.Generic.List<double> { 10.0 }); Assert.True(double.IsNaN(result)); }

    }
}
