using Xunit;

namespace focal.Tests
{
    public class Method_id_60Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeWordPrintsPalindromeMessage() { var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_60.Palindrome("racecar"); } finally { Console.SetOut(original); } var output = writer.ToString(); Assert.Contains("This is the forwards substring, rac", output); Assert.Contains("This is the backwards substring, rac", output); Assert.Contains("This is a palindrome", output); }
[Fact] public void TestNonPalindromeWordDoesNotPrintPalindromeMessage() { var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_60.Palindrome("hello"); } finally { Console.SetOut(original); } var output = writer.ToString(); Assert.Contains("This is the forwards substring, he", output); Assert.Contains("This is the backwards substring, ol", output); Assert.DoesNotContain("This is a palindrome", output); }
[Fact] public void TestEmptyStringPrintsPalindromeMessage() { var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_60.Palindrome(""); } finally { Console.SetOut(original); } var output = writer.ToString(); Assert.Contains("This is a palindrome", output); }
[Fact] public void TestSingleCharacterPrintsPalindromeMessage() { var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_60.Palindrome("a"); } finally { Console.SetOut(original); } var output = writer.ToString(); Assert.Contains("This is a palindrome", output); }
[Fact] public void TestEvenLengthPalindromePrintsPalindromeMessage() { var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_60.Palindrome("abba"); } finally { Console.SetOut(original); } var output = writer.ToString(); Assert.Contains("This is the forwards substring, ab", output); Assert.Contains("This is the backwards substring, ab", output); Assert.Contains("This is a palindrome", output); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_60.Palindrome(null)); }

    }
}
