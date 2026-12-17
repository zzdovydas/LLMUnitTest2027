using Xunit;

namespace focal.Tests
{
    public class Method_id_233Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValidDecimalReturnsEmptyString() { string result = Method_id_233.IsDecimal("123.45", "TestControl"); Assert.Equal("", result); }
[Fact] internal void TestValidIntegerReturnsEmptyString() { string result = Method_id_233.IsDecimal("100", "TestControl"); Assert.Equal("", result); }
[Fact] internal void TestValidNegativeDecimalReturnsEmptyString() { string result = Method_id_233.IsDecimal("-456.78", "TestControl"); Assert.Equal("", result); }
[Fact] internal void TestValidZeroReturnsEmptyString() { string result = Method_id_233.IsDecimal("0", "TestControl"); Assert.Equal("", result); }
[Fact] internal void TestInvalidStringReturnsErrorMessage() { string result = Method_id_233.IsDecimal("abc", "TestControl"); Assert.Equal("TestControl must be a valid decimal value.\n", result); }
[Fact] internal void TestEmptyStringReturnsErrorMessage() { string result = Method_id_233.IsDecimal("", "TestControl"); Assert.Equal("TestControl must be a valid decimal value.\n", result); }
[Fact] internal void TestNullStringReturnsErrorMessage() { string result = Method_id_233.IsDecimal(null, "TestControl"); Assert.Equal("TestControl must be a valid decimal value.\n", result); }
[Fact] internal void TestWhitespaceReturnsErrorMessage() { string result = Method_id_233.IsDecimal("   ", "TestControl"); Assert.Equal("TestControl must be a valid decimal value.\n", result); }
[Fact] internal void TestSpecialCharactersReturnsErrorMessage() { string result = Method_id_233.IsDecimal("#$%", "TestControl"); Assert.Equal("TestControl must be a valid decimal value.\n", result); }
[Fact] internal void TestAlphanumericReturnsErrorMessage() { string result = Method_id_233.IsDecimal("123abc", "TestControl"); Assert.Equal("TestControl must be a valid decimal value.\n", result); }
[Fact] internal void TestControlNameInErrorMessage() { string result = Method_id_233.IsDecimal("invalid", "MyField"); Assert.Equal("MyField must be a valid decimal value.\n", result); }
[Fact] internal void TestDecimalWithLeadingZeroReturnsEmptyString() { string result = Method_id_233.IsDecimal("0.5", "TestControl"); Assert.Equal("", result); }
[Fact] internal void TestVeryLargeDecimalReturnsEmptyString() { string result = Method_id_233.IsDecimal("79228162514264337593543950335", "TestControl"); Assert.Equal("", result); }
[Fact] internal void TestVerySmallDecimalReturnsEmptyString() { string result = Method_id_233.IsDecimal("-79228162514264337593543950335", "TestControl"); Assert.Equal("", result); }

    }
}
