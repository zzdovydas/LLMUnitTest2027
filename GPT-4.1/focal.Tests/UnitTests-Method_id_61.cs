using Xunit;

namespace focal.Tests
{
    public class Method_id_61Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { var result = Method_id_61.IsPalindrome(""); Assert.True(result); }
[Fact] public void TestSingleCharacterStringReturnsTrue() { var result = Method_id_61.IsPalindrome("a"); Assert.True(result); }
[Fact] public void TestSimplePalindromeReturnsTrue() { var result = Method_id_61.IsPalindrome("aba"); Assert.True(result); }
[Fact] public void TestSimpleNonPalindromeReturnsFalse() { var result = Method_id_61.IsPalindrome("abc"); Assert.False(result); }
[Fact] public void TestPalindromeWithMixedCaseReturnsTrue() { var result = Method_id_61.IsPalindrome("AaA"); Assert.True(result); }
[Fact] public void TestTwoSameCharReturnsTrue() { var result = Method_id_61.IsPalindrome("bb"); Assert.True(result); }
[Fact] public void TestTwoDifferentCharReturnsFalse() { var result = Method_id_61.IsPalindrome("ab"); Assert.False(result); }
[Fact] public void TestPalindromeWithEvenLengthReturnsTrue() { var result = Method_id_61.IsPalindrome("abBA"); Assert.True(result); }
[Fact] public void TestPalindromeWithOddLengthReturnsTrue() { var result = Method_id_61.IsPalindrome("raceCaR"); Assert.True(result); }

    }
}
