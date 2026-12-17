using Xunit;

namespace focal.Tests
{
    public class Method_id_403Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestRatePerPeriodIsZeroThrowsDivideByZeroException() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0m; decimal numberOfPeriods = 360m; Assert.Throws<DivideByZeroException>(() => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods)); }
[Fact] public void TestNumberOfPeriodsIsZeroThrowsDivideByZeroException() { decimal presentValue = 100000m; decimal balloonAmount = 20000m; decimal ratePerPeriod = 0.01m; decimal numberOfPeriods = 0m; Assert.Throws<DivideByZeroException>(() => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods)); }
[Fact] public void TestBalloonAmountIsZero() { decimal presentValue = 100000m; decimal balloonAmount = 0m; decimal ratePerPeriod = 0.005m; decimal numberOfPeriods = 360m; decimal expectedPayment = 599.5505m; decimal actualPayment = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods); Assert.Equal(expectedPayment, actualPayment, 4); }

    }
}
