using Xunit;

namespace focal.Tests
{
    public class Method_id_313Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void EulerStepStandardDerivativeReturnsExpectedValue() { double xCurrent = 1.0; double stepSize = 0.5; double yCurrent = 2.0; Func<double, double, double> yDerivative = (x, y) => x + y; double expected = yCurrent + stepSize * yDerivative(xCurrent, yCurrent); double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(expected, result); }
[Fact] public void EulerStepZeroStepSizeReturnsCurrentY() { double xCurrent = 2.0; double stepSize = 0.0; double yCurrent = 5.0; Func<double, double, double> yDerivative = (x, y) => 999.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(yCurrent, result); }
[Fact] public void EulerStepZeroDerivativeReturnsCurrentY() { double xCurrent = 0.0; double stepSize = 1.0; double yCurrent = 7.5; Func<double, double, double> yDerivative = (x, y) => 0.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(yCurrent, result); }
[Fact] public void EulerStepNegativeStepSize() { double xCurrent = 1.0; double stepSize = -1.0; double yCurrent = 3.0; Func<double, double, double> yDerivative = (x, y) => x - y; double expected = yCurrent + stepSize * yDerivative(xCurrent, yCurrent); double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(expected, result); }
[Fact] public void EulerStepNegativeDerivative() { double xCurrent = 5.0; double stepSize = 2.0; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => -3.0; double expected = yCurrent + stepSize * yDerivative(xCurrent, yCurrent); double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(expected, result); }
[Fact] public void EulerStepNullYDerivativeThrows() { double xCurrent = 0.0; double stepSize = 1.0; double yCurrent = 0.0; Assert.Throws<ArgumentNullException>(() => Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, null)); }

    }
}
