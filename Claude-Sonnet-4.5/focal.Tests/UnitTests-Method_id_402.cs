using Xunit;

namespace focal.Tests
{
    public class Method_id_402Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPositiveRatesAndCompounding() { decimal statedRate = 0.05m; decimal timesCompounded = 12m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > 0); }
[Fact] internal void TestZeroStatedRateReturnsZero() { decimal statedRate = 0m; decimal timesCompounded = 4m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.Equal(0m, result); }
[Fact] internal void TestCompoundedOncePerYear() { decimal statedRate = 0.10m; decimal timesCompounded = 1m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.Equal(0.10m, result, 5); }
[Fact] internal void TestHighFrequencyCompounding() { decimal statedRate = 0.06m; decimal timesCompounded = 365m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > statedRate); }
[Fact] internal void TestVerySmallStatedRate() { decimal statedRate = 0.0001m; decimal timesCompounded = 12m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > 0); }
[Fact] internal void TestLargeStatedRate() { decimal statedRate = 0.50m; decimal timesCompounded = 4m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > statedRate); }
[Fact] internal void TestQuarterlyCompounding() { decimal statedRate = 0.08m; decimal timesCompounded = 4m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > 0.08m); }
[Fact] internal void TestMonthlyCompounding() { decimal statedRate = 0.12m; decimal timesCompounded = 12m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > 0.12m); }
[Fact] internal void TestDailyCompounding() { decimal statedRate = 0.05m; decimal timesCompounded = 365m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > 0.05m && result < 0.06m); }
[Fact] internal void TestSemiAnnualCompounding() { decimal statedRate = 0.10m; decimal timesCompounded = 2m; decimal result = Method_id_402.CalcAnnualPercentageYield(statedRate, timesCompounded); Assert.True(result > 0.10m); }

    }
}
