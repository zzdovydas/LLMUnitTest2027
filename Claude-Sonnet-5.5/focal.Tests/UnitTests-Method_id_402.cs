using Xunit;

namespace focal.Tests
{
    public class Method_id_402Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAnnualCompoundingReturnsSameRate() { decimal result = Method_id_402.CalcAnnualPercentageYield(0.05m, 1m); Assert.Equal(0.05m, Math.Round(result, 6)); }
[Fact] public void TestZeroRateReturnsZero() { decimal result = Method_id_402.CalcAnnualPercentageYield(0m, 12m); Assert.Equal(0m, result); }
[Fact] public void TestMonthlyCompoundingReturnsExpectedValue() { decimal result = Method_id_402.CalcAnnualPercentageYield(0.12m, 12m); Assert.Equal(0.126825m, Math.Round(result, 6)); }
[Fact] public void TestQuarterlyCompoundingReturnsExpectedValue() { decimal result = Method_id_402.CalcAnnualPercentageYield(0.08m, 4m); Assert.Equal(0.082432m, Math.Round(result, 6)); }
[Fact] public void TestZeroCompoundingPeriodsThrowsDivideByZeroException() { Assert.Throws<DivideByZeroException>(() => Method_id_402.CalcAnnualPercentageYield(0.05m, 0m)); }
[Fact] public void TestNegativeRateReturnsNegativeYield() { decimal result = Method_id_402.CalcAnnualPercentageYield(-0.05m, 1m); Assert.Equal(-0.05m, Math.Round(result, 6)); }

    }
}
