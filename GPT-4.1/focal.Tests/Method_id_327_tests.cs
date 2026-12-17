using Xunit;

namespace focal.Tests
{
    public class Method_id_327Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Calculate_NegativeDiscountRate_ThrowsArgumentException() { var cashFlows = new List<double> { 100, 200, 300 }; Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(-0.01, cashFlows)); }
[Fact] public void Calculate_EmptyCashFlows_ThrowsArgumentException() { var cashFlows = new List<double>(); Assert.Throws<ArgumentException>(() => Method_id_327.Calculate(0.05, cashFlows)); }
[Fact] public void Calculate_ValidInput_ReturnsRoundedPresentValue() { var cashFlows = new List<double> { 100, 200, 300 }; double result = Method_id_327.Calculate(0.1, cashFlows); Assert.Equal(534.73, result); }
[Fact] public void Calculate_ZeroDiscountRate_ReturnsSumOfCashFlows() { var cashFlows = new List<double> { 50, 100, 150 }; double result = Method_id_327.Calculate(0, cashFlows); Assert.Equal(300, result); }
[Fact] public void Calculate_SingleCashFlow_ReturnsRoundedValue() { var cashFlows = new List<double> { 123.456 }; double result = Method_id_327.Calculate(0.04, cashFlows); Assert.Equal(123.46, result); }

    }
}
