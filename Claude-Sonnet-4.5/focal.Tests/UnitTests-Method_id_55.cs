using Xunit;

namespace focal.Tests
{
    public class Method_id_55Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsTrueWithLength() { var result = Method_id_55.IsPalindrome(""); Assert.True(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] internal void TestSingleCharacterReturnsTrueWithLengthOne() { var result = Method_id_55.IsPalindrome("a"); Assert.True(result.Item1); Assert.Equal(1, result.Item2); }
[Fact] internal void TestSimplePalindromeReturnsTrue() { var result = Method_id_55.IsPalindrome("aba"); Assert.True(result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestNonPalindromeReturnsFalseWithZero() { var result = Method_id_55.IsPalindrome("abc"); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] internal void TestPalindromeWithMixedCaseReturnsTrue() { var result = Method_id_55.IsPalindrome("Aba"); Assert.True(result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestPalindromeWithSpacesReturnsTrue() { var result = Method_id_55.IsPalindrome("a b a"); Assert.True(result.Item1); Assert.Equal(5, result.Item2); }
[Fact] internal void TestPalindromeWithPunctuationReturnsTrue() { var result = Method_id_55.IsPalindrome("a,b,a"); Assert.True(result.Item1); Assert.Equal(5, result.Item2); }
[Fact] internal void TestPalindromeWithSpacesAndPunctuationReturnsTrue() { var result = Method_id_55.IsPalindrome("A man, a plan, a canal: Panama"); Assert.True(result.Item1); Assert.Equal(30, result.Item2); }
[Fact] internal void TestNonPalindromeWithSpacesReturnsFalse() { var result = Method_id_55.IsPalindrome("hello world"); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] internal void TestEvenLengthPalindromeReturnsTrue() { var result = Method_id_55.IsPalindrome("abba"); Assert.True(result.Item1); Assert.Equal(4, result.Item2); }
[Fact] internal void TestOddLengthNonPalindromeReturnsFalse() { var result = Method_id_55.IsPalindrome("abcde"); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] internal void TestStringWithOnlySpacesReturnsTrueWithLength() { var result = Method_id_55.IsPalindrome("   "); Assert.True(result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestStringWithOnlyPunctuationReturnsTrueWithLength() { var result = Method_id_55.IsPalindrome("!!!"); Assert.True(result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestComplexPalindromeWithMixedCaseSpacesAndPunctuationReturnsTrue() { var result = Method_id_55.IsPalindrome("Race, a car!"); Assert.True(result.Item1); Assert.Equal(12, result.Item2); }

    }
}
