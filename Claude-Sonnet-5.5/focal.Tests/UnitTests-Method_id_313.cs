using Xunit;

namespace focal.Tests
{
    public class Method_id_313Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEulerStepConstantDerivative() { double xCurrent = 0.0; double stepSize = 0.5; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => 2.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(2.0, result, 10); }
[Fact] public void TestEulerStepDerivativeDependsOnY() { double xCurrent = 0.0; double stepSize = 0.1; double yCurrent = 2.0; Func<double, double, double> yDerivative = (x, y) => y; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(2.2, result, 10); }
[Fact] public void TestEulerStepDerivativeDependsOnX() { double xCurrent = 3.0; double stepSize = 0.5; double yCurrent = 1.0; Func<double, double, double> yDerivative = (x, y) => x; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(2.5, result, 10); }
[Fact] public void TestEulerStepZeroStepSizeReturnsCurrentY() { double xCurrent = 1.0; double stepSize = 0.0; double yCurrent = 5.0; Func<double, double, double> yDerivative = (x, y) => 100.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(5.0, result, 10); }
[Fact] public void TestEulerStepNegativeStepSize() { double xCurrent = 1.0; double stepSize = -0.5; double yCurrent = 3.0; Func<double, double, double> yDerivative = (x, y) => 4.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(1.0, result, 10); }
[Fact] public void TestEulerStepZeroDerivativeReturnsCurrentY() { double xCurrent = 2.0; double stepSize = 0.5; double yCurrent = 7.0; Func<double, double, double> yDerivative = (x, y) => 0.0; double result = Method_id_313.EulerStep(xCurrent, stepSize, yCurrent, yDerivative); Assert.Equal(7.0, result, 10); }
[Fact] public void TestEulerStepNullDerivativeThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_313.EulerStep(0.0, 0.1, 1.0, null)); }
[Fact] public void TestEulerStepDerivativeReceivesCorrectArguments() { double receivedX = 0.0; double receivedY = 0.0; Func<double, double, double> yDerivative = (x, y) => { receivedX = x; receivedY = y; return 1.0; }; double result = Method_id_313.EulerStep(4.0, 0.25, 6.0, yDerivative); Assert.Equal(4.0, receivedX, 10); Assert.Equal(6.0, receivedY, 10); Assert.Equal(6.25, result, 10); }

    }
}
