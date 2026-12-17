using Xunit;

namespace focal.Tests
{
    public class Method_id_234Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueWithinRangeReturnsEmptyMessage() { var result = Method_id_234.IsWithinRange("5", "Amount", 1m, 10m); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueEqualToMinimumReturnsEmptyMessage() { var result = Method_id_234.IsWithinRange("1", "Amount", 1m, 10m); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueEqualToMaximumReturnsEmptyMessage() { var result = Method_id_234.IsWithinRange("10", "Amount", 1m, 10m); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueBelowMinimumReturnsRangeMessage() { var result = Method_id_234.IsWithinRange("0", "Amount", 1m, 10m); Assert.Equal("Amount must be between 1 and 10 per order.\n", result); }
[Fact] public void TestValueAboveMaximumReturnsRangeMessage() { var result = Method_id_234.IsWithinRange("11", "Amount", 1m, 10m); Assert.Equal("Amount must be between 1 and 10 per order.\n", result); }
[Fact] public void TestInvalidValueThrowsFormatException() { Assert.Throws<FormatException>(() => Method_id_234.IsWithinRange("not-a-number", "Amount", 1m, 10m)); }

    }
}
