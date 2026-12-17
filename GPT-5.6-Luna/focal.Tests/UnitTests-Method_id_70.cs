using Xunit;

namespace focal.Tests
{
    public class Method_id_70Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsTrue() { string userInput = ""; bool result = Method_id_70.PalindromeChecker(userInput); Assert.True(result); }
[Fact] void TestSingleCharacterInputReturnsTrue() { string userInput = "a"; bool result = Method_id_70.PalindromeChecker(userInput); Assert.True(result); }
[Fact] void TestPalindromeInputReturnsTrue() { string userInput = "racecar"; bool result = Method_id_70.PalindromeChecker(userInput); Assert.True(result); }
[Fact] void TestNonPalindromeInputReturnsFalse() { string userInput = "hello"; bool result = Method_id_70.PalindromeChecker(userInput); Assert.False(result); }
[Fact] void TestNullInputThrowsNullReferenceException() { string userInput = null; System.Action act = () => Method_id_70.PalindromeChecker(userInput); Assert.Throws<System.NullReferenceException>(act); }

    }
}
