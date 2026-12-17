using Xunit;

namespace focal.Tests
{
    public class Method_id_88Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDoubleWithDecimalAndSufficientPrecision() { double number = 123.456; int precision = 2; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("123.45", result); }
[Fact] public void TestDoubleWithDecimalAndZeroPrecision() { double number = 123.456; int precision = 0; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("123.", result); }
[Fact] public void TestDoubleWithDecimalAndHighPrecisionPadsZeros() { double number = 123.4; int precision = 5; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("123.40000", result); }
[Fact] public void TestDoubleWithoutDecimalNoChanges() { double number = 123; int precision = 3; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("123", result); }
[Fact] public void TestNegativeDoubleWithDecimal() { double number = -45.678; int precision = 2; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("-45.67", result); }
[Fact] public void TestZeroWithPrecision() { double number = 0.0; int precision = 3; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("0", result); }
[Fact] public void TestSmallDoubleWithPrecision() { double number = 0.123; int precision = 2; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("0.12", result); }
[Fact] public void TestDoubleWithPrecisionExceedingDecimalPlaces() { double number = 5.6; int precision = 10; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("5.6000000000", result); }
[Fact] public void TestLargeDoubleWithPrecision() { double number = 9999999.99; int precision = 1; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("9999999.9", result); }
[Fact] public void TestNegativeZeroWithPrecision() { double number = -0.0; int precision = 2; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("0", result); }
[Fact] public void TestDoubleWithCommaAsDecimalSeparator() { double number = 1.5; int precision = 1; string original = number.ToString(); string result = Method_id_88.doubleToString(number, precision); if (original.Contains(',')) { Assert.Contains(",", result); } else { Assert.Contains(".", result); } }
[Fact] public void TestVerySmallDouble() { double number = 0.00001; int precision = 3; string result = Method_id_88.doubleToString(number, precision); Assert.Contains(".", result); }
[Fact] public void TestIntegerDoubleWithZeroPrecision() { double number = 100; int precision = 0; string result = Method_id_88.doubleToString(number, precision); Assert.Equal("100", result); }

    }
}
