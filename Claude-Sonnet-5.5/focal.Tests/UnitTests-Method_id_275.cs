using Xunit;

namespace focal.Tests
{
    public class Method_id_275Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Fact] public void TestAllDigitsReturnsTrue() { string input = "1234567890"; bool result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Theory] [InlineData("12a34")] [InlineData("abc")] [InlineData("12 34")] [InlineData("-123")] [InlineData("1.5")] public void TestNonDigitCharactersReturnsFalse(string input) { bool result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] public void TestCharacterBelowZeroReturnsFalse() { string input = "/"; bool result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] public void TestCharacterAboveNineReturnsFalse() { string input = ":"; bool result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Theory] [InlineData("0")] [InlineData("9")] public void TestBoundaryDigitsReturnsTrue(string input) { bool result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_275.chechIfNumber(input)); }

    }
}
