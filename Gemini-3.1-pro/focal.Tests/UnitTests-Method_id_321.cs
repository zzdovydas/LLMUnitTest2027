using Xunit;

namespace focal.Tests
{
    public class Method_id_321Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(1, 0)] [InlineData(1, 1)] public void TestXStartGreaterOrEqualXEndThrowsArgumentOutOfRangeException(double xStart, double xEnd) { Assert.Throws<ArgumentOutOfRangeException>("xEnd", () => Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, 0.1, 0, (x, y) => x + y)); }
[Theory] [InlineData(0)] [InlineData(-0.1)] public void TestStepSizeLessOrEqualZeroThrowsArgumentOutOfRangeException(double stepSize) { Assert.Throws<ArgumentOutOfRangeException>("stepSize", () => Method_id_321.ClassicRungeKuttaMethod(0, 1, stepSize, 0, (x, y) => x + y)); }
[Fact] public void TestClassicRungeKuttaMethodReturnsCorrectPoints() { double xStart = 0; double xEnd = 1; double stepSize = 0.5; double yStart = 1; Func<double, double, double> function = (x, y) => x + y; var result = Method_id_321.ClassicRungeKuttaMethod(xStart, xEnd, stepSize, yStart, function); Assert.Equal(3, result.Count); Assert.Equal(0, result[0][0]); Assert.Equal(1, result[0][1]); Assert.Equal(0.5, result[1][0]); Assert.Equal(1.796875, result[1][1], 5); Assert.Equal(1.0, result[2][0]); }

    }
}
