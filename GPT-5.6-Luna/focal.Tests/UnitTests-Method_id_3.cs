using Xunit;

namespace focal.Tests
{
    public class Method_id_3Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestAdditionReturnsSum() { var sut = new Method_id_3(); var actual = sut.calculate("+", "2", "3"); Assert.Equal("5", actual); }
[Fact] void TestSubtractionReturnsDifference() { var sut = new Method_id_3(); var actual = sut.calculate("-", "10", "3"); Assert.Equal("7", actual); }
[Fact] void TestMultiplicationReturnsProduct() { var sut = new Method_id_3(); var actual = sut.calculate("X", "4", "3"); Assert.Equal("12", actual); }
[Fact] void TestDivisionFormatsResultWithinOutputLimit() { var originalCulture = System.Globalization.CultureInfo.CurrentCulture; System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture; try { var sut = new Method_id_3(); var actual = sut.calculate("\u00C3\u00B7", "10", "4", 4); Assert.Equal("2.50", actual); } finally { System.Globalization.CultureInfo.CurrentCulture = originalCulture; } }
[Fact] void TestDivisionUsesDefaultOutputSize() { var originalCulture = System.Globalization.CultureInfo.CurrentCulture; System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture; try { var sut = new Method_id_3(); var actual = sut.calculate("\u00C3\u00B7", "10", "4"); Assert.Equal("2.5000000", actual); } finally { System.Globalization.CultureInfo.CurrentCulture = originalCulture; } }
[Fact] void TestDivisionByZeroReturnsError() { var sut = new Method_id_3(); var actual = sut.calculate("\u00C3\u00B7", "10", "0"); Assert.Equal("E", actual); }
[Fact] void TestDivisionReturnsErrorWhenIntegerPartExceedsMaximumSize() { var sut = new Method_id_3(); var actual = sut.calculate("\u00C3\u00B7", "100000000", "1", 8); Assert.Equal("E", actual); }
[Fact] void TestRemainderOperationReturnsError() { var sut = new Method_id_3(); var actual = sut.calculate("%", "10", "3"); Assert.Equal("E", actual); }
[Fact] void TestUnsupportedOperationReturnsError() { var sut = new Method_id_3(); var actual = sut.calculate("^", "10", "3"); Assert.Equal("E", actual); }
[Fact] void TestNullOperationReturnsError() { var sut = new Method_id_3(); var actual = sut.calculate(null, "10", "3"); Assert.Equal("E", actual); }
[Fact] void TestInvalidAdditionOperandThrowsFormatException() { var sut = new Method_id_3(); var act = () => sut.calculate("+", "notANumber", "1"); Assert.Throws<System.FormatException>(act); }

    }
}
