using Xunit;

namespace focal.Tests
{
    public class Method_id_58Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { var result = Method_id_58.IsPalindrome(""); Assert.True(result); }
[Fact] public void TestSingleCharStringReturnsTrue() { var result = Method_id_58.IsPalindrome("a"); Assert.True(result); }
[Fact] public void TestPalindromeEvenLengthReturnsTrue() { var result = Method_id_58.IsPalindrome("abba"); Assert.True(result); }
[Fact] public void TestPalindromeOddLengthReturnsTrue() { var result = Method_id_58.IsPalindrome("aba"); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var result = Method_id_58.IsPalindrome("abc"); Assert.False(result); }
[Fact] public void TestNonPalindromeEvenLengthReturnsFalse() { var result = Method_id_58.IsPalindrome("abca"); Assert.False(result); }

    }
}
