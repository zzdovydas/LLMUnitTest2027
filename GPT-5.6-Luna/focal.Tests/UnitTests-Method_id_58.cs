using Xunit;

namespace focal.Tests
{
    public class Method_id_58Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsFalse() { string input = string.Empty; bool result = Method_id_58.IsPalindrome(input); Xunit.Assert.False(result); }
[Fact] void TestSingleCharacterReturnsTrue() { string input = "a"; bool result = Method_id_58.IsPalindrome(input); Xunit.Assert.True(result); }
[Fact] void TestOddLengthPalindromeReturnsTrue() { string input = "racecar"; bool result = Method_id_58.IsPalindrome(input); Xunit.Assert.True(result); }
[Fact] void TestEvenLengthPalindromeReturnsTrue() { string input = "abba"; bool result = Method_id_58.IsPalindrome(input); Xunit.Assert.True(result); }
[Fact] void TestNonPalindromeReturnsFalse() { string input = "abca"; bool result = Method_id_58.IsPalindrome(input); Xunit.Assert.False(result); }
[Fact] void TestNullInputThrowsNullReferenceException() { string input = null; System.NullReferenceException exception = Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_58.IsPalindrome(input)); Xunit.Assert.NotNull(exception); }

    }
}
