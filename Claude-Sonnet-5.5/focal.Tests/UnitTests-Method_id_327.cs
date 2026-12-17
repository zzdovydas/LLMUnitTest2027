using Xunit;

namespace focal.Tests
{
    public class Method_id_327Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeDiscountRateThrowsArgumentException() { var cashFlows = new List<double> { 100.0 }; var ex = Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(-0.1, cashFlows)); Assert.Equal("Discount rate cannot be negative", ex.Message); }
[Fact] public void TestEmptyCashFlowsThrowsArgumentException() { var cashFlows = new List<double>(); var ex = Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(0.1, cashFlows)); Assert.Equal("Cash flows list cannot be empty", ex.Message); }
[Fact] public void TestZeroDiscountRateReturnsSumOfCashFlows() { var cashFlows = new List<double> { 100.0, 200.0, 300.0 }; double result = Method_id_327.Calculate(0, cashFlows); Assert.Equal(600.0, result); }
[Fact] public void TestPositiveDiscountRateReturnsRoundedPresentValue() { var cashFlows = new List<double> { 100.0, 100.0, 100.0 }; double result = Method_id_327.Calculate(0.1, cashFlows); Assert.Equal(273.55, result); }
[Fact] public void TestSingleCashFlowReturnsSameValue() { var cashFlows = new List<double> { 150.55 }; double result = Method_id_327.Calculate(0.05, cashFlows); Assert.Equal(150.55, result); }
[Fact] public void TestNegativeCashFlowsReturnsNegativePresentValue() { var cashFlows = new List<double> { -100.0, 50.0 }; double result = Method_id_327.Calculate(0.1, cashFlows); Assert.Equal(-54.55, result); }

    }
}
