using Xunit;

namespace focal.Tests
{
    public class Method_id_402Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalcAnnualPercentageYieldCompoundedOnceReturnsSameRate() { decimal rate = 0.05m; decimal compounded = 1m; decimal expected = 0.05m; decimal actual = Method_id_402.CalcAnnualPercentageYield(rate, compounded); Assert.Equal(expected, actual); }
[Fact] public void CalcAnnualPercentageYieldZeroRateReturnsZero() { decimal rate = 0m; decimal compounded = 12m; decimal expected = 0m; decimal actual = Method_id_402.CalcAnnualPercentageYield(rate, compounded); Assert.Equal(expected, actual); }
[Fact] public void CalcAnnualPercentageYieldCompoundedTwiceCalculatesCorrectly() { decimal rate = 1m; decimal compounded = 2m; decimal expected = 1.25m; decimal actual = Method_id_402.CalcAnnualPercentageYield(rate, compounded); Assert.Equal(expected, actual); }
[Fact] public void CalcAnnualPercentageYieldNegativeRateCalculatesCorrectly() { decimal rate = -0.5m; decimal compounded = 2m; decimal expected = -0.4375m; decimal actual = Method_id_402.CalcAnnualPercentageYield(rate, compounded); Assert.Equal(expected, actual); }
[Fact] public void CalcAnnualPercentageYieldZeroTimesCompoundedThrowsDivideByZeroException() { decimal rate = 0.05m; decimal compounded = 0m; Assert.Throws<DivideByZeroException>(() => Method_id_402.CalcAnnualPercentageYield(rate, compounded)); }

    }
}
