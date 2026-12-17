using Xunit;

namespace focal.Tests
{
    public class Method_id_372Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmpty() { string result = Method_id_372.ConvertFraction("", "01", "01", 10); Assert.Equal(string.Empty, result); }
[Fact] internal void TestNullStringReturnsEmpty() { string result = Method_id_372.ConvertFraction(null, "01", "01", 10); Assert.Equal(string.Empty, result); }
[Fact] internal void TestSourceBaseLengthOneThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_372.ConvertFraction("1", "0", "01", 10)); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] internal void TestDestinationBaseLengthOneThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_372.ConvertFraction("1", "01", "0", 10)); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] internal void TestBinaryToDecimalFractionConversion() { string result = Method_id_372.ConvertFraction("1", "01", "0123456789", 10); Assert.Equal("5", result); }
[Fact] internal void TestDecimalToBinaryFractionConversion() { string result = Method_id_372.ConvertFraction("5", "0123456789", "01", 10); Assert.Equal("1", result); }
[Fact] internal void TestMaxPrecisionZeroReturnsEmpty() { string result = Method_id_372.ConvertFraction("1", "01", "01", 0); Assert.Equal(string.Empty, result); }
[Fact] internal void TestMaxPrecisionLimitsOutput() { string result = Method_id_372.ConvertFraction("1", "01", "0123456789", 1); Assert.Equal("5", result); }
[Fact] internal void TestMultipleDigitsFractionConversion() { string result = Method_id_372.ConvertFraction("11", "01", "0123456789", 10); Assert.Equal("75", result); }
[Fact] internal void TestHexadecimalToDecimalFraction() { string result = Method_id_372.ConvertFraction("8", "0123456789ABCDEF", "0123456789", 10); Assert.Equal("5", result); }
[Fact] internal void TestBase10Result0ReturnsEmpty() { string result = Method_id_372.ConvertFraction("0", "01", "01", 10); Assert.Equal(string.Empty, result); }
[Fact] internal void TestBase10Result0WithMultipleZerosReturnsEmpty() { string result = Method_id_372.ConvertFraction("000", "01", "01", 10); Assert.Equal(string.Empty, result); }
[Fact] internal void TestLargePrecisionValue() { string result = Method_id_372.ConvertFraction("1", "01", "01", 100); Assert.Equal("1", result); }
[Fact] internal void TestOctalToDecimalFraction() { string result = Method_id_372.ConvertFraction("4", "01234567", "0123456789", 10); Assert.Equal("5", result); }
[Fact] internal void TestRepeatingFractionWithMaxPrecision() { string result = Method_id_372.ConvertFraction("01", "01", "0123456789", 5); Assert.Equal("33333", result); }

    }
}
