using Xunit;

namespace focal.Tests
{
    public class Method_id_51Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { var input = (string)null; var exception = Assert.Throws<NullReferenceException>(() => Method_id_51.IsPalindrome(input)); Assert.NotNull(exception); }
[Fact] public void TestEmptyInputReturnsTrue() { var input = string.Empty; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestSingleCharacterInputReturnsTrue() { var input = "A"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestPalindromeIgnoresSpacesAndCase() { var input = "A man a plan a canal Panama"; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { var input = "hello"; var result = Method_id_51.IsPalindrome(input); Assert.False(result); }
[Fact] public void TestOnlySpacesInputReturnsTrue() { var input = "   "; var result = Method_id_51.IsPalindrome(input); Assert.True(result); }

    }
}
