using Xunit;

namespace focal.Tests
{
    public class Method_id_70Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PalindromeCheckerReturnsTrueForPalindromeString() { var input = "madam"; var result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void PalindromeCheckerReturnsFalseForNonPalindromeString() { var input = "hello"; var result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] public void PalindromeCheckerReturnsTrueForEmptyString() { var input = string.Empty; var result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void PalindromeCheckerThrowsExceptionForNullInput() { Assert.Throws<NullReferenceException>(() => Method_id_70.PalindromeChecker(null)); }
[Fact] public void PalindromeCheckerReturnsTrueForSingleCharacterString() { var input = "a"; var result = Method_id_70.PalindromeChecker(input); Assert.True(result); }

    }
}
