using Xunit;

namespace focal.Tests
{
    public class Method_id_232Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsIntegerWithValidIntegerReturnsEmptyString() { string input = "123456"; string controlName = "Age"; var result = Method_id_232.IsInteger(input, controlName); Assert.Equal("", result); }
[Fact] public void IsIntegerWithInvalidIntegerReturnsErrorMessage() { string input = "abc"; string controlName = "NumberField"; var result = Method_id_232.IsInteger(input, controlName); Assert.Equal("NumberField must be a valid integer value.\n", result); }
[Fact] public void IsIntegerWithEmptyStringReturnsErrorMessage() { string input = ""; string controlName = "Field"; var result = Method_id_232.IsInteger(input, controlName); Assert.Equal("Field must be a valid integer value.\n", result); }
[Fact] public void IsIntegerWithVeryLargeIntegerReturnsEmptyString() { string input = "9223372036854775807"; string controlName = "BigInt"; var result = Method_id_232.IsInteger(input, controlName); Assert.Equal("", result); }
[Fact] public void IsIntegerWithOverflowValueReturnsErrorMessage() { string input = "9223372036854775808"; string controlName = "Overflow"; var result = Method_id_232.IsInteger(input, controlName); Assert.Equal("Overflow must be a valid integer value.\n", result); }
[Fact] public void IsIntegerWithNegativeIntegerReturnsEmptyString() { string input = "-123"; string controlName = "TestControl"; var result = Method_id_232.IsInteger(input, controlName); Assert.Equal("", result); }

    }
}
