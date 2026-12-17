using Xunit;

namespace focal.Tests
{
    public class Method_id_52Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMixedCasePalindromeReturnsTrue() { var sut = new Method_id_52(); var word = "Racecar"; var result = sut.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestEvenLengthPalindromeReturnsTrue() { var sut = new Method_id_52(); var word = "1221"; var result = sut.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalseAfterMatchingPair() { var sut = new Method_id_52(); var word = "abca"; var result = sut.IsAPalindrome(word); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { var sut = new Method_id_52(); var word = string.Empty; var result = sut.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { var sut = new Method_id_52(); var word = "x"; var result = sut.IsAPalindrome(word); Assert.True(result); }
[Fact] public void TestNullWordThrowsNullReferenceException() { var sut = new Method_id_52(); string word = null; var exception = Assert.Throws<NullReferenceException>(() => sut.IsAPalindrome(word)); Assert.NotNull(exception); }

    }
}
