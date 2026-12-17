using Xunit;

namespace focal.Tests
{
    public class Method_id_55Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleCharacterReturnsTrueAndLength() { var result = Method_id_55.IsPalindrome("a"); Assert.True(result.Item1); Assert.Equal(1, result.Item2); }
[Fact] public void TestEmptyStringReturnsTrueAndZero() { var result = Method_id_55.IsPalindrome(""); Assert.True(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] public void TestPalindromeWithMixedCasesAndSpaces() { var result = Method_id_55.IsPalindrome("A man a plan a canal Panama"); Assert.True(result.Item1); Assert.Equal(27, result.Item2); }
[Fact] public void TestNonPalindromeReturnsFalseAndZero() { var result = Method_id_55.IsPalindrome("hello"); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] public void TestPalindromeWithPunctuation() { var result = Method_id_55.IsPalindrome("Madam, I'm Adam."); Assert.True(result.Item1); Assert.Equal(16, result.Item2); }
[Fact] public void TestNonLetterPalindromeReturnsTrueAndLength() { var result = Method_id_55.IsPalindrome("!!!"); Assert.True(result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestPalindromeWithOnlySpacesReturnsTrueAndLength() { var result = Method_id_55.IsPalindrome("    "); Assert.True(result.Item1); Assert.Equal(4, result.Item2); }

    }
}
