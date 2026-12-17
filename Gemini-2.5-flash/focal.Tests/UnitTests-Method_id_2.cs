using Xunit;

namespace focal.Tests
{
    public class Method_id_2Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestInvalidOperatorReturnsE() { Method_id_2 sut = new Method_id_2(); string operate = "+"; string operand = "5"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("E", actual); }
[Fact] void TestSquareRootPositiveIntegerResult() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "4"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("2.000000", actual); }
[Fact] void TestSquareRootPositiveDecimalResultFits() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "2"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("1.414214", actual); }
[Fact] void TestSquareRootPositiveDecimalResultTrims() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "3"; int maxOutputSize = 5; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("1.732", actual); }
[Fact] void TestSquareRootOperandZeroReturnsFormattedZero() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "0"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("0.000000", actual); }
[Fact] void TestSquareRootOperandOneReturnsFormattedOne() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "1"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("1.000000", actual); }
[Fact] void TestSquareRootLargeIntegerPartExceedsMaxOutputSizeReturnsE() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "100000000000000"; int maxOutputSize = 7; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("E", actual); }
[Fact] void TestSquareRootOperandNegativeThrowsFormatException() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "-4"; int maxOutputSize = 8; Assert.Throws<FormatException>(() => sut.unaryCalculate(operate, operand, maxOutputSize)); }
[Fact] void TestSquareRootResultIntegerPartEqualsMaxOutputSizeThrowsFormatException() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "100"; int maxOutputSize = 2; Assert.Throws<FormatException>(() => sut.unaryCalculate(operate, operand, maxOutputSize)); }
[Fact] void TestReciprocalOperandZeroReturnsE() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "0"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("E", actual); }
[Fact] void TestReciprocalPositiveIntegerNoDecimal() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "1"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("1.000000", actual); }
[Fact] void TestReciprocalPositiveIntegerWithDecimalFits() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "2"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("0.500000", actual); }
[Fact] void TestReciprocalPositiveIntegerWithDecimalTrims() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "3"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("0.333333", actual); }
[Fact] void TestReciprocalNegativeIntegerWithDecimal() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "-2"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("-0.50000", actual); }
[Fact] void TestReciprocalSmallPositiveNumberLargeIntegerPartExceedsMaxOutputSizeReturnsE() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "0.00000001"; int maxOutputSize = 8; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("E", actual); }
[Fact] void TestReciprocalResultIntegerPartEqualsMaxOutputSizeThrowsFormatException() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "0.1"; int maxOutputSize = 2; Assert.Throws<FormatException>(() => sut.unaryCalculate(operate, operand, maxOutputSize)); }
[Fact] void TestSquareRootResultRoundsWithN0Format() { Method_id_2 sut = new Method_id_2(); string operate = "âˆš"; string operand = "1000"; int maxOutputSize = 3; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("32", actual); }
[Fact] void TestReciprocalResultRoundsWithN0Format() { Method_id_2 sut = new Method_id_2(); string operate = "1/x"; string operand = "0.05"; int maxOutputSize = 3; string actual = sut.unaryCalculate(operate, operand, maxOutputSize); Assert.Equal("20", actual); }

    }
}
