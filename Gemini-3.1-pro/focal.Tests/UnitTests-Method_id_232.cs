using Xunit;

namespace focal.Tests
{
    public class Method_id_232Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("123", "Age")] [InlineData("-456", "Score")] [InlineData("0", "Count")] [InlineData("9223372036854775807", "Max")] [InlineData("-9223372036854775808", "Min")] public void IsIntegerValidIntegerReturnsEmptyString(string value, string controlName) { string result = Method_id_232.IsInteger(value, controlName); Assert.Equal(string.Empty, result); }
[Theory] [InlineData("abc", "Name")] [InlineData("12.3", "Price")] [InlineData("", "Empty")] [InlineData(null, "NullVal")] [InlineData("9223372036854775808", "Overflow")] public void IsIntegerInvalidIntegerReturnsErrorMessage(string value, string controlName) { string expectedMessage = controlName + " must be a valid integer value.\n"; string result = Method_id_232.IsInteger(value, controlName); Assert.Equal(expectedMessage, result); }
[Fact] public void IsIntegerNullControlNameReturnsErrorMessageWithoutControlName() { string expectedMessage = " must be a valid integer value.\n"; string result = Method_id_232.IsInteger("abc", null); Assert.Equal(expectedMessage, result); }

    }
}
