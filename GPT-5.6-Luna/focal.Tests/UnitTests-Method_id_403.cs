using Xunit;

namespace focal.Tests
{
    public class Method_id_403Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestStandardBalloonLoanPaymentReturnsExpectedValue()
{
    decimal presentValue = 1000m;
    decimal balloonAmount = 100m;
    decimal ratePerPeriod = 1m;
    decimal numberOfPeriods = 1m;

    decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    Assert.Equal(1900m, result);
}
[Fact]
void TestZeroBalloonAmountReturnsPaymentBasedOnPresentValue()
{
    decimal presentValue = 500m;
    decimal balloonAmount = 0m;
    decimal ratePerPeriod = 1m;
    decimal numberOfPeriods = 1m;

    decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    Assert.Equal(1000m, result);
}
[Fact]
void TestNegativeRateReturnsExpectedPayment()
{
    decimal presentValue = 1000m;
    decimal balloonAmount = 100m;
    decimal ratePerPeriod = -0.5m;
    decimal numberOfPeriods = 1m;

    decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    Assert.Equal(400m, result);
}
[Fact]
void TestFractionalNumberOfPeriodsReturnsExpectedPayment()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 20m;
    decimal ratePerPeriod = 3m;
    decimal numberOfPeriods = 0.5m;

    decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    Assert.Equal(540m, result);
}
[Fact]
void TestNegativeNumberOfPeriodsReturnsExpectedPayment()
{
    decimal presentValue = 1000m;
    decimal balloonAmount = 100m;
    decimal ratePerPeriod = 1m;
    decimal numberOfPeriods = -1m;

    decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    Assert.Equal(-800m, result);
}
[Fact]
void TestZeroRateThrowsDivideByZeroException()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 10m;
    decimal ratePerPeriod = 0m;
    decimal numberOfPeriods = 2m;
    System.Action action = () => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    System.DivideByZeroException exception = Assert.Throws<System.DivideByZeroException>(action);

    Assert.NotNull(exception);
}
[Fact]
void TestZeroNumberOfPeriodsThrowsDivideByZeroException()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 10m;
    decimal ratePerPeriod = 1m;
    decimal numberOfPeriods = 0m;
    System.Action action = () => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    System.DivideByZeroException exception = Assert.Throws<System.DivideByZeroException>(action);

    Assert.NotNull(exception);
}
[Fact]
void TestRateNegativeOneAndNegativePeriodsThrowsOverflowException()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 0m;
    decimal ratePerPeriod = -1m;
    decimal numberOfPeriods = -1m;
    System.Action action = () => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    System.OverflowException exception = Assert.Throws<System.OverflowException>(action);

    Assert.NotNull(exception);
}
[Fact]
void TestMaximumRateThrowsOverflowException()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 10m;
    decimal ratePerPeriod = decimal.MaxValue;
    decimal numberOfPeriods = 1m;
    System.Action action = () => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    System.OverflowException exception = Assert.Throws<System.OverflowException>(action);

    Assert.NotNull(exception);
}
[Fact]
void TestZeroPresentValueReturnsNegativeBalloonPaymentContribution()
{
    decimal presentValue = 0m;
    decimal balloonAmount = 100m;
    decimal ratePerPeriod = 1m;
    decimal numberOfPeriods = 1m;

    decimal result = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);

    Assert.Equal(-100m, result);
}

    }
}
