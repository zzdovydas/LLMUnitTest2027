using Xunit;

namespace focal.Tests
{
    public class Method_id_3Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAdditionReturnsCorrectResult() { var calc = new Method_id_3(); var result = calc.calculate("+", "2", "3"); Assert.Equal("5", result); }
[Fact] public void TestSubtractionReturnsCorrectResult() { var calc = new Method_id_3(); var result = calc.calculate("-", "5", "3"); Assert.Equal("2", result); }
[Fact] public void TestMultiplicationReturnsCorrectResult() { var calc = new Method_id_3(); var result = calc.calculate("X", "2", "4"); Assert.Equal("8", result); }
[Fact] public void TestDivisionReturnsCorrectTrimmedResult() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "10", "4", 6); Assert.Equal("2.5000", result); }
[Fact] public void TestDivisionByZeroReturnsE() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "5", "0"); Assert.Equal("E", result); }
[Fact] public void TestDivisionResultIntegerPartTooLongReturnsE() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "100000000", "0.5", 5); Assert.Equal("E", result); }
[Fact] public void TestUnknownOperatorReturnsE() { var calc = new Method_id_3(); var result = calc.calculate("$", "1", "2"); Assert.Equal("E", result); }
[Fact] public void TestPercentOperatorReturnsE() { var calc = new Method_id_3(); var result = calc.calculate("%", "6", "2"); Assert.Equal("E", result); }
[Fact] public void TestDivisionResultUsesRemainingLengthFractionalPart() { var calc = new Method_id_3(); var result = calc.calculate("Ã·", "1", "3", 4); Assert.Equal("0.333", result); }
[Theory] [InlineData("+","foo","2")] [InlineData("X","1","bar")] [InlineData("-","baz","10")] public void TestInvalidNumberThrowsFormatException(string op, string op1, string op2) { var calc = new Method_id_3(); Assert.Throws<FormatException>(() => calc.calculate(op, op1, op2)); }

    }
}
