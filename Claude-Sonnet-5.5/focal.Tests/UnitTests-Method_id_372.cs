using Xunit;

namespace focal.Tests
{
    public class Method_id_372Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSourceNumberReturnsEmpty() { var result = Method_id_372.ConvertFraction(null, "01", "0123456789", 10); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptySourceNumberReturnsEmpty() { var result = Method_id_372.ConvertFraction("", "01", "0123456789", 10); Assert.Equal(string.Empty, result); }
[Fact] public void TestInvalidSourceBaseThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_372.ConvertFraction("1", "0", "0123456789", 10)); Assert.Equal("Invalid source base length.", ex.Message); }
[Fact] public void TestInvalidDestinationBaseThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_372.ConvertFraction("1", "01", "0", 10)); Assert.Equal("Invalid destination base length.", ex.Message); }
[Fact] public void TestBinaryOneToDecimalReturnsFive() { var result = Method_id_372.ConvertFraction("1", "01", "0123456789", 10); Assert.Equal("5", result); }
[Fact] public void TestBinaryZeroOneToDecimalReturnsTwentyFive() { var result = Method_id_372.ConvertFraction("01", "01", "0123456789", 10); Assert.Equal("25", result); }
[Fact] public void TestMaxPrecisionLimitsOutputLength() { var result = Method_id_372.ConvertFraction("1", "012", "0123456789", 3); Assert.Equal("333", result); }
[Fact] public void TestZeroMaxPrecisionReturnsEmpty() { var result = Method_id_372.ConvertFraction("1", "01", "0123456789", 0); Assert.Equal(string.Empty, result); }
[Fact] public void TestZeroFractionReturnsEmpty() { var result = Method_id_372.ConvertFraction("0", "01", "0123456789", 10); Assert.Equal(string.Empty, result); }
[Fact] public void TestDecimalFiveToBinaryReturnsOne() { var result = Method_id_372.ConvertFraction("5", "0123456789", "01", 10); Assert.Equal("1", result); }

    }
}
