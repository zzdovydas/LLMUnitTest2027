using Xunit;

namespace focal.Tests
{
    public class Method_id_321Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestXEndLessThanXStartThrowsArgumentOutOfRangeException() { Func<double, double, double> function = (x, y) => x + y; var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(1.0, 0.0, 0.1, 0.0, function)); Assert.Contains("xEnd should be greater than xStart", exception.Message); Assert.Equal("xEnd", exception.ParamName); }
[Fact] public void TestXEndEqualsXStartThrowsArgumentOutOfRangeException() { Func<double, double, double> function = (x, y) => x + y; var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(1.0, 1.0, 0.1, 0.0, function)); Assert.Contains("xEnd should be greater than xStart", exception.Message); Assert.Equal("xEnd", exception.ParamName); }
[Fact] public void TestStepSizeZeroThrowsArgumentOutOfRangeException() { Func<double, double, double> function = (x, y) => x + y; var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.0, 0.0, function)); Assert.Contains("stepSize should be greater than zero", exception.Message); Assert.Equal("stepSize", exception.ParamName); }
[Fact] public void TestStepSizeNegativeThrowsArgumentOutOfRangeException() { Func<double, double, double> function = (x, y) => x + y; var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, -0.1, 0.0, function)); Assert.Contains("stepSize should be greater than zero", exception.Message); Assert.Equal("stepSize", exception.ParamName); }
[Fact] public void TestRungeKuttaLinearFunction() { Func<double, double, double> function = (x, y) => 1.0; double xStart = 0.0; double xEnd = 1.0; double stepSize = 0.2; double yStart = 0.0; var result = Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function); Assert.NotNull(result); Assert.Equal(6, result.Count); Assert.Equal(xStart, result[0][0], 8); Assert.Equal(yStart, result[0][1], 8); Assert.Equal(xEnd, result[^1][0], 8); Assert.Equal(xEnd, result[^1][1], 8); }
[Fact] public void TestRungeKuttaExponentialFunction() { Func<double, double, double> function = (x, y) => y; double xStart = 0.0; double xEnd = 1.0; double stepSize = 0.2; double yStart = 1.0; var result = Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function); Assert.NotNull(result); Assert.Equal(6, result.Count); Assert.Equal(xStart, result[0][0], 8); Assert.Equal(yStart, result[0][1], 8); Assert.Equal(xEnd, result[^1][0], 8); Assert.Equal(Math.Exp(xEnd), result[^1][1], 0.01); }

    }
}
