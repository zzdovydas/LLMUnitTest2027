using Xunit;

namespace focal.Tests
{
    public class Method_id_403Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestCalcBalloonLoanPaymentNoBalloonReturnsExpected()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 0m;
    decimal ratePerPeriod = 0.1m;
    decimal numberOfPeriods = 1m;
    decimal expected = 110m;
    decimal actual = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);
    Assert.Equal(expected, actual, 4);
}
[Fact]
public void TestCalcBalloonLoanPaymentFullBalloonReturnsZero()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 110m;
    decimal ratePerPeriod = 0.1m;
    decimal numberOfPeriods = 1m;
    decimal expected = 0m;
    decimal actual = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);
    Assert.Equal(expected, actual, 4);
}
[Fact]
public void TestCalcBalloonLoanPaymentPartialBalloonReturnsExpected()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 55m;
    decimal ratePerPeriod = 0.1m;
    decimal numberOfPeriods = 1m;
    decimal expected = 55m;
    decimal actual = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);
    Assert.Equal(expected, actual, 4);
}
[Fact]
public void TestCalcBalloonLoanPaymentZeroValuesReturnsZero()
{
    decimal presentValue = 0m;
    decimal balloonAmount = 0m;
    decimal ratePerPeriod = 0.1m;
    decimal numberOfPeriods = 10m;
    decimal expected = 0m;
    decimal actual = Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);
    Assert.Equal(expected, actual, 4);
}
[Fact]
public void TestCalcBalloonLoanPaymentZeroRateThrowsDivideByZeroException()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 0m;
    decimal ratePerPeriod = 0m;
    decimal numberOfPeriods = 10m;
    Assert.Throws<DivideByZeroException>(() => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods));
}
[Fact]
public void TestCalcBalloonLoanPaymentZeroPeriodsThrowsDivideByZeroException()
{
    decimal presentValue = 100m;
    decimal balloonAmount = 0m;
    decimal ratePerPeriod = 0.1m;
    decimal numberOfPeriods = 0m;
    Assert.Throws<DivideByZeroException>(() => Method_id_403.CalcBalloonLoanPayment(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods));
}

    }
}
