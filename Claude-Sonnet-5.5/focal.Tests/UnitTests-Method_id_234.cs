using Xunit;

namespace focal.Tests
{
    public class Method_id_234Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueWithinRangeReturnsEmptyString() { string result = Method_id_234.IsWithinRange("5", "Quantity", 1m, 10m); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMinReturnsEmptyString() { string result = Method_id_234.IsWithinRange("1", "Quantity", 1m, 10m); Assert.Equal("", result); }
[Fact] public void TestValueEqualToMaxReturnsEmptyString() { string result = Method_id_234.IsWithinRange("10", "Quantity", 1m, 10m); Assert.Equal("", result); }
[Fact] public void TestValueBelowMinReturnsMessage() { string result = Method_id_234.IsWithinRange("0", "Quantity", 1m, 10m); Assert.Equal("Quantity must be between " + 1m + " and " + 10m + " per order.\n", result); }
[Fact] public void TestValueAboveMaxReturnsMessage() { string result = Method_id_234.IsWithinRange("11", "Quantity", 1m, 10m); Assert.Equal("Quantity must be between " + 1m + " and " + 10m + " per order.\n", result); }
[Fact] public void TestInvalidFormatThrowsFormatException() { Assert.Throws<FormatException>(() => Method_id_234.IsWithinRange("abc", "Quantity", 1m, 10m)); }
[Fact] public void TestNullValueWithinRangeReturnsMessageWhenZeroOutsideRange() { string result = Method_id_234.IsWithinRange(null, "Quantity", 1m, 10m); Assert.Equal("Quantity must be between " + 1m + " and " + 10m + " per order.\n", result); }
[Fact] public void TestNullValueWithinRangeReturnsEmptyWhenZeroInsideRange() { string result = Method_id_234.IsWithinRange(null, "Quantity", -1m, 10m); Assert.Equal("", result); }
[Fact] public void TestOverflowValueThrowsOverflowException() { Assert.Throws<OverflowException>(() => Method_id_234.IsWithinRange("99999999999999999999999999999999999", "Quantity", 1m, 10m)); }

    }
}
