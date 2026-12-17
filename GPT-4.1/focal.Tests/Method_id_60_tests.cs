using Xunit;

namespace focal.Tests
{
    public class Method_id_60Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Palindrome_EvenLengthPalindrome_PrintsPalindromeMessage() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_60.Palindrome("abba"); Console.SetOut(originalOut); var output = stringWriter.ToString(); Assert.Contains("This is the forwards substring, ab", output); Assert.Contains("This is the backwards substring, ab", output); Assert.Contains("This is a palindrome", output); }
[Fact] public void Palindrome_OddLengthPalindrome_DoesNotPrintPalindromeMessage() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_60.Palindrome("aba"); Console.SetOut(originalOut); var output = stringWriter.ToString(); Assert.Contains("This is the forwards substring, a", output); Assert.Contains("This is the backwards substring, a", output); Assert.DoesNotContain("This is a palindrome", output); }
[Fact] public void Palindrome_EvenLengthNotPalindrome_DoesNotPrintPalindromeMessage() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_60.Palindrome("abcd"); Console.SetOut(originalOut); var output = stringWriter.ToString(); Assert.Contains("This is the forwards substring, ab", output); Assert.Contains("This is the backwards substring, dc", output); Assert.DoesNotContain("This is a palindrome", output); }
[Fact] public void Palindrome_EmptyString_PrintsEmptySubstringsAndPalindromeMessage() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_60.Palindrome(""); Console.SetOut(originalOut); var output = stringWriter.ToString(); Assert.Contains("This is the forwards substring, ", output); Assert.Contains("This is the backwards substring, ", output); Assert.Contains("This is a palindrome", output); }
[Fact] public void Palindrome_SingleCharacterString_PrintsEmptySubstringsAndPalindromeMessage() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_60.Palindrome("a"); Console.SetOut(originalOut); var output = stringWriter.ToString(); Assert.Contains("This is the forwards substring, ", output); Assert.Contains("This is the backwards substring, ", output); Assert.Contains("This is a palindrome", output); }

    }
}
