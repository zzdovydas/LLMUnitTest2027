using Xunit;

namespace focal.Tests
{
    public class Method_id_60Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeReturnsExpectedOutput() { var originalOut = Console.Out; using var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_60.Palindrome("racecar"); var output = sw.ToString(); Assert.Contains("This is the forwards substring, rac", output); Assert.Contains("This is the backwards substring, rac", output); Assert.Contains("This is a palindrome", output); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestNonPalindromeReturnsExpectedOutput() { var originalOut = Console.Out; using var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_60.Palindrome("apple"); var output = sw.ToString(); Assert.Contains("This is the forwards substring, ap", output); Assert.Contains("This is the backwards substring, el", output); Assert.DoesNotContain("This is a palindrome", output); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestEmptyStringReturnsExpectedOutput() { var originalOut = Console.Out; using var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_60.Palindrome(""); var output = sw.ToString(); Assert.Contains("This is the forwards substring, ", output); Assert.Contains("This is the backwards substring, ", output); Assert.Contains("This is a palindrome", output); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_60.Palindrome(null)); }

    }
}
