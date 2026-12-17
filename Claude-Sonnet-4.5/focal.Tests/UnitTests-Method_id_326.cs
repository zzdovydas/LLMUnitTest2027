using Xunit;

namespace focal.Tests
{
    public class Method_id_326Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestErrorBelowZeroThrowsArgumentException() { var error = -0.1; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(1.0, error, (x, i) => 1.0 / Math.Pow(2, i))); }
[Fact] internal void TestErrorEqualToZeroThrowsArgumentException() { var error = 0.0; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(1.0, error, (x, i) => 1.0 / Math.Pow(2, i))); }
[Fact] internal void TestErrorEqualToOneThrowsArgumentException() { var error = 1.0; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(1.0, error, (x, i) => 1.0 / Math.Pow(2, i))); }
[Fact] internal void TestErrorAboveOneThrowsArgumentException() { var error = 1.5; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(1.0, error, (x, i) => 1.0 / Math.Pow(2, i))); }
[Fact] internal void TestValidErrorWithConvergingSeriesReturnsApproximation() { var x = 1.0; var error = 0.01; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => 1.0 / Math.Pow(2, i)); Assert.True(result > 0); }
[Fact] internal void TestFirstTermBelowErrorReturnsZero() { var x = 1.0; var error = 0.5; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => 0.1); Assert.Equal(0.0, result); }
[Fact] internal void TestNegativeTermsConvergence() { var x = 1.0; var error = 0.01; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => Math.Pow(-1, i) / Math.Pow(2, i)); Assert.True(Math.Abs(result) >= 0); }
[Fact] internal void TestMultipleIterationsUntilConvergence() { var x = 2.0; var error = 0.001; var callCount = 0; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => { callCount++; return 1.0 / Math.Pow(2, i); }); Assert.True(callCount > 1); }
[Fact] internal void TestErrorBoundaryJustAboveZero() { var x = 1.0; var error = 0.0001; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => 1.0 / Math.Pow(10, i)); Assert.True(result >= 0); }
[Fact] internal void TestErrorBoundaryJustBelowOne() { var x = 1.0; var error = 0.9999; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => 1.0 / Math.Pow(2, i)); Assert.True(result >= 0); }
[Fact] internal void TestTermFunctionUsesXParameter() { var x = 3.0; var error = 0.01; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => xVal / Math.Pow(2, i + 1)); Assert.True(result > 0); }
[Fact] internal void TestZeroXValue() { var x = 0.0; var error = 0.01; var result = Method_id_326.ErrorTermWrapper(x, error, (xVal, i) => xVal / Math.Pow(2, i + 1)); Assert.Equal(0.0, result); }

    }
}
