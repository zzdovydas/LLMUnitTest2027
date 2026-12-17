using Xunit;

namespace focal.Tests
{
    public class Method_id_327Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeDiscountRateThrowsArgumentException() { Arrange: double discountRate = -0.05; List<double> cashFlows = new List<double> {100.0}; Act & Assert: Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(discountRate, cashFlows)); }
[Fact] public void TestEmptyCashFlowsThrowsArgumentException() { Arrange: double discountRate = 0.05; List<double> cashFlows = new List<double>(); Act & Assert: Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(discountRate, cashFlows)); }
[Fact] public void TestPositiveDiscountRateMultipleCashFlows() { Arrange: double discountRate = 0.10; List<double> cashFlows = new List<double> {100.0, 200.0, 300.0}; double expectedPresentValue = 529.75; Act: double actualPresentValue = Method_id_327.Calculate(discountRate, cashFlows); Assert: Assert.Equal(expectedPresentValue, actualPresentValue, 2); }
[Fact] public void TestZeroDiscountRate() { Arrange: double discountRate = 0.0; List<double> cashFlows = new List<double> {100.0, 200.0, 300.0}; double expectedPresentValue = 600.00; Act: double actualPresentValue = Method_id_327.Calculate(discountRate, cashFlows); Assert: Assert.Equal(expectedPresentValue, actualPresentValue, 2); }
[Fact] public void TestSingleCashFlow() { Arrange: double discountRate = 0.05; List<double> cashFlows = new List<double> {500.0}; double expectedPresentValue = 500.00; Act: double actualPresentValue = Method_id_327.Calculate(discountRate, cashFlows); Assert: Assert.Equal(expectedPresentValue, actualPresentValue, 2); }
[Fact] public void TestCashFlowsWithZeroValues() { Arrange: double discountRate = 0.10; List<double> cashFlows = new List<double> {100.0, 0.0, 300.0}; double expectedPresentValue = 347.93; Act: double actualPresentValue = Method_id_327.Calculate(discountRate, cashFlows); Assert: Assert.Equal(expectedPresentValue, actualPresentValue, 2); }
[Fact] public void TestRoundingHalfUpToEven() { Arrange: double discountRate = 0.0; List<double> cashFlows = new List<double> {123.455}; double expectedPresentValue = 123.46; Act: double actualPresentValue = Method_id_327.Calculate(discountRate, cashFlows); Assert: Assert.Equal(expectedPresentValue, actualPresentValue, 2); }
[Fact] public void TestRoundingHalfDownToEven() { Arrange: double discountRate = 0.0; List<double> cashFlows = new List<double> {123.465}; double expectedPresentValue = 123.46; Act: double actualPresentValue = Method_id_327.Calculate(discountRate, cashFlows); Assert: Assert.Equal(expectedPresentValue, actualPresentValue, 2); }

    }
}
