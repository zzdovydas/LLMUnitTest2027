using Xunit;

namespace focal.Tests
{
    public class Method_id_232Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidIntegerReturnsEmptyString() { string result = Method_id_232.IsInteger("123", "Age"); Assert.Equal("", result); }
[Fact] public void TestNegativeIntegerReturnsEmptyString() { string result = Method_id_232.IsInteger("-456", "Value"); Assert.Equal("", result); }
[Theory] [InlineData("abc")] [InlineData("12.5")] [InlineData("")] [InlineData(" ")] [InlineData("9223372036854775808")] public void TestInvalidIntegerReturnsMessage(string input) { string result = Method_id_232.IsInteger(input, "Field"); Assert.Equal("Field must be a valid integer value.\n", result); }
[Fact] public void TestNullInputReturnsMessage() { string result = Method_id_232.IsInteger(null, "Control"); Assert.Equal("Control must be a valid integer value.\n", result); }
[Fact] public void TestInt64BoundaryValuesReturnEmptyString() { Assert.Equal("", Method_id_232.IsInteger("9223372036854775807", "Max")); Assert.Equal("", Method_id_232.IsInteger("-9223372036854775808", "Min")); }

    }
}
