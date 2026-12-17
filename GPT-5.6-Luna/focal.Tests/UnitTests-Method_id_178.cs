using Xunit;

namespace focal.Tests
{
    public class Method_id_178Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestPasswordWithExactlyEnoughDigitsReturnsTrue()
{
    var password = "abc123";
    var minDigits = 3;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.True(result);
}
[Fact]
void TestPasswordWithMoreThanEnoughDigitsReturnsTrue()
{
    var password = "1a2b3c";
    var minDigits = 2;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.True(result);
}
[Fact]
void TestPasswordWithTooFewDigitsReturnsFalse()
{
    var password = "abc12";
    var minDigits = 3;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.False(result);
}
[Fact]
void TestPasswordWithNoDigitsAndPositiveMinimumReturnsFalse()
{
    var password = "abcdef";
    var minDigits = 1;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.False(result);
}
[Fact]
void TestEmptyPasswordWithZeroMinimumReturnsTrue()
{
    var password = string.Empty;
    var minDigits = 0;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.True(result);
}
[Fact]
void TestEmptyPasswordWithPositiveMinimumReturnsFalse()
{
    var password = string.Empty;
    var minDigits = 1;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.False(result);
}
[Fact]
void TestNegativeMinimumReturnsTrueWithoutDigits()
{
    var password = "letters";
    var minDigits = -1;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.True(result);
}
[Fact]
void TestUnicodeDigitCountsAsDigit()
{
    var password = "a١b";
    var minDigits = 1;

    var result = Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits);

    Assert.True(result);
}
[Fact]
void TestNullPasswordThrowsNullReferenceException()
{
    string password = null;
    var minDigits = 1;

    Assert.Throws<System.NullReferenceException>(() => Method_id_178.IsPasswordHaveEnoughDigits(password, minDigits));
}

    }
}
