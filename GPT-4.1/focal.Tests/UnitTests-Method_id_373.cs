using Xunit;

namespace focal.Tests
{
    public class Method_id_373Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptySourceNumberReturnsEmptyString() { var result = Method_id_373.ConvertWhole("", "0123456789", "01"); Assert.Equal(string.Empty, result); }
[Fact] public void TestNullSourceNumberReturnsEmptyString() { var result = Method_id_373.ConvertWhole(null, "0123456789", "01"); Assert.Equal(string.Empty, result); }
[Fact] public void TestSourceBaseLengthLessThanOrEqualToOneThrowsException() { Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("101", "0", "0123456789")); }
[Fact] public void TestDestinationBaseLengthLessThanOrEqualToOneThrowsException() { Assert.Throws<Exception>(() => Method_id_373.ConvertWhole("101", "0123456789", "9")); }
[Fact] public void TestConversionFromBase10ToBinary() { var result = Method_id_373.ConvertWhole("15", "0123456789", "01"); Assert.Equal("1111", result); }
[Fact] public void TestConversionFromBinaryToBase10() { var result = Method_id_373.ConvertWhole("1010", "01", "0123456789"); Assert.Equal("10", result); }
[Fact] public void TestConversionBase10ToBase10ReturnsInput() { var result = Method_id_373.ConvertWhole("79", "0123456789", "0123456789"); Assert.Equal("79", result); }
[Fact] public void TestConversionWhenResultZeroReturnsEmpty() { var result = Method_id_373.ConvertWhole("0", "0123456789", "01"); Assert.Equal(string.Empty, result); }
[Fact] public void TestLargeInputConversionBase16ToBase10() { var result = Method_id_373.ConvertWhole("2A3F", "0123456789ABCDEF", "0123456789"); Assert.Equal("10815", result); }

    }
}
