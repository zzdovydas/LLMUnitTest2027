using Xunit;

namespace focal.Tests
{
    public class Method_id_321Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestXEndLessThanXStartThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(10.0, 5.0, 0.1, 0.0, (x, y) => x + y)); }
[Fact] internal void TestXEndEqualToXStartThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(5.0, 5.0, 0.1, 0.0, (x, y) => x + y)); }
[Fact] internal void TestStepSizeZeroThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.0, 0.0, (x, y) => x + y)); }
[Fact] internal void TestNegativeStepSizeThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, -0.1, 0.0, (x, y) => x + y)); }
[Fact] internal void TestValidInputReturnsListWithInitialPoint() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.5, 1.0, (x, y) => x + y); Assert.NotNull(result); Assert.NotEmpty(result); Assert.Equal(0.0, result[0][0]); Assert.Equal(1.0, result[0][1]); }
[Fact] internal void TestValidInputReturnsCorrectNumberOfPoints() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.5, 0.0, (x, y) => x + y); Assert.Equal(3, result.Count); }
[Fact] internal void TestSingleStepComputation() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 0.1, 0.1, 0.0, (x, y) => 1.0); Assert.Equal(2, result.Count); Assert.Equal(0.0, result[0][0]); Assert.Equal(0.0, result[0][1]); Assert.Equal(0.1, result[1][0], 10); }
[Fact] internal void TestMultipleStepsComputation() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.25, 0.0, (x, y) => 1.0); Assert.Equal(5, result.Count); Assert.Equal(0.0, result[0][0]); Assert.Equal(1.0, result[4][0], 10); }
[Fact] internal void TestXCurrentIncrementsByStepSize() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 0.5, 0.1, 0.0, (x, y) => 0.0); Assert.Equal(6, result.Count); for (int i = 0; i < result.Count; i++) { Assert.Equal(i * 0.1, result[i][0], 10); } }
[Fact] internal void TestConstantFunctionYRemainsSameWithZeroDerivative() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.1, 5.0, (x, y) => 0.0); foreach (var point in result) { Assert.Equal(5.0, point[1], 10); } }
[Fact] internal void TestLinearFunctionWithConstantDerivative() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.5, 0.0, (x, y) => 2.0); Assert.Equal(3, result.Count); Assert.Equal(0.0, result[0][1]); Assert.Equal(1.0, result[1][1], 5); Assert.Equal(2.0, result[2][1], 5); }
[Fact] internal void TestSmallStepSizeProducesMorePoints() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.1, 0.0, (x, y) => x); Assert.Equal(11, result.Count); }
[Fact] internal void TestLargeStepSizeProducesFewerPoints() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 10.0, 5.0, 0.0, (x, y) => x); Assert.Equal(3, result.Count); }
[Fact] internal void TestNegativeYStartValue() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.5, -5.0, (x, y) => 0.0); Assert.Equal(0.0, result[0][0]); Assert.Equal(-5.0, result[0][1]); }
[Fact] internal void TestNegativeXStartAndXEnd() { var result = Method_id_321.ClassicRungeKuttaMethod(-2.0, -1.0, 0.5, 0.0, (x, y) => 1.0); Assert.Equal(3, result.Count); Assert.Equal(-2.0, result[0][0]); Assert.Equal(-1.0, result[2][0], 10); }
[Fact] internal void TestRungeKuttaK1K2K3K4Calculation() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 0.1, 0.1, 1.0, (x, y) => y); Assert.Equal(2, result.Count); Assert.True(result[1][1] > 1.0); }
[Fact] internal void TestStepSizeExactlyDividesRange() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.25, 0.0, (x, y) => x + y); Assert.Equal(5, result.Count); Assert.Equal(1.0, result[4][0], 10); }
[Fact] internal void TestStepSizeDoesNotExactlyDivideRange() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 1.0, 0.3, 0.0, (x, y) => x); Assert.Equal(5, result.Count); Assert.True(result[result.Count - 1][0] >= 1.0); }
[Fact] internal void TestFunctionDependsOnBothXAndY() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 0.5, 0.1, 1.0, (x, y) => x * y); Assert.Equal(6, result.Count); Assert.NotEqual(result[0][1], result[result.Count - 1][1]); }
[Fact] internal void TestVerySmallStepSize() { var result = Method_id_321.ClassicRungeKuttaMethod(0.0, 0.1, 0.01, 0.0, (x, y) => 1.0); Assert.Equal(11, result.Count); }

    }
}
