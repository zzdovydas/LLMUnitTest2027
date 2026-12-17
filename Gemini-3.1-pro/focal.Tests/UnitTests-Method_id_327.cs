using Xunit;

namespace focal.Tests
{
    public class Method_id_327Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateNegativeDiscountRateThrowsArgumentException() { double discountRate = -0.1; System.Collections.Generic.List<double> cashFlows = new System.Collections.Generic.List<double> { 100 }; Assert.Throws<System.ArgumentException>(() => Method_id_327.Calculate(discountRate, cashFlows)); }
[Fact] public void CalculateEmptyCashFlowsThrowsArgumentException() { double discountRate = 0.1; System.Collections.Generic.List<double> cashFlows = new System.Collections.Generic.List<double>(); Assert.Throws<System.ArgumentException>(() => Method_id_327.Calculate(discountRate, cashFlows)); }
[Fact] public void CalculateValidInputsReturnsCorrectPresentValue() { double discountRate = 0.1; System.Collections.Generic.List<double> cashFlows = new System.Collections.Generic.List<double> { 100, 110 }; double result = Method_id_327.Calculate(discountRate, cashFlows); Assert.Equal(200.00, result); }
[Fact] public void CalculateZeroDiscountRateReturnsSumOfCashFlows() { double discountRate = 0.0; System.Collections.Generic.List<double> cashFlows = new System.Collections.Generic.List<double> { 100, 150.55 }; double result = Method_id_327.Calculate(discountRate, cashFlows); Assert.Equal(250.55, result); }

    }
}
