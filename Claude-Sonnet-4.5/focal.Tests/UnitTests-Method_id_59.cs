using Xunit;

namespace focal.Tests
{
    public class Method_id_59Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPalindromeInputWritesCorrectOutput() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("racecar")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("That is a Palindrome.", output); }
[Fact] internal void TestNonPalindromeInputWritesCorrectOutput() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("hello")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("That is not a Palindrome.", output); }
[Fact] internal void TestSingleCharacterIsPalindrome() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("a")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("That is a Palindrome.", output); }
[Fact] internal void TestEmptyStringIsPalindrome() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("That is a Palindrome.", output); }
[Fact] internal void TestEvenLengthPalindromeWritesCorrectOutput() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("noon")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("That is a Palindrome.", output); }
[Fact] internal void TestOddLengthPalindromeWritesCorrectOutput() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("madam")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("That is a Palindrome.", output); }
[Fact] internal void TestReversedCharactersArePrinted() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("abc")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("c", output); Assert.Contains("b", output); Assert.Contains("a", output); }
[Fact] internal void TestOriginalCharactersArePrinted() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Console.SetIn(new System.IO.StringReader("xyz")); Method_id_59.Main(); var output = stringWriter.ToString(); Assert.Contains("x", output); Assert.Contains("y", output); Assert.Contains("z", output); }

    }
}
