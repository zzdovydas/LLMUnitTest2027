using Xunit;

namespace focal.Tests
{
    public class Method_id_233Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidDecimalReturnsEmptyString() { string result = Method_id_233.IsDecimal("123.45", "Price"); Assert.Equal("", result); }
[Fact] public void TestInvalidDecimalReturnsErrorMessage() { string result = Method_id_233.IsDecimal("abc", "Price"); Assert.Equal("Price must be a valid decimal value.\n", result); }
[Fact] public void TestNullInputReturnsErrorMessage() { string result = Method_id_233.IsDecimal(null, "Amount"); Assert.Equal("Amount must be a valid decimal value.\n", result); }
[Fact] public void TestEmptyStringReturnsErrorMessage() { string result = Method_id_233.IsDecimal("", "Amount"); Assert.Equal("Amount must be a valid decimal value.\n", result); }
[Theory] [InlineData("0")] [InlineData("-15.75")] [InlineData("1000")] [InlineData(" 42 ")] public void TestVariousValidDecimalsReturnEmptyString(string input) { string result = Method_id_233.IsDecimal(input, "Value"); Assert.Equal(string.Empty, result); }

    }
}
