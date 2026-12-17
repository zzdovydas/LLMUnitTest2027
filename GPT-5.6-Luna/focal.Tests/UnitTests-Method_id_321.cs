using Xunit;

namespace focal.Tests
{
    public class Method_id_321Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStartGreaterThanEndThrowsArgumentOutOfRangeException() { var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(2.0, 1.0, 0.1, 0.0, (x, y) => y)); Assert.Equal("xEnd", exception.ParamName); Assert.Equal("xEnd should be greater than xStart", exception.Message); }
[Fact] public void TestEqualBoundsThrowsArgumentOutOfRangeException() { var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(1.0, 1.0, 0.1, 0.0, (x, y) => y)); Assert.Equal("xEnd", exception.ParamName); Assert.Equal("xEnd should be greater than xStart", exception.Message); }
[Fact] public void TestZeroStepThrowsArgumentOutOfRangeException() { var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.0, 0.0, (x, y) => y)); Assert.Equal("stepSize", exception.ParamName); Assert.Equal("stepSize should be greater than zero", exception.Message); }
[Fact] public void TestNegativeStepThrowsArgumentOutOfRangeException() { var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, -0.1, 0.0, (x, y) => y)); Assert.Equal("stepSize", exception.ParamName); Assert.Equal("stepSize should be greater than zero", exception.Message); }
[Fact] public void TestRungeKuttaProducesExpectedPointsForConstantDerivative() { var points = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.5, 3.0, (x, y) => 2.0); Assert.Equal(3, points.Count); Assert.Equal(0.0, points[0][0]); Assert.Equal(3.0, points[0][1]); Assert.Equal(0.5, points[1][0]); Assert.Equal(4.0, points[1][1]); Assert.Equal(1.0, points[2][0]); Assert.Equal(5.0, points[2][1]); }
[Fact] public void TestRungeKuttaUsesAllStagesForOneStep() { var calls = new System.Collections.Generic.List<double[]>(); System.Func<double, double, double> function = (x, y) => { calls.Add(new[] { x, y }); return x + y; }; var points = Method_id_321.ClassicRungeKuttaMethod(0.0, 0.5, 0.5, 1.0, function); Assert.Equal(2, points.Count); Assert.Equal(0.0, points[0][0]); Assert.Equal(1.0, points[0][1]); Assert.Equal(0.5, points[1][0]); Assert.Equal(1.796875, points[1][1]); Assert.Equal(4, calls.Count); Assert.Equal(0.0, calls[0][0]); Assert.Equal(1.0, calls[0][1]); Assert.Equal(0.25, calls[1][0]); Assert.Equal(1.25, calls[1][1]); Assert.Equal(0.25, calls[2][0]); Assert.Equal(1.375, calls[2][1]); Assert.Equal(0.5, calls[3][0]); Assert.Equal(1.8125, calls[3][1]); }
[Fact] public void TestPositiveNonDividingStepOvershootsEnd() { var points = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.6, 5.0, (x, y) => 0.0); Assert.Equal(3, points.Count); Assert.Equal(0.0, points[0][0]); Assert.Equal(5.0, points[0][1]); Assert.Equal(0.6, points[1][0]); Assert.Equal(5.0, points[1][1]); Assert.Equal(1.2, points[2][0]); Assert.Equal(5.0, points[2][1]); }
[Fact] public void TestNullFunctionThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.5, 0.0, null)); }

    }
}
