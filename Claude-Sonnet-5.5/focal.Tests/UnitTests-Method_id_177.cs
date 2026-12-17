using Xunit;

namespace focal.Tests
{
    public class Method_id_177Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string password = ""; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestOnlyLettersReturnsTrue() { string password = "abcXYZ"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestOnlyDigitsReturnsTrue() { string password = "1234567890"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Fact] public void TestLettersAndDigitsReturnsTrue() { string password = "Pass123word"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }
[Theory] [InlineData("pass word")] [InlineData("pass!")] [InlineData("!pass")] [InlineData("pa_ss")] [InlineData(" ")] [InlineData("abc\n123")] public void TestSpecialCharactersReturnsFalse(string password) { bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.False(result); }
[Fact] public void TestNullPasswordThrowsNullReferenceException() { string password = null; Assert.Throws<NullReferenceException>(() => Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password)); }
[Fact] public void TestUnicodeLettersReturnsTrue() { string password = "ñÜ日本語1"; bool result = Method_id_177.IsPasswordConsistOfOnlyLettersAndDigits(password); Assert.True(result); }

    }
}
