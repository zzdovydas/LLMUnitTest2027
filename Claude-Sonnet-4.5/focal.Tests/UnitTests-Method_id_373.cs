using Xunit;

namespace focal.Tests
{
    public class Method_id_373Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmpty() { var result = Method_id_373.ConvertWhole("", "0123456789", "0123456789ABCDEF"); Assert.Equal("", result); }
[Fact] internal void TestNullStringReturnsEmpty() { var result = Method_id_373.ConvertWhole(null, "0123456789", "0123456789ABCDEF"); Assert.Equal("", result); }
[Fact] internal void TestSourceBaseLengthOneThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("5", "0", "0123456789ABCDEF")); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] internal void TestDestinationBaseLengthOneThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("5", "0123456789", "0")); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] internal void TestSourceBaseLengthZeroThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("5", "", "0123456789ABCDEF")); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] internal void TestDestinationBaseLengthZeroThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("5", "0123456789", "")); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] internal void TestDecimalToBinaryConversion() { var result = Method_id_373.ConvertWhole("10", "0123456789", "01"); Assert.Equal("1010", result); }
[Fact] internal void TestBinaryToDecimalConversion() { var result = Method_id_373.ConvertWhole("1010", "01", "0123456789"); Assert.Equal("10", result); }
[Fact] internal void TestDecimalToHexConversion() { var result = Method_id_373.ConvertWhole("255", "0123456789", "0123456789ABCDEF"); Assert.Equal("FF", result); }
[Fact] internal void TestHexToDecimalConversion() { var result = Method_id_373.ConvertWhole("FF", "0123456789ABCDEF", "0123456789"); Assert.Equal("255", result); }
[Fact] internal void TestBinaryToHexConversion() { var result = Method_id_373.ConvertWhole("11111111", "01", "0123456789ABCDEF"); Assert.Equal("FF", result); }
[Fact] internal void TestZeroConversion() { var result = Method_id_373.ConvertWhole("0", "0123456789", "0123456789ABCDEF"); Assert.Equal("", result); }
[Fact] internal void TestSingleDigitConversion() { var result = Method_id_373.ConvertWhole("5", "0123456789", "01"); Assert.Equal("101", result); }
[Fact] internal void TestLargeNumberConversion() { var result = Method_id_373.ConvertWhole("1000", "0123456789", "0123456789ABCDEF"); Assert.Equal("3E8", result); }
[Fact] internal void TestBase36ToBase10Conversion() { var result = Method_id_373.ConvertWhole("Z", "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ", "0123456789"); Assert.Equal("35", result); }
[Fact] internal void TestBase10ToBase36Conversion() { var result = Method_id_373.ConvertWhole("35", "0123456789", "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"); Assert.Equal("Z", result); }
[Fact] internal void TestMultipleDigitsInSourceNumber() { var result = Method_id_373.ConvertWhole("123", "0123456789", "01"); Assert.Equal("1111011", result); }
[Fact] internal void TestConversionWithSameBasesDecimal() { var result = Method_id_373.ConvertWhole("123", "0123456789", "0123456789"); Assert.Equal("123", result); }
[Fact] internal void TestOctalToDecimalConversion() { var result = Method_id_373.ConvertWhole("17", "01234567", "0123456789"); Assert.Equal("15", result); }
[Fact] internal void TestDecimalToOctalConversion() { var result = Method_id_373.ConvertWhole("15", "0123456789", "01234567"); Assert.Equal("17", result); }

    }
}
