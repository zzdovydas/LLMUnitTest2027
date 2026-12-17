using Xunit;

namespace focal.Tests
{
    public class Method_id_54Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestValidPalindromeOddLengthReturnsTrue()
{
    string input = "racecar";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void TestValidPalindromeEvenLengthReturnsTrue()
{
    string input = "abba";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void TestInvalidPalindromeReturnsFalse()
{
    string input = "hello";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.False(result);
}
[Fact]
public void TestEmptyStringReturnsTrue()
{
    string input = "";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void TestSingleCharacterReturnsTrue()
{
    string input = "a";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void TestNullInputThrowsNullReferenceException()
{
    string input = null;
    Assert.Throws<NullReferenceException>(() => Method_id_54.CheckPalindrome(input));
}

    }
}
