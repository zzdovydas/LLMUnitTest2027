using Xunit;

namespace focal.Tests
{
    public class Method_id_54Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void CheckPalindromeWithNullInputThrowsNullReferenceException()
{
    string input = null;
    Assert.Throws<System.NullReferenceException>(() => Method_id_54.CheckPalindrome(input));
}
[Fact]
public void CheckPalindromeWithEmptyStringReturnsTrue()
{
    string input = string.Empty;
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void CheckPalindromeWithSingleCharacterReturnsTrue()
{
    string input = "x";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void CheckPalindromeWithOddLengthPalindromeReturnsTrue()
{
    string input = "racecar";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void CheckPalindromeWithEvenLengthPalindromeReturnsTrue()
{
    string input = "abba";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.True(result);
}
[Fact]
public void CheckPalindromeWithNonPalindromeReturnsFalse()
{
    string input = "hello";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.False(result);
}
[Fact]
public void CheckPalindromeWithWhitespaceAndCaseDifferencesReturnsFalse()
{
    string input = "Aa";
    bool result = Method_id_54.CheckPalindrome(input);
    Assert.False(result);
}

    }
}
