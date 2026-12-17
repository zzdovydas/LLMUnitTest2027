using Xunit;

namespace focal.Tests
{
    public class Method_id_60Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestPalindromeWithOddLengthPalindrome() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome("racecar"); var result = output.ToString(); Assert.Contains("This is the forwards substring, rac", result); Assert.Contains("This is the backwards substring, rac", result); Assert.Contains("This is a palindrome", result); }
[Fact] internal void TestPalindromeWithEvenLengthPalindrome() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome("noon"); var result = output.ToString(); Assert.Contains("This is the forwards substring, no", result); Assert.Contains("This is the backwards substring, no", result); Assert.Contains("This is a palindrome", result); }
[Fact] internal void TestPalindromeWithNonPalindrome() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome("hello"); var result = output.ToString(); Assert.Contains("This is the forwards substring, he", result); Assert.Contains("This is the backwards substring, ol", result); Assert.DoesNotContain("This is a palindrome", result); }
[Fact] internal void TestPalindromeWithSingleCharacter() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome("a"); var result = output.ToString(); Assert.Contains("This is the forwards substring, ", result); Assert.Contains("This is the backwards substring, ", result); Assert.Contains("This is a palindrome", result); }
[Fact] internal void TestPalindromeWithTwoCharactersPalindrome() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome("aa"); var result = output.ToString(); Assert.Contains("This is the forwards substring, a", result); Assert.Contains("This is the backwards substring, a", result); Assert.Contains("This is a palindrome", result); }
[Fact] internal void TestPalindromeWithTwoCharactersNonPalindrome() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome("ab"); var result = output.ToString(); Assert.Contains("This is the forwards substring, a", result); Assert.Contains("This is the backwards substring, b", result); Assert.DoesNotContain("This is a palindrome", result); }
[Fact] internal void TestPalindromeWithEmptyString() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_60.Palindrome(""); var result = output.ToString(); Assert.Contains("This is the forwards substring, ", result); Assert.Contains("This is the backwards substring, ", result); Assert.Contains("This is a palindrome", result); }

    }
}
