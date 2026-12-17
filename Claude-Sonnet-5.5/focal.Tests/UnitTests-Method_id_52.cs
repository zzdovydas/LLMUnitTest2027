using Xunit;

namespace focal.Tests
{
    public class Method_id_52Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeWordReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("racecar"); Assert.True(result); }
[Fact] public void TestNonPalindromeWordReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("hello"); Assert.False(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("RaceCar"); Assert.True(result); }
[Fact] public void TestEmptyStringReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome(""); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("a"); Assert.True(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var instance = new Method_id_52(); Assert.Throws<NullReferenceException>(() => instance.IsAPalindrome(null)); }
[Fact] public void TestTwoDifferentCharactersReturnsFalse() { var instance = new Method_id_52(); var result = instance.IsAPalindrome("ab"); Assert.False(result); }

    }
}
