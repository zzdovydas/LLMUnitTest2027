using Xunit;

namespace focal.Tests
{
    public class Method_id_403Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPositiveValuesReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestZeroRatePerPeriodReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.Equal((presentValue - balloonAmount) / numberOfPeriods, result, 2); }
[Fact] internal void TestZeroBalloonAmountReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 0m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestOnePeriodsReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 1m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestHighRatePerPeriodReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.1m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestBalloonAmountEqualsPresentValueReturnsZero() { decimal presentValue = 100000m; decimal balloonAmount = 100000m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.Equal(0m, result, 2); }
[Fact] internal void TestSmallNumberOfPeriodsReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 12m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestLargeNumberOfPeriodsReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 360m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestVerySmallRatePerPeriodReturnsValidPayment() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.0001m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result > 0); }
[Fact] internal void TestBalloonAmountGreaterThanPresentValueReturnsNegativePayment() { decimal presentValue = 100000m; decimal balloonAmount = 150000m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 60m; decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.True(result < 0); }

    }
}
