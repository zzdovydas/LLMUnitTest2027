using Xunit;

namespace focal.Tests
{
    public class Method_id_63Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullInputReturnsFalse()
{
    string input = null;
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.False(result);
}
[Fact]
void TestEmptyInputReturnsFalse()
{
    string input = string.Empty;
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.False(result);
}
[Fact]
void TestSingleCharacterInputReturnsFalse()
{
    string input = "a";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.False(result);
}
[Fact]
void TestInputCleanedToEmptyReturnsFalse()
{
    string input = "!!";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.False(result);
}
[Fact]
void TestInputCleanedToSingleCharacterReturnsFalse()
{
    string input = "a!";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.False(result);
}
[Fact]
void TestSimplePalindromeReturnsTrue()
{
    string input = "abba";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.True(result);
}
[Fact]
void TestCaseInsensitivePhraseWithSeparatorsReturnsTrue()
{
    string input = "A man, a plan, a canal: Panama!";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.True(result);
}
[Fact]
void TestNonPalindromeReturnsFalse()
{
    string input = "hello";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.False(result);
}
[Fact]
void TestAllAsciiSeparatorsAreRemoved()
{
    string input = "a ,.!?;:()'\"-_a";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.True(result);
}
[Fact]
void TestAllMojibakeSeparatorsAreRemoved()
{
    string input = "a\u00E2\u0080\u0099\u00E2\u0080\u0098\u00E2\u0080\u009D\u00E2\u0080\u009C\u00E2\u0080\u0094a";
    bool result = Method_id_63.IsPalindrome2(input);
    Assert.True(result);
}

    }
}
