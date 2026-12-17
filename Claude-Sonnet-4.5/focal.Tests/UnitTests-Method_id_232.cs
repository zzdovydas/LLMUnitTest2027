using Xunit;

namespace focal.Tests
{
    public class Method_id_232Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValidIntegerReturnsEmptyString() { string strTestValue = "123"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] internal void TestValidNegativeIntegerReturnsEmptyString() { string strTestValue = "-456"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] internal void TestValidZeroReturnsEmptyString() { string strTestValue = "0"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] internal void TestValidMaxInt64ReturnsEmptyString() { string strTestValue = "9223372036854775807"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] internal void TestValidMinInt64ReturnsEmptyString() { string strTestValue = "-9223372036854775808"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] internal void TestInvalidDecimalReturnsErrorMessage() { string strTestValue = "123.45"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidAlphabeticStringReturnsErrorMessage() { string strTestValue = "abc"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidEmptyStringReturnsErrorMessage() { string strTestValue = ""; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidWhitespaceReturnsErrorMessage() { string strTestValue = "   "; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidNullStringReturnsErrorMessage() { string strTestValue = null; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidMixedAlphanumericReturnsErrorMessage() { string strTestValue = "123abc"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidOverflowReturnsErrorMessage() { string strTestValue = "9223372036854775808"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestInvalidUnderflowReturnsErrorMessage() { string strTestValue = "-9223372036854775809"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestValidIntegerWithLeadingZeroReturnsEmptyString() { string strTestValue = "00123"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] internal void TestInvalidSpecialCharactersReturnsErrorMessage() { string strTestValue = "@#$%"; string strControlName = "TestControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("TestControl must be a valid integer value.\n", result); }
[Fact] internal void TestCustomControlNameInErrorMessage() { string strTestValue = "invalid"; string strControlName = "MyCustomControl"; string result = Method_id_232.IsInteger(strTestValue, strControlName); Assert.Equal("MyCustomControl must be a valid integer value.\n", result); }

    }
}
