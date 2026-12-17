using Xunit;

namespace focal.Tests
{
    public class Method_id_176Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyPasswordWithinZeroBoundsReturnsTrue()
{
    var password = string.Empty;
    var minChars = 0;
    var maxChars = 0;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.True(result);
}
[Fact]
void TestPasswordAtMinimumLengthReturnsTrue()
{
    var password = "abc";
    var minChars = 3;
    var maxChars = 8;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.True(result);
}
[Fact]
void TestPasswordAtMaximumLengthReturnsTrue()
{
    var password = "abc";
    var minChars = 0;
    var maxChars = 3;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.True(result);
}
[Fact]
void TestPasswordShorterThanMinimumReturnsFalse()
{
    var password = "ab";
    var minChars = 3;
    var maxChars = 5;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.False(result);
}
[Fact]
void TestPasswordLongerThanMaximumReturnsFalse()
{
    var password = "abcdef";
    var minChars = 0;
    var maxChars = 5;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.False(result);
}
[Fact]
void TestNegativeMaximumReturnsFalse()
{
    var password = string.Empty;
    var minChars = 0;
    var maxChars = -1;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.False(result);
}
[Fact]
void TestNegativeMinimumWithValidMaximumReturnsTrue()
{
    var password = "abc";
    var minChars = -1;
    var maxChars = 3;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.True(result);
}
[Fact]
void TestMinimumGreaterThanMaximumReturnsFalse()
{
    var password = "abc";
    var minChars = 5;
    var maxChars = 2;
    var result = Method_id_176.IsPasswordInCorrectBounds(password, minChars, maxChars);
    Assert.False(result);
}
[Fact]
void TestNullPasswordThrowsNullReferenceException()
{
    var password = (string)null;
    System.Action act = () => Method_id_176.IsPasswordInCorrectBounds(password, 0, 1);
    Assert.Throws<System.NullReferenceException>(act);
}

    }
}
