using Xunit;

namespace focal.Tests
{
    public class Method_id_232Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsIntegerValidPositiveIntegerReturnsEmptyString() { string strTestValue = "123"; string strControlName = "Age"; string expected = ""; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerValidNegativeIntegerReturnsEmptyString() { string strTestValue = "-456"; string strControlName = "Temperature"; string expected = ""; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerValidZeroReturnsEmptyString() { string strTestValue = "0"; string strControlName = "Count"; string expected = ""; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerInvalidNonNumericStringReturnsErrorMessage() { string strTestValue = "abc"; string strControlName = "InputField"; string expected = "InputField must be a valid integer value.\n"; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerInvalidDecimalStringReturnsErrorMessage() { string strTestValue = "1.23"; string strControlName = "Value"; string expected = "Value must be a valid integer value.\n"; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerEmptyStringReturnsErrorMessage() { string strTestValue = ""; string strControlName = "Field"; string expected = "Field must be a valid integer value.\n"; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerNullStringReturnsErrorMessage() { string strTestValue = null; string strControlName = "Item"; string expected = "Item must be a valid integer value.\n"; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerStringTooLargeForInt64ReturnsErrorMessage() { string strTestValue = "9223372036854775808"; string strControlName = "LargeNumber"; string expected = "LargeNumber must be a valid integer value.\n"; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }
[Fact] public void IsIntegerStringTooSmallForInt64ReturnsErrorMessage() { string strTestValue = "-9223372036854775809"; string strControlName = "SmallNumber"; string expected = "SmallNumber must be a valid integer value.\n"; string actual = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal(expected, actual); }

    }
}
