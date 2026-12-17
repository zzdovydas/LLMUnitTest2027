using Xunit;

namespace focal.Tests
{
    public class Method_id_234Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueWithinRangeReturnsEmptyString() { var result = Method_id_234.IsWithinRange("10", "Amount", 5, 20); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueBelowRangeReturnsMessage() { var result = Method_id_234.IsWithinRange("1", "Amount", 5, 20); Assert.Equal("Amount must be between 5 and 20 per order.\n", result); }
[Fact] public void TestValueAboveRangeReturnsMessage() { var result = Method_id_234.IsWithinRange("25", "Amount", 5, 20); Assert.Equal("Amount must be between 5 and 20 per order.\n", result); }
[Fact] public void TestValueAtMinReturnsEmptyString() { var result = Method_id_234.IsWithinRange("5", "Amount", 5, 20); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueAtMaxReturnsEmptyString() { var result = Method_id_234.IsWithinRange("20", "Amount", 5, 20); Assert.Equal(string.Empty, result); }
[Fact] public void TestInvalidStringThrowsFormatException() { Assert.Throws<FormatException>(() => Method_id_234.IsWithinRange("notANumber", "Amount", 5, 20)); }
[Fact] public void TestNegativeNumbersWithinRangeReturnsEmptyString() { var result = Method_id_234.IsWithinRange("-5", "Amount", -10, 0); Assert.Equal(string.Empty, result); }
[Fact] public void TestNegativeNumbersBelowRangeReturnsMessage() { var result = Method_id_234.IsWithinRange("-15", "Amount", -10, 0); Assert.Equal("Amount must be between -10 and 0 per order.\n", result); }

    }
}
