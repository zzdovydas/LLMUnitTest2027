using Xunit;

namespace focal.Tests
{
    public class Method_id_178Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("pass123word", 3, true)] [InlineData("pass123word", 4, false)] [InlineData("password", 0, true)] [InlineData("password", 1, false)] [InlineData("12345", 5, true)] [InlineData("", 1, false)] [InlineData("", 0, true)] [InlineData("a1b2", 2, true)] public void TestIsPasswordHaveEnoughDigitsReturnsExpectedResult(string password, int minDigits, bool expected) { bool result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits); Assert.Equal(expected, result); }
[Fact] public void TestIsPasswordHaveEnoughDigitsNullPasswordThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_178.IsPasswordHaveEnoughDigits(null, 1)); }

    }
}
