using Xunit;

namespace focal.Tests
{
    public class Method_id_321Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestXStartGreaterThanXEndThrowsArgumentOutOfRangeException() { var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(1.0, 0.0, 0.1, 0.0, (x, y) => x + y)); Assert.Equal("xEnd", ex.ParamName); }
[Fact] public void TestXStartEqualToXEndThrowsArgumentOutOfRangeException() { var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(1.0, 1.0, 0.1, 0.0, (x, y) => x + y)); Assert.Equal("xEnd", ex.ParamName); }
[Fact] public void TestZeroStepSizeThrowsArgumentOutOfRangeException() { var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.0, 0.0, (x, y) => x + y)); Assert.Equal("stepSize", ex.ParamName); }
[Fact] public void TestNegativeStepSizeThrowsArgumentOutOfRangeException() { var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, -0.1, 0.0, (x, y) => x + y)); Assert.Equal("stepSize", ex.ParamName); }
[Fact] public void TestConstantFunctionReturnsLinearSolution() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.25, 1.0, (x, y) => 2.0); Assert.Equal(5, result.Count); Assert.Equal(0.0, result[0][0], 10); Assert.Equal(1.0, result[0][1], 10); Assert.Equal(1.0, result[4][0], 10); Assert.Equal(3.0, result[4][1], 10); }
[Fact] public void TestExponentialGrowthApproximation() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.1, 1.0, (x, y) => y); var last = result[result.Count - 1]; Assert.Equal(11, result.Count); Assert.Equal(Math.E, last[1], 4); }
[Fact] public void TestFirstPointIsInitialConditions() { var result = Method_id_321.ClassicRungeKuttaMethod(2.0, 3.0, 0.5, 4.0, (x, y) => 0.0); Assert.Equal(2.0, result[0][0]); Assert.Equal(4.0, result[0][1]); Assert.Equal(3, result.Count); Assert.Equal(4.0, result[2][1], 10); }
[Fact] public void TestStepSizeLargerThanIntervalProducesSingleStep() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 5.0, 1.0, (x, y) => 1.0); Assert.Equal(2, result.Count); Assert.Equal(5.0, result[1][0], 10); Assert.Equal(6.0, result[1][1], 10); }

    }
}
