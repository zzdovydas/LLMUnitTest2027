using Xunit;

namespace focal.Tests
{
    public class Method_id_2Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("√", "49", 8, "7.0000000")] [InlineData("√", "2", 8, "1.4142136")] public void TestSquareRootWithDefaultMaxOutputSize(string operate, string operand, int maxOutputSize, string expected) { var instance = new Method_id_2(); var result = instance.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal(expected, result); }
[Theory] [InlineData("1/x", "2", 8, "0.5000000")] [InlineData("1/x", "4", 8, "0.2500000")] public void TestInverseWithDefaultMaxOutputSize(string operate, string operand, int maxOutputSize, string expected) { var instance = new Method_id_2(); var result = instance.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal(expected, result); }
[Fact] public void TestZeroInverseReturnsE() { var instance = new Method_id_2(); var result = instance.unaryCalculate("1/x", "0", 8); Assert.Equal("E", result); }
[Fact] public void TestUnknownOperatorReturnsE() { var instance = new Method_id_2(); var result = instance.unaryCalculate("unknown", "10", 8); Assert.Equal("E", result); }
[Fact] public void TestSquareRootIntegerOverflowReturnsE() { var instance = new Method_id_2(); string operand = new string('9', 20); var result = instance.unaryCalculate("√", operand, 2); Assert.Equal("E", result); }
[Fact] public void TestInverseIntegerOverflowReturnsE() { var instance = new Method_id_2(); string operand = "0.00000000000000000001"; var result = instance.unaryCalculate("1/x", operand, 2); Assert.Equal("E", result); }
[Fact] public void TestSquareRootWithSmallerMaxOutputSizeLimitsFraction() { var instance = new Method_id_2(); var result = instance.unaryCalculate("√", "2", 4); Assert.Equal("1.41", result); }
[Fact] public void TestInverseWithSmallerMaxOutputSizeLimitsFraction() { var instance = new Method_id_2(); var result = instance.unaryCalculate("1/x", "3", 4); Assert.Equal("0.33", result); }
[Fact] public void TestSquareRootNegativeNumberReturnsE() { var instance = new Method_id_2(); Assert.Throws<FormatException>(() => instance.unaryCalculate("√", "-1", 8)); }

    }
}
