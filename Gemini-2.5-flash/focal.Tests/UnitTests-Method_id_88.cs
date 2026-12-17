using Xunit;

namespace focal.Tests
{
    public class Method_id_88Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberWithoutDecimalToString() { string result = Method_id_88.doubleToString(123.0, 5); Assert.Equal("123", result); }
[Fact] public void TestPositiveNumberWithDecimalAndSufficientDigits() { string result = Method_id_88.doubleToString(123.456, 2); Assert.Equal("123.45", result); }
[Fact] public void TestPositiveNumberWithDecimalAndInsufficientDigitsPaddingNeeded() { string result = Method_id_88.doubleToString(123.4, 3); Assert.Equal("123.400", result); }
[Fact] public void TestPositiveNumberWithDecimalAndPrecisionZero() { string result = Method_id_88.doubleToString(123.456, 0); Assert.Equal("123.", result); }
[Fact] public void TestZeroValueWithDecimalAndPrecision() { string result = Method_id_88.doubleToString(0.1, 2); Assert.Equal("0.10", result); }
[Fact] public void TestZeroValueNoDecimal() { string result = Method_id_88.doubleToString(0.0, 2); Assert.Equal("0", result); }
[Fact] public void TestNegativeNumberWithDecimalAndSufficientDigits() { string result = Method_id_88.doubleToString(-123.456, 2); Assert.Equal("-123.45", result); }
[Fact] public void TestNegativeNumberWithDecimalAndInsufficientDigitsPaddingNeeded() { string result = Method_id_88.doubleToString(-123.4, 3); Assert.Equal("-123.400", result); }
[Fact] public void TestLargePrecisionBeyondToStringLength() { string result = Method_id_88.doubleToString(1.23, 10); Assert.Equal("1.2300000000", result); }
[Fact] public void TestNumberWithPrecisionEqualToDigitsAfterDecimal() { string result = Method_id_88.doubleToString(1.23, 2); Assert.Equal("1.23", result); }
[Fact] public void TestVerySmallNumberPrecisionOne() { string result = Method_id_88.doubleToString(0.0001, 1); Assert.Equal("0.0", result); }
[Fact] public void TestLargeNumberWithDecimal() { string result = Method_id_88.doubleToString(123456789.123456789, 5); Assert.Equal("123456789.12345", result); }

    }
}
