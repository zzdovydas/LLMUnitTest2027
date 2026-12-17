using Xunit;

namespace focal.Tests
{
    public class Method_id_327Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNegativeDiscountRateThrowsArgumentException() { var cashFlows = new List<double> { 100.0, 200.0, 300.0 }; Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(-0.1, cashFlows)); }
[Fact] internal void TestEmptyCashFlowsListThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(0.1, new List<double>())); }
[Fact] internal void TestZeroDiscountRateReturnsSumOfCashFlows() { var cashFlows = new List<double> { 100.0, 200.0, 300.0 }; var result = Method_id_327.Calculate(0.0, cashFlows); Assert.Equal(600.0, result); }
[Fact] internal void TestPositiveDiscountRateCalculatesCorrectPresentValue() { var cashFlows = new List<double> { 100.0, 100.0, 100.0 }; var result = Method_id_327.Calculate(0.1, cashFlows); var expected = 100.0 / Math.Pow(1.1, 0) + 100.0 / Math.Pow(1.1, 1) + 100.0 / Math.Pow(1.1, 2); Assert.Equal(Math.Round(expected, 2), result); }
[Fact] internal void TestSingleCashFlowReturnsRoundedValue() { var cashFlows = new List<double> { 150.0 }; var result = Method_id_327.Calculate(0.05, cashFlows); Assert.Equal(150.0, result); }
[Fact] internal void TestNegativeCashFlowsCalculatesCorrectly() { var cashFlows = new List<double> { -100.0, 200.0, -50.0 }; var result = Method_id_327.Calculate(0.1, cashFlows); var expected = -100.0 / Math.Pow(1.1, 0) + 200.0 / Math.Pow(1.1, 1) - 50.0 / Math.Pow(1.1, 2); Assert.Equal(Math.Round(expected, 2), result); }
[Fact] internal void TestRoundingToTwoDecimalPlaces() { var cashFlows = new List<double> { 100.123, 200.456 }; var result = Method_id_327.Calculate(0.05, cashFlows); var expected = 100.123 / Math.Pow(1.05, 0) + 200.456 / Math.Pow(1.05, 1); Assert.Equal(Math.Round(expected, 2), result); }
[Fact] internal void TestLargeCashFlowsList() { var cashFlows = new List<double>(); for (int i = 0; i < 100; i++) { cashFlows.Add(100.0); } var result = Method_id_327.Calculate(0.05, cashFlows); Assert.True(result > 0); }
[Fact] internal void TestHighDiscountRate() { var cashFlows = new List<double> { 1000.0, 1000.0, 1000.0 }; var result = Method_id_327.Calculate(0.9, cashFlows); var expected = 1000.0 / Math.Pow(1.9, 0) + 1000.0 / Math.Pow(1.9, 1) + 1000.0 / Math.Pow(1.9, 2); Assert.Equal(Math.Round(expected, 2), result); }
[Fact] internal void TestMixedPositiveAndNegativeCashFlows() { var cashFlows = new List<double> { 500.0, -200.0, 300.0, -100.0 }; var result = Method_id_327.Calculate(0.08, cashFlows); var expected = 500.0 / Math.Pow(1.08, 0) + -200.0 / Math.Pow(1.08, 1) + 300.0 / Math.Pow(1.08, 2) + -100.0 / Math.Pow(1.08, 3); Assert.Equal(Math.Round(expected, 2), result); }

    }
}
