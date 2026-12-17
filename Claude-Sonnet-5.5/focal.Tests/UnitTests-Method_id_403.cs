using Xunit;

namespace focal.Tests
{
    public class Method_id_403Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNoBalloonReturnsStandardLoanPayment() { decimal presentValue = 1000m; decimal balloonAmount = 0m; decimal ratePerPeriod = 0.01m; decimal numberOfPeriods = 12m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.Equal(88.85m, result, 2); }
[Fact] public void TestBalloonEqualsPresentValueReturnsInterestOnlyPayment() { decimal presentValue = 1000m; decimal balloonAmount = 1000m; decimal ratePerPeriod = 0.01m; decimal numberOfPeriods = 12m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.Equal(10m, result, 2); }
[Fact] public void TestZeroRateThrowsDivideByZeroException() { decimal presentValue = 1000m; decimal balloonAmount = 100m; decimal ratePerPeriod = 0m; decimal numberOfPeriods = 12m; Assert.Throws<DivideByZeroException>(() => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods)); }
[Fact] public void TestZeroPeriodsThrowsDivideByZeroException() { decimal presentValue = 1000m; decimal balloonAmount = 100m; decimal ratePerPeriod = 0.01m; decimal numberOfPeriods = 0m; Assert.Throws<DivideByZeroException>(() => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods)); }
[Fact] public void TestZeroPresentValueWithBalloonReturnsNegativePayment() { decimal presentValue = 0m; decimal balloonAmount = 1000m; decimal ratePerPeriod = 0.01m; decimal numberOfPeriods = 12m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result < 0m); }
[Theory] [InlineData(10000, 2000, 0.005, 60)] [InlineData(50000, 10000, 0.0075, 36)] [InlineData(250000, 50000, 0.004, 120)] [InlineData(1000, 500, 0.02, 5)] [InlineData(1000, 0, -0.01, 12)] public void TestVariousInputsMatchFormula(decimal presentValue, decimal balloonAmount, decimal ratePerPeriod, decimal numberOfPeriods) { decimal pv = presentValue - (balloonAmount / (decimal)Math.Pow((double)(1 + ratePerPeriod), (double)numberOfPeriods)); decimal factor = ratePerPeriod / (1 - (decimal)Math.Pow((double)(1 + ratePerPeriod), (double)-numberOfPeriods)); decimal expected = pv * factor; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.Equal(expected, result); }

    }
}
