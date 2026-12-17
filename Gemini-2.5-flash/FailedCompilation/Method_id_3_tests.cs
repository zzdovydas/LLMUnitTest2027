using Xunit;

namespace focal.Tests
{
    public class Method_id_3Tests
    {
        // Generated tests will be inserted below.
        [Fact] Theory] public void TestAddPositiveNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("+", "5", "3"); Assert.Equal("8", result); }
[Fact] public void TestAddNegativeNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("+", "-5", "-3"); Assert.Equal("-8", result); }
[Fact] public void TestAddMixedNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("+", "5", "-3"); Assert.Equal("2", result); }
[Fact] public void TestAddZero() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("+", "5", "0"); Assert.Equal("5", result); }
[Fact] public void TestAddDecimalNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("+", "2.5", "1.5"); Assert.Equal("4", result); }
[Fact] public void TestSubtractPositiveNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("-", "5", "3"); Assert.Equal("2", result); }
[Fact] public void TestSubtractNegativeNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("-", "-5", "-3"); Assert.Equal("-2", result); }
[Fact] public void TestSubtractMixedNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("-", "5", "-3"); Assert.Equal("8", result); }
[Fact] public void TestSubtractZero() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("-", "5", "0"); Assert.Equal("5", result); }
[Fact] public void TestSubtractDecimalNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("-", "2.5", "1.5"); Assert.Equal("1", result); }
[Fact] public void TestMultiplyPositiveNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("X", "5", "3"); Assert.Equal("15", result); }
[Fact] public void TestMultiplyNegativeNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("X", "-5", "-3"); Assert.Equal("15", result); }
[Fact] public void TestMultiplyByZero() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("X", "5", "0"); Assert.Equal("0", result); }
[Fact] public void TestMultiplyDecimalNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("X", "2.5", "1.5"); Assert.Equal("3.75", result); }
[Fact] public void TestDividePositiveNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "10", "2"); Assert.Equal("5", result); }
[Fact] public void TestDivideNegativeNumbers() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "-10", "-2"); Assert.Equal("5", result); }
[Fact] public void TestDivideByZeroReturnsError() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "10", "0"); Assert.Equal("E", result); }
[Fact] public void TestDivideResultIntegerPartTooLongReturnsError() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "123456789", "1", 8); Assert.Equal("E", result); }
[Fact] public void TestDivideResultWithFractionalPartFits() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "10", "3", 8); Assert.Equal("3.333333", result); }
[Fact] public void TestDivideResultWithFractionalPartNeedsTrimming() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "1", "3", 8); Assert.Equal("0.333333", result); }
[Fact] public void TestDivideResultIsIntegerNoFractionalPart() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "10", "2", 8); Assert.Equal("5", result); }
[Fact] public void TestDivideByOne() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "5", "1", 8); Assert.Equal("5", result); }
[Fact] public void TestDivideSmallDecimalResult() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("Ã·", "0.0000001", "1", 8); Assert.Equal("0", result); }
[Fact] public void TestModuloOperatorReturnsError() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("%", "10", "3"); Assert.Equal("E", result); }
[Fact] public void TestInvalidOperatorReturnsError() { Method_id_3 calculator = new Method_id_3(); string result = calculator.calculate("^", "10", "3"); Assert.Equal("E", result); }

    }
}
