using Xunit;

namespace focal.Tests
{
    public class Method_id_3Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAdditionReturnsSum() { var calc = new Method_id_3(); var result = calc.calculate("+", "2", "3"); Assert.Equal("5", result); }
[Fact] public void TestSubtractionReturnsDifference() { var calc = new Method_id_3(); var result = calc.calculate("-", "10", "4"); Assert.Equal("6", result); }
[Fact] public void TestMultiplicationReturnsProduct() { var calc = new Method_id_3(); var result = calc.calculate("X", "6", "7"); Assert.Equal("42", result); }
[Fact] public void TestDivisionReturnsFormattedResult() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "10", "4"); Assert.Equal((2.5).ToString("N6"), result); }
[Fact] public void TestDivisionWithCustomMaxOutputSizeTrimsFraction() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "10", "2", 4); Assert.Equal((5.0).ToString("N2"), result); }
[Fact] public void TestDivisionByZeroReturnsError() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "10", "0"); Assert.Equal("E", result); }
[Fact] public void TestDivisionIntegerPartTooLongReturnsError() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "1000000000", "1"); Assert.Equal("E", result); }
[Fact] public void TestModuloOperatorReturnsError() { var calc = new Method_id_3(); var result = calc.calculate("%", "10", "3"); Assert.Equal("E", result); }
[Fact] public void TestUnknownOperatorReturnsError() { var calc = new Method_id_3(); var result = calc.calculate("?", "1", "2"); Assert.Equal("E", result); }

    }
}
