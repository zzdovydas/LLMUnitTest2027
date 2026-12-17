using Xunit;

namespace focal.Tests
{
    public class Method_id_373Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSourceReturnsEmpty() { var result = Method_id_373.ConvertWhole(null, "01", "0123456789"); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptySourceReturnsEmpty() { var result = Method_id_373.ConvertWhole("", "01", "0123456789"); Assert.Equal(string.Empty, result); }
[Fact] public void TestInvalidSourceBaseThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("1", "0", "0123456789")); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] public void TestEmptySourceBaseCharsThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("1", "", "0123456789")); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] public void TestInvalidDestinationBaseThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("1", "01", "0")); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] public void TestBinaryToDecimal() { var result = Method_id_373.ConvertWhole("1010", "01", "0123456789"); Assert.Equal("10", result); }
[Fact] public void TestDecimalToBinary() { var result = Method_id_373.ConvertWhole("10", "0123456789", "01"); Assert.Equal("1010", result); }
[Fact] public void TestDecimalToHex() { var result = Method_id_373.ConvertWhole("255", "0123456789", "0123456789ABCDEF"); Assert.Equal("FF", result); }
[Fact] public void TestZeroValueReturnsEmpty() { var result = Method_id_373.ConvertWhole("0", "01", "0123456789"); Assert.Equal(string.Empty, result); }
[Fact] public void TestSingleDigitConversion() { var result = Method_id_373.ConvertWhole("1", "01", "0123456789"); Assert.Equal("1", result); }

    }
}
