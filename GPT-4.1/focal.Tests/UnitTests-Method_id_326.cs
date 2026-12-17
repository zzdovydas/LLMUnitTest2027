using Xunit;

namespace focal.Tests
{
    public class Method_id_326Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ErrorBelowMinimumThrowsArgumentException() { double x = 1.0; double error = 0.0; Func<double, int, double> term = (a, b) => 1.0; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(x, error, term)); }
[Fact] public void ErrorAboveMaximumThrowsArgumentException() { double x = 1.0; double error = 1.0; Func<double, int, double> term = (a, b) => 1.0; Assert.Throws<ArgumentException>(() => Method_id_326.ErrorTermWrapper(x, error, term)); }
[Fact] public void ErrorTermWrapperReturnsZeroOnFirstTermBelowError() { double x = 2.0; double error = 0.5; Func<double, int, double> term = (a, b) => 0.1; double result = Method_id_326.ErrorTermWrapper(x, error, term); Assert.Equal(0.0, result); }
[Fact] public void ErrorTermWrapperSumsMultipleTermsUntilError() { double x = 3.0; double error = 0.05; int count = 0; Func<double, int, double> term = (a, b) => { if (b == 0) return 0.2; if (b == 1) return 0.1; return 0.01; }; double result = Method_id_326.ErrorTermWrapper(x, error, term); Assert.Equal(0.2, result, 8); }
[Fact] public void ErrorTermWrapperHandlesNegativeTermCoefficient() { double x = 4.0; double error = 0.03; Func<double, int, double> term = (a, b) => b == 0 ? -0.2 : 0.01; double result = Method_id_326.ErrorTermWrapper(x, error, term); Assert.Equal(0.0, result, 8); }
[Fact] public void ErrorTermWrapperHandlesTermEqualsExactlyError() { double x = 5.0; double error = 0.1; bool called = false; Func<double, int, double> term = (a, b) => { called = true; return 0.1; }; double result = Method_id_326.ErrorTermWrapper(x, error, term); Assert.True(called); Assert.Equal(0.0, result, 8); }

    }
}
