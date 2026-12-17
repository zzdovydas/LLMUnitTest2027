using Xunit;

namespace focal.Tests
{
    public class Method_id_326Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0.0)] [InlineData(-0.5)] [InlineData(1.0)] [InlineData(2.0)] public void TestInvalidErrorThrowsArgumentException(double error) { Func<double, int, double> term = (x, i) => 0.0; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(1.0, error, term)); }
[Fact] public void TestFirstTermSmallerThanErrorReturnsZero() { Func<double, int, double> term = (x, i) => 0.5; double result = Method_id_326.ErrorTermWrapper(1.0, 0.9, term); Assert.Equal(0.0, result); }
[Fact] public void TestConstantTermsThenZeroReturnsSum() { Func<double, int, double> term = (x, i) => i < 3 ? 1.0 : 0.0; double result = Method_id_326.ErrorTermWrapper(1.0, 0.5, term); Assert.Equal(3.0, result); }
[Fact] public void TestNegativeTermsUseAbsoluteValue() { Func<double, int, double> term = (x, i) => i < 2 ? -1.0 : 0.0; double result = Method_id_326.ErrorTermWrapper(1.0, 0.5, term); Assert.Equal(-2.0, result); }
[Fact] public void TestTermReceivesXValue() { Func<double, int, double> term = (x, i) => i == 0 ? x : 0.0; double result = Method_id_326.ErrorTermWrapper(5.0, 0.5, term); Assert.Equal(5.0, result); }
[Fact] public void TestExponentialSeriesApproximation() { Func<double, int, double> term = (x, i) => { double factorial = 1.0; for (int k = 2; k <= i; k++) { factorial *= k; } return Math.Pow(x, i) / factorial; }; double result = Method_id_326.ErrorTermWrapper(1.0, 0.01, term); Assert.Equal(2.7083, result, 4); }

    }
}
