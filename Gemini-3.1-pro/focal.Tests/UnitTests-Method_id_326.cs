using Xunit;

namespace focal.Tests
{
    public class Method_id_326Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0.0)] [InlineData(-1.5)] public void TestErrorLessThanOrEqualZeroThrowsArgumentException(double error) { double x = 1.0; Func<double, int, double> term = (val, i) => 1.0; Action act = () => Method_id_326.ErrorTermWrapper(x, error, term); Assert.Throws<ArgumentException>(act); }
[Theory] [InlineData(1.0)] [InlineData(1.5)] public void TestErrorGreaterThanOrEqualOneThrowsArgumentException(double error) { double x = 1.0; Func<double, int, double> term = (val, i) => 1.0; Action act = () => Method_id_326.ErrorTermWrapper(x, error, term); Assert.Throws<ArgumentException>(act); }
[Fact] public void TestValidErrorCalculatesApproximationCorrectly() { double x = 2.0; double error = 0.1; Func<double, int, double> term = (val, i) => { if (i == 0) return 0.5; if (i == 1) return 0.2; return 0.05; }; double expected = 0.7; double actual = Method_id_326.ErrorTermWrapper(x, error, term); Assert.Equal(expected, actual); }
[Fact] public void TestFirstTermLessThanErrorReturnsZero() { double x = 5.0; double error = 0.5; Func<double, int, double> term = (val, i) => 0.1; double expected = 0.0; double actual = Method_id_326.ErrorTermWrapper(x, error, term); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeTermAbsoluteValueIsChecked() { double x = 1.0; double error = 0.25; Func<double, int, double> term = (val, i) => { if (i == 0) return -0.5; return -0.1; }; double expected = -0.5; double actual = Method_id_326.ErrorTermWrapper(x, error, term); Assert.Equal(expected, actual); }

    }
}
