using Xunit;

namespace focal.Tests
{
    public class Method_id_402Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalcAnnualPercentageYieldWithTypicalValuesReturnsCorrectResult() { var result = Method_id_402.CalcAnnualPercentageYield(0.05m, 12m); Assert.Equal((decimal)Math.Pow((double)(1 + (0.05m / 12m)), 12.0) - 1, result, 8); }
[Fact] public void CalcAnnualPercentageYieldWithZeroInterestReturnsZero() { var result = Method_id_402.CalcAnnualPercentageYield(0m, 12m); Assert.Equal(0m, result); }
[Fact] public void CalcAnnualPercentageYieldWithZeroCompoundingThrowsDivideByZeroException() { Assert.Throws<DivideByZeroException>(() => Method_id_402.CalcAnnualPercentageYield(0.05m, 0m)); }
[Fact] public void CalcAnnualPercentageYieldWithNegativeInterestCalculatesCorrectly() { var result = Method_id_402.CalcAnnualPercentageYield(-0.05m, 12m); Assert.Equal((decimal)Math.Pow((double)(1 + (-0.05m / 12m)), 12.0) - 1, result, 8); }
[Fact] public void CalcAnnualPercentageYieldWithOneCompoundingReturnsCorrectResult() { var result = Method_id_402.CalcAnnualPercentageYield(0.05m, 1m); Assert.Equal((decimal)Math.Pow((double)(1 + (0.05m / 1m)), 1.0) - 1, result, 8); }
[Fact] public void CalcAnnualPercentageYieldWithNegativeCompoundingCalculatesCorrectly() { var result = Method_id_402.CalcAnnualPercentageYield(0.05m, -12m); Assert.Equal((decimal)Math.Pow((double)(1 + (0.05m / -12m)), -12.0) - 1, result, 8); }
[Fact] public void CalcAnnualPercentageYieldWithZeroInterestAndZeroCompoundingThrowsDivideByZeroException() { Assert.Throws<DivideByZeroException>(() => Method_id_402.CalcAnnualPercentageYield(0m, 0m)); }

    }
}
