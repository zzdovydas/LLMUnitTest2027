using Xunit;

namespace focal.Tests
{
    public class Method_id_313Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEulerStepComputesCorrectNextValue() { double xCurrent = 1.0; double stepSize = 0.5; double yCurrent = 2.0; Func<double, double, double> yDerivative = (x, y) => 2 * x + y; double expected = 4.0; double actual = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(expected, actual, 5); }
[Fact] public void TestEulerStepWithZeroStepSizeReturnsCurrentY() { double xCurrent = 5.0; double stepSize = 0.0; double yCurrent = 10.0; Func<double, double, double> yDerivative = (x, y) => x * y; double expected = 10.0; double actual = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(expected, actual, 5); }
[Fact] public void TestEulerStepWithNegativeStepSizeComputesCorrectNextValue() { double xCurrent = 1.0; double stepSize = -0.5; double yCurrent = 2.0; Func<double, double, double> yDerivative = (x, y) => x + y; double expected = 0.5; double actual = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(expected, actual, 5); }
[Fact] public void TestEulerStepWithNullDerivativeThrowsNullReferenceException() { double xCurrent = 0.0; double stepSize = 0.1; double yCurrent = 1.0; Assert.Throws<NullReferenceException>(() => Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, null)); }

    }
}
