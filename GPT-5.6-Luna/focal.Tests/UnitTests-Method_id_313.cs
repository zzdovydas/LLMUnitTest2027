using Xunit;

namespace focal.Tests
{
    public class Method_id_313Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEulerStepUsesCurrentValues() { double receivedX = double.NaN; double receivedY = double.NaN; var result = Method_id_313.EulerStep(2.0, 0.25, 4.0, (x, y) => { receivedX = x; receivedY = y; return 8.0; }); Assert.Equal(6.0, result); Assert.Equal(2.0, receivedX); Assert.Equal(4.0, receivedY); }
[Fact] public void TestEulerStepHandlesNegativeStepAndDerivative() { var result = Method_id_313.EulerStep(-3.0, -0.5, 10.0, (x, y) => -4.0); Assert.Equal(12.0, result); }
[Fact] public void TestEulerStepReturnsCurrentValueForZeroStep() { var derivativeCalled = false; var result = Method_id_313.EulerStep(5.0, 0.0, 7.5, (x, y) => { derivativeCalled = true; return 100.0; }); Assert.Equal(7.5, result); Assert.True(derivativeCalled); }
[Fact] public void TestEulerStepReturnsCurrentValueForZeroDerivative() { var result = Method_id_313.EulerStep(1.0, 3.0, -2.5, (x, y) => 0.0); Assert.Equal(-2.5, result); }
[Fact] public void TestEulerStepPropagatesNanFromDerivative() { var result = Method_id_313.EulerStep(1.0, 2.0, 3.0, (x, y) => double.NaN); Assert.True(double.IsNaN(result)); }
[Fact] public void TestEulerStepPropagatesNanFromNanCurrentValue() { var result = Method_id_313.EulerStep(1.0, 2.0, double.NaN, (x, y) => 4.0); Assert.True(double.IsNaN(result)); }
[Fact] public void TestEulerStepHandlesInfiniteValues() { var result = Method_id_313.EulerStep(double.PositiveInfinity, 2.0, double.NegativeInfinity, (x, y) => 1.5); Assert.True(double.IsNegativeInfinity(result)); }
[Fact] public void TestEulerStepThrowsForNullDerivative() { Assert.Throws<NullReferenceException>(() => Method_id_313.EulerStep(0.0, 1.0, 0.0, null)); }

    }
}
