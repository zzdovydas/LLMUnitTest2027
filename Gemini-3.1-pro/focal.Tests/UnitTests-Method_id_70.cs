using Xunit;

namespace focal.Tests
{
    public class Method_id_70Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeStringReturnsTrue() { string input = "racecar"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void TestNonPalindromeStringReturnsFalse() { string input = "hello"; bool result = Method_id_70.PalindromeChecker(input); Assert.False(result); }
[Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void TestSingleCharacterStringReturnsTrue() { string input = "a"; bool result = Method_id_70.PalindromeChecker(input); Assert.True(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_70.PalindromeChecker(input)); }

    }
}
