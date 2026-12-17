using Xunit;

namespace focal.Tests
{
    public class Method_id_402Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroInterestRateReturnsZero()
{
    decimal statedAnnualInterestRate = 0m;
    decimal numberOfTimesCompounded = 12m;
    decimal expected = 0m;

    decimal actual = Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded);

    Assert.Equal(expected, actual);
}
[Fact] void TestSingleCompoundingReturnsStatedRate()
{
    decimal statedAnnualInterestRate = 0.05m;
    decimal numberOfTimesCompounded = 1m;
    decimal expected = 0.05m;

    decimal actual = Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded);

    Assert.Equal(expected, actual);
}
[Fact] void TestMonthlyCompoundingCalculatesAnnualPercentageYield()
{
    decimal statedAnnualInterestRate = 0.12m;
    decimal numberOfTimesCompounded = 12m;
    decimal expectedMinimum = 0.1268250301m;
    decimal expectedMaximum = 0.1268250302m;

    decimal actual = Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded);

    Assert.InRange(actual, expectedMinimum, expectedMaximum);
}
[Fact] void TestFractionalCompoundingCalculatesAnnualPercentageYield()
{
    decimal statedAnnualInterestRate = 0.10m;
    decimal numberOfTimesCompounded = 2.5m;
    decimal expectedMinimum = 0.103m;
    decimal expectedMaximum = 0.104m;

    decimal actual = Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded);

    Assert.InRange(actual, expectedMinimum, expectedMaximum);
}
[Fact] void TestNegativeInterestRateReturnsNegativeYield()
{
    decimal statedAnnualInterestRate = -0.10m;
    decimal numberOfTimesCompounded = 4m;
    decimal expectedMinimum = -0.0964m;
    decimal expectedMaximum = -0.0962m;

    decimal actual = Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded);

    Assert.InRange(actual, expectedMinimum, expectedMaximum);
}
[Fact] void TestNegativeCompoundingCountCalculatesUsingNegativeExponent()
{
    decimal statedAnnualInterestRate = 0.10m;
    decimal numberOfTimesCompounded = -1m;
    decimal expectedMinimum = 0.1111111111m;
    decimal expectedMaximum = 0.1111111112m;

    decimal actual = Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded);

    Assert.InRange(actual, expectedMinimum, expectedMaximum);
}
[Fact] void TestZeroCompoundingCountThrowsDivideByZeroException()
{
    decimal statedAnnualInterestRate = 0.05m;
    decimal numberOfTimesCompounded = 0m;

    System.DivideByZeroException exception = Assert.Throws<System.DivideByZeroException>(() => Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded));

    Assert.NotNull(exception);
}
[Fact] void TestMaximumInterestRateWithSingleCompoundingThrowsOverflowException()
{
    decimal statedAnnualInterestRate = decimal.MaxValue;
    decimal numberOfTimesCompounded = 1m;

    System.OverflowException exception = Assert.Throws<System.OverflowException>(() => Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded));

    Assert.NotNull(exception);
}
[Fact] void TestNegativeBaseWithFractionalCompoundingThrowsOverflowException()
{
    decimal statedAnnualInterestRate = -3m;
    decimal numberOfTimesCompounded = 2.5m;

    System.OverflowException exception = Assert.Throws<System.OverflowException>(() => Method_id_402.CalcAnnualPercentageYield(statedAnnualInterestRate, numberOfTimesCompounded));

    Assert.NotNull(exception);
}

    }
}
