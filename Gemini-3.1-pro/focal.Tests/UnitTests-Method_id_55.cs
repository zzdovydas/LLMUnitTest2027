using Xunit;

namespace focal.Tests
{
    public class Method_id_55Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyStringReturnsTrueAndZeroLength() { var result = Method_id_55.IsPalindrome(""); Assert.True(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] void TestSingleCharacterReturnsTrueAndLengthOne() { var result = Method_id_55.IsPalindrome("a"); Assert.True(result.Item1); Assert.Equal(1, result.Item2); }
[Fact] void TestPalindromeWithPunctuationAndSpacesReturnsTrueAndLength() { string input = "A man, a plan, a canal: Panama"; var result = Method_id_55.IsPalindrome(input); Assert.True(result.Item1); Assert.Equal(input.Length, result.Item2); }
[Fact] void TestNonPalindromeReturnsFalseAndZero() { var result = Method_id_55.IsPalindrome("hello"); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_55.IsPalindrome(null)); }
[Fact] void TestStringWithOnlySpacesReturnsTrueAndOriginalLength() { var result = Method_id_55.IsPalindrome("   "); Assert.True(result.Item1); Assert.Equal(3, result.Item2); }

    }
}
