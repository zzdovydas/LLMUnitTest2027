using Xunit;

namespace focal.Tests
{
    public class Method_id_326Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ErrorAtZeroThrowsArgumentException() { var calls = 0; System.Func<double, int, double> term = (value, index) => { calls++; return 0.0; }; var exception = Assert.Throws<System.ArgumentException>(() => Method_id_326.ErrorTermWrapper(3.0, 0.0, term)); Assert.Equal("Error value is not on interval (0.0; 1.0).", exception.Message); Assert.Equal(0, calls); }
[Fact] public void ErrorAtOneThrowsArgumentException() { var calls = 0; System.Func<double, int, double> term = (value, index) => { calls++; return 0.0; }; var exception = Assert.Throws<System.ArgumentException>(() => Method_id_326.ErrorTermWrapper(3.0, 1.0, term)); Assert.Equal("Error value is not on interval (0.0; 1.0).", exception.Message); Assert.Equal(0, calls); }
[Fact] public void TermAtErrorBoundaryReturnsInitialResult() { var calls = 0; var receivedX = 0.0; var receivedIndex = -1; System.Func<double, int, double> term = (value, index) => { calls++; receivedX = value; receivedIndex = index; return 0.25; }; var result = Method_id_326.ErrorTermWrapper(2.5, 0.25, term); Assert.Equal(0.0, result); Assert.Equal(1, calls); Assert.Equal(2.5, receivedX); Assert.Equal(0, receivedIndex); }
[Fact] public void TermsAboveAndBelowErrorReturnSumBeforeFinalTerm() { var calls = 0; System.Func<double, int, double> term = (value, index) => { calls++; return index == 0 ? 0.75 : 0.25; }; var result = Method_id_326.ErrorTermWrapper(2.5, 0.5, term); Assert.Equal(0.75, result); Assert.Equal(2, calls); }
[Fact] public void NegativeTermsUseAbsoluteValueForTermination() { var calls = 0; System.Func<double, int, double> term = (value, index) => { calls++; return index == 0 ? -0.75 : -0.25; }; var result = Method_id_326.ErrorTermWrapper(-2.5, 0.5, term); Assert.Equal(-0.75, result); Assert.Equal(2, calls); }
[Fact] public void NaNErrorIsAcceptedAndStopsAfterFirstTerm() { var calls = 0; System.Func<double, int, double> term = (value, index) => { calls++; return 1.0; }; var result = Method_id_326.ErrorTermWrapper(4.0, double.NaN, term); Assert.Equal(0.0, result); Assert.Equal(1, calls); }
[Fact] public void NaNTermStopsTheApproximation() { var calls = 0; System.Func<double, int, double> term = (value, index) => { calls++; return double.NaN; }; var result = Method_id_326.ErrorTermWrapper(4.0, 0.5, term); Assert.Equal(0.0, result); Assert.Equal(1, calls); }

    }
}
