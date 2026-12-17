using Xunit;

namespace focal.Tests
{
    public class Method_id_313Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBasicEulerStepCalculation() { double xCurrent = 0.0; double stepSize = 0.1; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(1.1, result, 10); }
[Fact] internal void TestEulerStepWithZeroStepSize() { double xCurrent = 0.0; double stepSize = 0.0; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(1.0, result); }
[Fact] internal void TestEulerStepWithNegativeStepSize() { double xCurrent = 1.0; double stepSize = -0.1; double yCurrent = 2.0; Func<double, double, double> yDerivative = (x, y) => x + y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(1.7, result, 10); }
[Fact] internal void TestEulerStepWithZeroYCurrent() { double xCurrent = 1.0; double stepSize = 0.5; double yCurrent = 0.0; Func<double, double, double> yDerivative = (x, y) => x; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(0.5, result, 10); }
[Fact] internal void TestEulerStepWithNegativeYCurrent() { double xCurrent = 0.0; double stepSize = 0.1; double yCurrent = -1.0; Func<double, double, double> yDerivative = (x, y) => y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(-1.1, result, 10); }
[Fact] internal void TestEulerStepWithConstantDerivative() { double xCurrent = 5.0; double stepSize = 1.0; double yCurrent = 10.0; Func<double, double, double> yDerivative = (x, y) => 3.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(13.0, result); }
[Fact] internal void TestEulerStepWithComplexDerivative() { double xCurrent = 2.0; double stepSize = 0.2; double yCurrent = 3.0; Func<double, double, double> yDerivative = (x, y) => x * x + y * y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); double expected = 3.0 + 0.2 * (2.0 * 2.0 + 3.0 * 3.0); Assert.Equal(expected, result, 10); }
[Fact] internal void TestEulerStepWithLargeStepSize() { double xCurrent = 0.0; double stepSize = 10.0; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => 0.5; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(6.0, result); }
[Fact] internal void TestEulerStepWithDerivativeReturningZero() { double xCurrent = 1.0; double stepSize = 0.5; double yCurrent = 5.0; Func<double, double, double> yDerivative = (x, y) => 0.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(5.0, result); }
[Fact] internal void TestEulerStepWithNegativeXCurrent() { double xCurrent = -2.0; double stepSize = 0.1; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => x; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(0.8, result, 10); }
[Fact] internal void TestEulerStepWithVerySmallStepSize() { double xCurrent = 0.0; double stepSize = 0.0001; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(1.0001, result, 10); }
[Fact] internal void TestEulerStepWithDerivativeDependingOnlyOnX() { double xCurrent = 3.0; double stepSize = 0.5; double yCurrent = 2.0; Func<double, double, double> yDerivative = (x, y) => 2 * x; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(5.0, result, 10); }
[Fact] internal void TestEulerStepWithDerivativeDependingOnlyOnY() { double xCurrent = 1.0; double stepSize = 0.25; double yCurrent = 4.0; Func<double, double, double> yDerivative = (x, y) => -y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(3.0, result, 10); }

    }
}
