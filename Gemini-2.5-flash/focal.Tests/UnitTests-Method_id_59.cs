using Xunit;

namespace focal.Tests
{
    public class Method_id_59Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPalindromeInputOutputsIsPalindrome() { StringReader stringReader = new StringReader("madam"); StringWriter stringWriter = new StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_59.Main(); string actualOutput = stringWriter.ToString(); string[] outputLines = actualOutput.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("That is a Palindrome.", outputLines.Last()); }
[Fact] public void TestNonPalindromeInputOutputsIsNotPalindrome() { StringReader stringReader = new StringReader("hello"); StringWriter stringWriter = new StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_59.Main(); string actualOutput = stringWriter.ToString(); string[] outputLines = actualOutput.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("That is not a Palindrome.", outputLines.Last()); }
[Fact] public void TestSingleCharacterInputOutputsIsPalindrome() { StringReader stringReader = new StringReader("a"); StringWriter stringWriter = new StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_59.Main(); string actualOutput = stringWriter.ToString(); string[] outputLines = actualOutput.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("That is a Palindrome.", outputLines.Last()); }
[Fact] public void TestMixedCaseNonPalindromeOutputsIsNotPalindrome() { StringReader stringReader = new StringReader("Racecar"); StringWriter stringWriter = new StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_59.Main(); string actualOutput = stringWriter.ToString(); string[] outputLines = actualOutput.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("That is not a Palindrome.", outputLines.Last()); }
[Fact] public void TestOddLengthPalindromeOutputsIsPalindrome() { StringReader stringReader = new StringReader("level"); StringWriter stringWriter = new StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_59.Main(); string actualOutput = stringWriter.ToString(); string[] outputLines = actualOutput.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("That is a Palindrome.", outputLines.Last()); }
[Fact] public void TestEvenLengthPalindromeOutputsIsPalindrome() { StringReader stringReader = new StringReader("anna"); StringWriter stringWriter = new StringWriter(); Console.SetIn(stringReader); Console.SetOut(stringWriter); Method_id_59.Main(); string actualOutput = stringWriter.ToString(); string[] outputLines = actualOutput.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries); Assert.Equal("That is a Palindrome.", outputLines.Last()); }

    }
}
